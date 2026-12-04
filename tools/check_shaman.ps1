<#
Offline checks for the Shaman Unofficial Patch, against the installed game and a profile's Shaman. Read-only.

  powershell -NoProfile -ExecutionPolicy Bypass -File tools\check_shaman.ps1 [-ProfileName "ItemConcepts Test"]

Run it after building, and again after any game or Shaman update, before an in-game test. Exits 1 if any check fails.
It proves the patch's targets and references are where it expects them. Only a game log proves the changes work.
#>
param(
    [string]$ProfileName = "ItemConcepts Test",
    [string]$Managed = "C:\Program Files (x86)\Steam\steamapps\common\Risk of Rain 2\Risk of Rain 2_Data\Managed"
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$prof = Join-Path $env:APPDATA "Thunderstore Mod Manager\DataFolder\RiskOfRain2\profiles\$ProfileName"
$patchDll = Join-Path $root "bin\Release\netstandard2.1\ShamanUnofficialPatch.dll"
$script:fails = 0
$script:passes = 0
function Check([bool]$ok, [string]$what) {
    if ($ok) { $script:passes++; "PASS  $what" } else { $script:fails++; "FAIL  $what" }
}
function Note([string]$what) { "INFO  $what" }
function Named($type, [string]$name) { if ($type) { @($type.Methods | Where-Object { $_.Name -eq $name }) } else { @() } }
function FieldOf($type, [string]$name) { if ($type) { $type.Fields | Where-Object { $_.Name -eq $name } | Select-Object -First 1 } }
function Calls($method, [string]$name) {
    if (-not $method -or -not $method.HasBody) { return @() }
    $i = 0
    foreach ($ins in $method.Body.Instructions) {
        if (($ins.OpCode.Name -eq 'call' -or $ins.OpCode.Name -eq 'callvirt') -and $ins.Operand.Name -eq $name) { $i }
        $i++
    }
}

Add-Type -Path (Join-Path $prof "BepInEx\core\Mono.Cecil.dll")
$res = New-Object Mono.Cecil.DefaultAssemblyResolver
$res.AddSearchDirectory($Managed)
$res.AddSearchDirectory((Join-Path $prof "BepInEx\core"))
Get-ChildItem (Join-Path $prof "BepInEx\plugins") -Recurse -Filter *.dll | ForEach-Object { $_.DirectoryName } |
    Sort-Object -Unique | ForEach-Object { $res.AddSearchDirectory($_) }
$rp = New-Object Mono.Cecil.ReaderParameters
$rp.AssemblyResolver = $res

# --- The built patch ---
Check (Test-Path $patchDll) "Patch: built DLL at bin\Release\netstandard2.1"
if (-not (Test-Path $patchDll)) { "Build first: dotnet build -c Release"; exit 1 }
$built = (Get-Item $patchDll).LastWriteTimeUtc
$newest = @(Get-ChildItem (Join-Path $root "src") -Filter *.cs) + @(Get-Item (Join-Path $root "ShamanUnofficialPatch.csproj")) |
    Sort-Object LastWriteTimeUtc | Select-Object -Last 1
Check ($built -ge $newest.LastWriteTimeUtc) "Patch: DLL is newer than its source (newest: $($newest.Name))"
$pm = [Mono.Cecil.ModuleDefinition]::ReadModule($patchDll, $rp)
$own = @{}
foreach ($t in $pm.GetTypes()) {
    foreach ($m in $t.Methods) {
        if (-not $m.HasBody) { continue }
        foreach ($ins in $m.Body.Instructions) {
            $op = $ins.Operand
            if ($op -isnot [Mono.Cecil.MemberReference] -or $op -is [Mono.Cecil.TypeReference] -or $op.DeclaringType -eq $null) { continue }
            if ($op.DeclaringType.Scope.Name -eq $pm.Name) { continue }
            $r = $null
            try { $r = $op.Resolve() } catch { }
            if ($r -eq $null) { $own["$($op.FullName)"] = "$($t.Name)::$($m.Name)" }
        }
    }
}
Check ($own.Count -eq 0) "Patch: every game, Unity, BepInEx and Harmony member it uses exists in this install"
foreach ($k in $own.Keys) { "      missing: $k (used in $($own[$k]))" }
# Static fields and static constructors run or load when the patcher loads; game or Unity types there would load the
# game's assemblies too early (preloader time).
$early = @()
foreach ($t in $pm.Types) {
    foreach ($cc in @($t.Methods | Where-Object { $_.Name -eq '.cctor' -and $_.HasBody })) {
        foreach ($ins in $cc.Body.Instructions) {
            $op = $ins.Operand
            $named = if ($op -is [Mono.Cecil.MemberReference] -and $op -isnot [Mono.Cecil.TypeReference]) { $op.DeclaringType.FullName } elseif ($op -is [Mono.Cecil.TypeReference]) { $op.FullName }
            if ($named -match 'UnityEngine|RoR2|AddressableAssets|ResourceManagement') { $early += "$($t.Name) static constructor uses $named" }
        }
    }
    foreach ($f in $t.Fields) {
        if ($f.IsStatic -and $f.FieldType.FullName -match 'UnityEngine|RoR2|AddressableAssets|ResourceManagement') { $early += "$($t.Name).$($f.Name) : $($f.FieldType.FullName)" }
    }
}
Check ($early.Count -eq 0) "Patch: no game or Unity types in static fields or static constructors"
foreach ($e in $early) { "      $e" }

# --- Shaman: everything the patch names, with the shape it expects ---
$shamanFile = Get-ChildItem (Join-Path $prof "BepInEx\plugins") -Recurse -Filter ShamanMod.dll | Select-Object -First 1
Check ($shamanFile -ne $null) "Shaman: ShamanMod.dll installed in profile '$ProfileName'"
if (-not $shamanFile) { exit 1 }
$sm = [Mono.Cecil.ModuleDefinition]::ReadModule($shamanFile.FullName, $rp)
$prefabs = $sm.GetType("ShamanMod.Modules.Prefabs")
$create = @(Named $prefabs "CreateBodyPrefab" | Where-Object { $_.Parameters.Count -eq 3 -and
    $_.Parameters[0].ParameterType.FullName -eq 'System.String' -and $_.Parameters[1].ParameterType.FullName -eq 'System.String' -and
    $_.Parameters[2].ParameterType.Name -eq 'BodyInfo' })
$bodyName = if ($create.Count -eq 1) { FieldOf $create[0].Parameters[2].ParameterType.Resolve() "bodyName" }
Check ($create.Count -eq 1 -and $bodyName -and $bodyName.FieldType.FullName -eq 'System.String') "Shaman: Prefabs.CreateBodyPrefab(string, string, BodyInfo) and BodyInfo.bodyName (change 1, #2)"
$setup2 = @(Named $prefabs "SetupCharacterModel" | Where-Object { $_.Parameters.Count -eq 2 })
$setup1 = @(Named $prefabs "SetupCharacterModel" | Where-Object { $_.Parameters.Count -eq 1 })
$init = @(Named ($sm.GetType("ShamanMod.Modules.Characters.CharacterBase")) "InitializeCharacterModel")
$stores = 0
if ($setup2.Count -eq 1) { foreach ($ins in $setup2[0].Body.Instructions) { if ($ins.OpCode.Name -eq 'stfld' -and $ins.Operand.FullName -eq 'System.Int32 RoR2.CharacterModel::invisibilityCount') { $stores++ } } }
Check ($setup2.Count -eq 1 -and $stores -eq 1) "Shaman: SetupCharacterModel(2 args) has one store to the old invisibilityCount field (change 2, #3)"
Check ($setup1.Count -eq 1 -and @(Calls $setup1[0] "SetupCharacterModel").Count -ge 1 -and $init.Count -eq 1 -and @(Calls $init[0] "SetupCharacterModel").Count -ge 1) "Shaman: both callers of SetupCharacterModel(2 args) found (change 2, #3)"
$displays = $sm.GetType("ShamanMod.Modules.ItemDisplays")
$populate = @(Named $displays "PopulateDisplaysFromBody" | Where-Object { $_.Parameters.Count -eq 1 -and $_.Parameters[0].ParameterType.FullName -eq 'System.String' })
$arm = @(Named $displays "AddCustomLightningArm" | Where-Object { $_.Parameters.Count -eq 0 })
$list = FieldOf $displays "itemDisplayPrefabs"
Check ($populate.Count -eq 1 -and $arm.Count -eq 1) "Shaman: ItemDisplays.PopulateDisplaysFromBody(string) and AddCustomLightningArm() (change 3, #1)"
Check ($list -and $list.IsStatic -and $list.FieldType.FullName -eq 'System.Collections.Generic.Dictionary`2<System.String,UnityEngine.GameObject>') "Shaman: ItemDisplays.itemDisplayPrefabs is a static Dictionary<string, GameObject> (change 3, #1)"
foreach ($n in @("itemDisplayCheckCount", "itemDisplayCheckAsset")) {
    $f = FieldOf $displays $n
    if (-not $f) { Note "Shaman: ItemDisplays.$n not found; the patch just won't keep it in step" }
}
$armNames = @(); if ($arm.Count -eq 1) { foreach ($ins in $arm[0].Body.Instructions) { if ($ins.OpCode.Name -eq 'ldstr') { $armNames += [string]$ins.Operand } } }
Check (@($armNames | Where-Object { $_.ToLowerInvariant() -eq 'displaylightningarmright' }).Count -ge 1) "Shaman: AddCustomLightningArm looks up 'DisplayLightningArmRight' (change 3, #1)"
$whole = @(Named $displays "PopulateDisplays")
$order = if ($whole.Count -eq 1) { @(Calls $whole[0] "PopulateDisplaysFromBody") } else { @() }
$armAt = if ($whole.Count -eq 1) { @(Calls $whole[0] "AddCustomLightningArm") } else { @() }
Check ($order.Count -ge 1 -and $armAt.Count -eq 1 -and ($order | Measure-Object -Maximum).Maximum -lt $armAt[0]) "Shaman: PopulateDisplays fills the list before it adds the custom arm (change 3, #1)"
$secondMesh = (FieldOf ($pm.GetType("ShamanUnofficialPatch.SkinBones")) "SecondSkinMesh").Constant
$skins = @(Named ($sm.GetType("ShamanMod.Modules.Survivors.ShamanSurvivor")) "InitializeSkins")
$skinNames = @(); if ($skins.Count -eq 1) { foreach ($ins in $skins[0].Body.Instructions) { if ($ins.OpCode.Name -eq 'ldstr') { $skinNames += [string]$ins.Operand } } }
Check ($secondMesh -and $skinNames -contains $secondMesh) "Shaman: its second skin uses the mesh '$secondMesh' (change 4, #7)"

# --- Shaman's own references into other assemblies ---
$bad = @{}
$missingAsm = @{}
foreach ($t in $sm.GetTypes()) {
    foreach ($m in $t.Methods) {
        if (-not $m.HasBody) { continue }
        foreach ($ins in $m.Body.Instructions) {
            $op = $ins.Operand
            if ($op -isnot [Mono.Cecil.MemberReference] -or $op -is [Mono.Cecil.TypeReference] -or $op.DeclaringType -eq $null) { continue }
            $scope = $op.DeclaringType.Scope.Name
            if ($scope -eq $sm.Name) { continue }
            $r = $null
            try { $r = $op.Resolve() } catch { $missingAsm[$scope] = 1; continue }
            if ($r -eq $null) { $bad["$($op.FullName)"] = "$($t.FullName)::$($m.Name)" }
        }
    }
}
$handled = 'System.Int32 RoR2.CharacterModel::invisibilityCount'
$unhandled = @($bad.Keys | Where-Object { $_ -ne $handled })
Check ($unhandled.Count -eq 0) "Shaman: no missing game members other than invisibilityCount (handled by change 2)"
foreach ($k in $unhandled) { "      missing: $k (used in $($bad[$k]))" }
foreach ($a in $missingAsm.Keys) { Note "Shaman: optional assembly '$a' isn't installed here (Shaman checks for it first)" }

# --- The game ---
$ror2 = [Mono.Cecil.ModuleDefinition]::ReadModule((Join-Path $Managed "RoR2.dll"), $rp)
$rule = $ror2.GetType("RoR2.ItemDisplayRule")
Check ((FieldOf $rule "followerPrefab") -ne $null) "Game: ItemDisplayRule.followerPrefab (what Shaman reads)"
if (FieldOf $rule "followerPrefabAddress") { Check $true "Game: ItemDisplayRule.followerPrefabAddress exists, so change 3 applies" }
else { Note "Game: ItemDisplayRule has no followerPrefabAddress; change 3 will log 'need no change' and stay off" }
$cm = $ror2.GetType("RoR2.CharacterModel")
$prop = $cm.Properties | Where-Object { $_.Name -eq 'invisibilityCount' } | Select-Object -First 1
Check ($prop -and $prop.SetMethod -and -not (FieldOf $cm "invisibilityCount")) "Game: CharacterModel.invisibilityCount is a property with a setter and no field (change 2 is needed)"
$armConst = (FieldOf ($pm.GetType("ShamanUnofficialPatch.DisplayFix")) "ArmAddress").Constant
$catalog = [IO.File]::ReadAllText((Join-Path (Split-Path $Managed -Parent) "StreamingAssets\aa\catalog.json"))
$keyData = [regex]::Match($catalog, '"m_KeyDataString"\s*:\s*"([^"]+)"').Groups[1].Value
$keys = [Text.Encoding]::ASCII.GetString([Convert]::FromBase64String($keyData))
# Each key is stored as a type byte (0 = text), a 4-byte length and the text, so match the whole entry, not a substring.
$entry = if ($armConst) { [string][char]0 + [char]([string]$armConst).Length + [string][char]0 * 3 + [string]$armConst }
Check ($entry -and $keys.Contains($entry)) "Game: Addressables key '$armConst' exists as a whole key (change 3 fallback, #1)"

$skinDef = $ror2.GetType("RoR2.SkinDef")
$apply = @(Named $skinDef "ApplyAsync" | Where-Object { $_.ReturnType.FullName -eq 'System.Collections.IEnumerator' -and $_.Parameters.Count -ge 1 -and
    $_.Parameters[0].ParameterType.FullName -eq 'UnityEngine.GameObject' -and $_.Parameters[0].Name -eq 'modelObject' })
Check ($apply.Count -eq 1) "Game: one SkinDef.ApplyAsync(GameObject modelObject, ...), which every skin change goes through (change 4, #7)"
Check (@(Named $skinDef ".cctor").Count -eq 0) "Game: SkinDef has no static constructor, so changing it while mods load is safe (change 4, #7)"
$skinFix = $pm.GetType("ShamanUnofficialPatch.SkinFix")
$wired = @(Named ($pm.GetType("ShamanUnofficialPatch.Preloader")) "OnAssemblyLoad" | ForEach-Object { $_.Body.Instructions } |
    Where-Object { $_.Operand -is [Mono.Cecil.MethodReference] -and $_.Operand.DeclaringType.Name -eq 'SkinFix' -and $_.Operand.Name -eq 'Apply' })
Check ($skinFix -and $wired.Count -eq 1) "Patch: the second skin change is switched on when Shaman loads (change 4, #7)"

""
"$($script:passes) passed, $($script:fails) failed"
if ($script:fails -gt 0) { exit 1 }

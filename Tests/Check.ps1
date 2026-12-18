param([string]$GameDir='D:\Steam\steamapps\common\RimWorld')
$ErrorActionPreference='Stop'
if([Environment]::Version.Major -lt 10){throw 'Run in PowerShell 7.6 or newer (net10).'}
[void][Reflection.Assembly]::LoadFrom("$GameDir\Assembly-CSharp.dll")
[void][Reflection.Assembly]::LoadFrom((Resolve-Path "$PSScriptRoot\..\Assemblies\RimDND.dll"))
function Assert-RimDnd($condition,[string]$reason) {if(!$condition){throw $reason}}
function Assert-Number([double]$value,[double]$target) {Assert-RimDnd ([Math]::Abs($value-$target) -lt 0.000001) "Expected $target, got $value"}
$stats=[RimDND.Effects]::All
$names=Get-ChildItem "$GameDir\Data\Core\Defs\Stats\Stats_Pawns*.xml" | ForEach-Object {([xml](Get-Content $_ -Raw)).Defs.StatDef.defName}
Assert-Number $stats.Count 43
foreach ($key in $stats.Keys) {
    Assert-RimDnd ($key -in $names) "Missing $key"
    $e=$stats[$key]
    foreach($i in 1..30){
        $v=[int[]](@($i)*6)
        Assert-Number ($e.Value($v,$v)) ([int](!$e.Offset))
        $change=$e.Value($v,$null)
        Assert-RimDnd ([double]::IsFinite($change) -and ($e.Offset -or $change -gt 0)) "Invalid $key at $i"
        if ($e.Major -and ($i%2 -eq 1) -and $i -gt 1){Assert-Number $change ($e.Value([int[]](@($i-1)*6),$null))}
    }
}
Assert-Number ([RimDND.Effects]::Mod(9)) -1
$v=[int[]](24,16,24,14,16,10)
Assert-Number ($stats['MeleeDamageFactor'].Value($v,$null)) 2.68
Assert-Number ($stats['MeleeCooldownFactor'].Value($v,$null)) (1/2.96)
Assert-Number ($stats['IncomingDamageFactor'].Value($v,$null)) 0.25
Assert-Number ($stats['GeneralLaborSpeed'].Value($v,$null)) 1.324
Assert-Number ($stats['MentalBreakThreshold'].Value($v,$null)) -0.072
Assert-Number ($stats['PawnTrapSpringChance'].Value($v,$null)) 0.616
$b=[RimDND.Block]::new()
$b.Kind='Natural'
$b.Base=[RimDND.Origins]::Roll('stable')
$b.Child=[RimDND.Origins]::Background('NavyScientist52',$null)
$b.Adult=$b.Child
$b.Combine()
Assert-Number $b.Scores[3] ($b.Base[3]+3)
Assert-RimDnd ([RimDND.Block]::Unpack($b.Pack()).Pack() -eq $b.Pack()) 'Origin round trip failed'
Assert-RimDnd (([RimDND.Origins]::Roll('stable') -join ',') -eq ($b.Base -join ',')) 'Unstable generation'
$count=0
foreach ($file in Get-ChildItem "$GameDir\Data\Core\Defs\ThingDefs_Races\Races_Animal*.xml"){
    foreach($def in ([xml](Get-Content $file -Raw)).Defs.ThingDef){
        if(!$def.defName -or $def.Abstract -eq 'True'){continue}
        $template=[RimDND.Origins]::Species($def.defName)
        Assert-RimDnd ($template.Length -eq 6) "Missing species $($def.defName)"
        $count++
    }
}
Assert-RimDnd ($count -gt 50) 'Animal discovery failed'
"PASS: 43 stats across scores 1–30, numeric examples, background cap, origin serialization, $count species."

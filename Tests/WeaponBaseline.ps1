# Read raw hit values from the installed Core, without launching RimWorld.
param([string]$GameDir='D:\Steam\steamapps\common\RimWorld')
$ErrorActionPreference='Stop'
$defs=@{}
foreach($file in Get-ChildItem "$GameDir\Data\Core\Defs\ThingDefs_Misc\Weapons" -Recurse -Filter *.xml){
    foreach($entry in ([xml](Get-Content $file -Raw)).Defs.ThingDef){
        if($entry.defName){ $defs[$entry.defName]=$entry }
    }
}
foreach($name in 'Knife','Mace','Gladius','LongSword','Spear'){
    $values=$defs["MeleeWeapon_$name"].tools.li.power
    if(!$values){ throw "Missing tool power for $name" }
    [pscustomobject]@{Weapon=$name;RawHit=($values -join ' / ');Burst=1;Volley='—'}
}
foreach($name in 'AssaultRifle','HeavySMG','BoltActionRifle','SniperRifle','ChargeRifle','ChargeLance'){
    $verb=@($defs["Gun_$name"].verbs.li)[0]
    $hit=[int]$defs[$verb.defaultProjectile].projectile.damageAmountBase
    if(!$hit){throw "Missing projectile for $name"}
    $burst=[Math]::Max(1,[int]$verb.burstShotCount)
    [pscustomobject]@{Weapon=$name;RawHit=$hit;Burst=$burst;Volley=$hit*$burst}
}

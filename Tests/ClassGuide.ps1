# Run with pwsh -File Tests/ClassGuide.ps1 in a fresh process.
$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot '../Source'
function Read-GuideSource($file) { Get-Content (Join-Path $source "$file.cs") -Raw }

# Compile the actual catalog plus the pure display helpers from the game-facing classes.
# Keep all source in memory so the generator needs neither RimWorld nor an assembly on disk.
function Get-GuideHelper($file,$start,$end) {
    $code = Read-GuideSource $file
    $first = $code.IndexOf($start)
    $last = $code.IndexOf($end,$first)
    if ($first -lt 0 -or $last -le $first) { throw "Cannot locate $start in $file" }
    $code.Substring($first,$last-$first).Replace('internal static','public static')
}
$catalog = foreach ($file in 'Experience','ClassCatalog','MagicClasses','Martial','ClassDecisions') {
    (Read-GuideSource $file).Split('namespace RimDND;',[StringSplitOptions]::None)[1]
}
$domain = @"
using C = RimDND.PathClass;
$(Read-GuideSource Progression)
namespace RimDND {
$($catalog -join [Environment]::NewLine)
public static class GuideRules {
$(Get-GuideHelper HeroPowers 'internal static int HeroUnlock' 'public void ExposeHeroes')
$(Get-GuideHelper HeroReactions 'public static string ReactionText' 'void ExposeReactions')
public $(Get-GuideHelper ClassPaths 'static int SpellTier' 'void DrawPaths')
}
}
"@
Add-Type -TypeDefinition $domain

$lines = [Collections.Generic.List[string]]::new()
function Write-GuideLine([string]$text='') { $lines.Add($text) }
function Format-GuideLabel([string]$text) {
    $text -creplace '(?<=[a-z])(?=[A-Z])',' '
}
function Format-GuideStats($feature) {
    $parts = foreach ($entry in $feature.Changes.GetEnumerator()) {
        (Format-GuideLabel $entry.Key) + ' ' + $entry.Value.ToString('+0;-0;0') + '%'
    }
    $parts -join ', '
}
function Format-GuidePower($path,$rank) {
    $name = [RimDND.GuideRules]::HeroName($path)
    $first = [RimDND.GuideRules]::HeroDescription($path,$rank)
    $last = [RimDND.GuideRules]::HeroDescription($path,20)
    # Compact changed numeric values into unlock-to-cap ranges.
    $numbers = [regex]::Matches($last,'\d+')
    $index = [ref]0
    $detail = [regex]::Replace($first,'\d+', [Text.RegularExpressions.MatchEvaluator]{
        param($m)
        $other = $numbers[$index.Value].Value
        $index.Value++
        if ($m.Value -eq $other) { return $other }
        return "$($m.Value)–$other"
    })
    "**$name** (active). $detail"
}

$paths = [Enum]::GetValues([RimDND.PathClass]) | Sort-Object { $_.ToString() }
$links = foreach ($path in $paths) { "[$path](#$($path.ToString().ToLowerInvariant()))" }
Write-GuideLine '# RimDND class guide'
Write-GuideLine
Write-GuideLine ($links -join ' · ')
Write-GuideLine
Write-GuideLine '## Reading the tables'
Write-GuideLine
Write-GuideLine 'Choose a class for a colonist to start at level 1 for free. The character cap is 20 across all classes. Each level spends the XP shown under Cost. Any extra XP stays in the bank.'
Write-GuideLine
Write-GuideLine 'A **rank** counts levels in one class. Fighter 5 / Wizard 3 is character level 8. Read both class tables to those ranks and add the chosen subclass rows. Choose a subclass at rank 3. For each **choose one** entry, only the selected option applies.'
Write-GuideLine
Write-GuideLine '- **Active** powers use colony commands. Ranges show values at unlock and at class rank 20. Reactions trigger automatically.'
Write-GuideLine '- **Reserved** entries have no effect. Ranked spell slots and epic feats are previews. Wizard starter magic uses its own pool.'
Write-GuideLine '- Class bonuses multiply the named RimWorld stats. A −10% cooldown shortens the delay. Two separate +10% bonuses give ×1.21. Normal stat limits still apply.'
Write-GuideLine '- Extra Attack divides both melee and ranged cooldowns. Only the highest divisor applies. Ability points can raise a score to 20 outside Neutral mode.'
Write-GuideLine
Write-GuideLine '## Experience'
Write-GuideLine
Write-GuideLine "Qualifying work earns $([RimDND.Experience]::Work) XP per check up to $([RimDND.Experience]::WorkCap) XP a day. Recent combat earns $([RimDND.Experience]::Combat) XP per check without a daily cap. Defeating an enemy also awards shared XP based on the enemy’s combat power and class level."
Write-GuideLine
Write-GuideLine 'When an enemy goes down or dies, classed colonists below the level cap who exchanged blows with that enemy on the same map in the past in-game hour split the reward. An enemy pays out only once. Prisoners and player pawns give no defeat XP.'
Write-GuideLine
$pool = [RimDND.Experience]::Defeat(40,0)
Write-GuideLine "For example, an unclassed enemy with 40 combat power is worth $pool XP. Two eligible colonists each earn $($pool/2) XP. At class level 2 the same enemy is worth $([RimDND.Experience]::Defeat(40,2)) XP in total."
Write-GuideLine
Write-GuideLine 'The totals follow the [2024 character advancement table](https://www.dndbeyond.com/sources/dnd/br-2024/creating-a-character). Older saves keep their earned levels and progress toward the next level.'
Write-GuideLine
Write-GuideLine '| Level | Cost | Total XP | Level | Cost | Total XP |'
Write-GuideLine '|---:|---:|---:|---:|---:|---:|'
foreach ($level in 1..10) {
    $columns = foreach ($targetLevel in $level,($level+10)) {
        $cost = [RimDND.Experience]::Cost($targetLevel-1)
        $total = [RimDND.Experience]::Total($targetLevel)
        $targetLevel
        $cost.ToString('N0',[CultureInfo]::InvariantCulture)
        $total.ToString('N0',[CultureInfo]::InvariantCulture)
    }
    Write-GuideLine "| $($columns -join ' | ') |"
}
Write-GuideLine
Write-GuideLine '## Hit points and damage resistance'
Write-GuideLine
Write-GuideLine 'Your first character level grants the full hit die of your starting class. Every later level grants half the die of the class you just advanced, plus 1. Switching classes never grants another full die. Constitution affects stats separately.'
Write-GuideLine
Write-GuideLine '| Classes | Hit die | Starting HP | HP per later level |'
Write-GuideLine '|---|---:|---:|---:|'
foreach ($group in ($paths | Group-Object { [RimDND.Progression]::Die($_) } | Sort-Object { [int]$_.Name } -Descending)) {
    $die = [int]$group.Name
    Write-GuideLine "| $($group.Group -join ', ') | d$die | $die | +$($die/2+1) |"
}
Write-GuideLine
Write-GuideLine 'Hit points reduce the incoming damage factor in RimWorld. They do not deplete when you take a hit. Resistance is **HP ÷ (50 + HP)** and combines multiplicatively with other damage modifiers.'
Write-GuideLine
Write-GuideLine 'A Fighter who takes two Wizard levels gains 10 + 4 + 4 = 18 HP. That reduces incoming damage by about 26.5%. With the Defense fighting style, a 20-damage hit becomes 20 × 50/68 × 0.95 ≈ 14 damage before other modifiers.'
Write-GuideLine
Write-GuideLine '## Proficiency and expertise'
Write-GuideLine
Write-GuideLine 'Choose one proficiency at rank 1 of your first class and rank 3 of each later class. If you already know every proficiency offered, skip the choice. All proficiencies use **total character level**, including those you just learned. Training bonuses to the same stat add together before applying the multiplier.'
Write-GuideLine
Write-GuideLine '| Character level | Proficient | Expert |'
Write-GuideLine '|---|---:|---:|'
foreach ($first in 1,5,9,13,17) {
    $multiplier = [RimDND.Progression]::Tier($first)
    Write-GuideLine "| $first–$($first+3) | ×$multiplier | ×$($multiplier*2) |"
}
Write-GuideLine
Write-GuideLine '**Expertise** doubles one known proficiency, including one just learned. You can take expertise in each proficiency once. If no eligible option remains, that choice is skipped. For example, Fighter 4 grants +5% carrying capacity from Athletics. Taking Rogue 1 brings the character to level 5, raising Athletics to +10%. Choosing Athletics expertise doubles that to +20%.'
Write-GuideLine
Write-GuideLine 'When loading an older save, duplicate training changes to an available proficiency and old expertise choices move to eligible proficiencies.'
Write-GuideLine
Write-GuideLine '| Proficiency | Bonus per tier |'
Write-GuideLine '|---|---|'
$trainingNames = $paths | ForEach-Object { [RimDND.Progression]::Trainings($_) } | Sort-Object -Unique
foreach ($name in $trainingNames) { Write-GuideLine "| $name | $(Format-GuideLabel ([RimDND.Progression]::Describe($name))) |" }

$featureCount = $decisionCount = $subCount = $reservedCount = 0
foreach ($path in $paths) {
    Write-GuideLine
    Write-GuideLine "## $path"
    Write-GuideLine
    Write-GuideLine "**Proficiencies** · $([RimDND.Progression]::Trainings($path) -join ' · ')"
    if ($path -eq 'Wizard') {
        Write-GuideLine
        Write-GuideLine 'Starter slots equal Wizard rank + 1. Refill after four hours of sleep or 24 hours from first use. Offensive spells share a five-second cooldown, require line of sight within 24 cells and can hit allies or start fires.'
    }
    $options = [RimDND.ClassCatalog]::Options($path)
    $unlock = [RimDND.GuideRules]::HeroUnlock($path)
    $sharedPower = [RimDND.GuideRules]::HeroAvailable($path,'')
    foreach ($sub in (@('') + $options)) {
        if ($sub) {
            $subCount++
            Write-GuideLine
            Write-GuideLine "### $sub"
        }
        Write-GuideLine
        Write-GuideLine '| Rank | Features and effects |'
        Write-GuideLine '|---:|---|'
        $features = @([RimDND.ClassCatalog]::For($path,$sub) | Where-Object { $_.Subclass -ceq $sub })
        foreach ($rank in 1..20) {
            $row = [Collections.Generic.List[string]]::new()
            if (!$sub) {
                if ($rank -eq 3) { $row.Add("**Choose a subclass** · $($options -join ', ')") }
                if ([RimDND.Progression]::ASI($path,$rank)) { $row.Add('**Ability improvement** · +2 points') }
                if ($rank -eq 19) { $row.Add('Reserved · Epic feat') }
                if ($path -eq 'Fighter') {
                    if ($rank -eq 1) {
                        $row.Add('**Fighting Style** · choose one')
                        foreach ($style in [RimDND.Progression]::Styles) { $row.Add("$style · $(Format-GuideLabel ([RimDND.Progression]::Describe($style)))") }
                    }
                    if ($rank -eq 2) { $row.Add('**Action Surge** (active). For 10 seconds, aim time and attack cooldowns drop 35% and work speed rises 50%. Recharges in 6 hours.') }
                    if ($rank -eq 11) { $row.Add('**Extra Attack** · cooldowns ÷3') }
                    if ($rank -eq 20) { $row.Add('**Extra Attack** · cooldowns ÷4') }
                }
                if ($path -eq 'Wizard') {
                    switch ($rank) {
                        1 {
                            $row.Add('**Fire Bolt** (active). Free shot for 10 + INT modifier flame damage, minimum 1.')
                            $row.Add('**Mage Armor** (active). Spend 1 slot to block up to 30 ranged damage for 6 hours. Shield belts interfere.')
                        }
                        2 { $row.Add('**Arcane Recovery** (active). Recover 1 slot once per rest cycle.') }
                        3 { $row.Add('**Scorching Ray** (active). Spend 2 slots for three shots dealing 9 flame damage each.') }
                    }
                }
            } else {
                if ($path -eq 'Wizard' -and $sub -eq 'Evocation' -and $rank -eq 3) { $row.Add('Starter attacks deal +2 damage per hit.') }
                $variant = [RimDND.GuideRules]::HeroVariant($path,$sub)
                if ($variant -and $rank -eq [Math]::Max(3,$unlock)) { $row.Add($variant) }
            }
            if ($rank -eq $unlock -and (!$sub -or !$sharedPower) -and [RimDND.GuideRules]::HeroAvailable($path,$sub)) {
                $row.Add((Format-GuidePower $path $rank))
            }
            $reaction = [RimDND.GuideRules]::ReactionText($path,$sub,$rank)
            if ($reaction -and (!$sub -or !$reaction.Equals([RimDND.GuideRules]::ReactionText($path,'',$rank)))) {
                $row.Add("**Automatic** · $reaction")
            }
            if ($rank -eq [RimDND.ClassCatalog]::ExtraAt($path,$sub) -and (!$sub -or $rank -ne [RimDND.ClassCatalog]::ExtraAt($path,''))) {
                $row.Add('**Extra Attack** · cooldowns ÷2')
            }
            $decision = [RimDND.ClassCatalog]::PickAt($path,$rank,$sub)
            if ($decision -and $decision.Subclass -ceq $sub) {
                $decisionCount++
                if ($decision.Expertise) {
                    $row.Add("**$($decision.Title)** · Double one known proficiency that lacks expertise, if available.")
                } else {
                    $row.Add("**$($decision.Title)** · choose one")
                }
                foreach ($name in $decision.Options) {
                    $choice = [RimDND.ClassCatalog]::Choice($name)
                    $row.Add("• $name · $(Format-GuideStats $choice)")
                }
            }
            foreach ($feature in $features) {
                if ($feature.Rank -ne $rank) { continue }
                $featureCount++
                if ($feature.Reserved) {
                    $reservedCount++
                    $row.Add("Reserved · **$($feature.Name)** · $($feature.Description)")
                } else {
                    $row.Add("**$($feature.Name)** · $($feature.Description) $(Format-GuideStats $feature)")
                }
            }
            $tier = [RimDND.GuideRules]::SpellTier($path,$sub,$rank)
            if ($tier -and (!$sub -or ![RimDND.GuideRules]::SpellTier($path,'',$rank))) {
                $row.Add("Reserved · Tier $tier slots")
            }
            if (!$row.Count -and !$sub) { $row.Add('No new base feature. Check your subclass below.') }
            if ($row.Count) { Write-GuideLine "| $rank | $(($row -join '<br>').Replace('|','&#124;')) |" }
        }
    }
}
Write-GuideLine
Write-GuideLine '_Generated from the mod catalog with Tests/ClassGuide.ps1._'
if ($paths.Count -ne 12 -or $subCount -ne 48 -or !$decisionCount -or !$reservedCount) { throw 'Incomplete class guide' }
foreach ($path in $paths) {
    $start = $lines.IndexOf("## $path")
    $end = $lines.IndexOf("### $([RimDND.ClassCatalog]::Options($path)[0])",$start)
    $ranks = foreach ($line in $lines[$start..$end]) { if ($line -match '^\| (\d+) \|') { $Matches[1] } }
    if (($ranks -join ',') -ne (1..20 -join ',')) { throw "Incomplete ranks for $path" }
}
$target = Join-Path $PSScriptRoot '../CLASS_GUIDE.md'
[IO.File]::WriteAllText($target,($lines -join "`n")+"`n")
"Generated $($paths.Count) classes, $subCount subclasses, $decisionCount decisions and $featureCount catalog features ($reservedCount reserved)."

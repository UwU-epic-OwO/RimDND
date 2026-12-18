$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot '../Source'
$files = 'Experience.cs','Progression.cs','ClassCatalog.cs','MagicClasses.cs','Martial.cs','ClassDecisions.cs' | ForEach-Object { Join-Path $source $_ }
Add-Type -Path $files

function Assert-Progression($condition, [string]$reason) {
    if (!$condition) { throw $reason }
}

function Assert-RejectedStep($state, $path, $training, $style, $subclass, $choice = $null) {
    $before = $state.Pack()
    Assert-Progression (!$state.Take($path, $training, $style, $subclass, $choice)) "Accepted $path '$training' '$style' '$subclass' '$choice' from $before"
    Assert-Progression ($state.Pack() -ceq $before) "Rejected step modified $before"
}

function Restore-Progression($state) {
    $packed = $state.Pack()
    Assert-Progression ($packed.StartsWith('3|')) 'Expected save version 3'
    $copy = [RimDND.Progression]::Unpack($packed)
    Assert-Progression ($copy.Pack() -ceq $packed -and $copy.Points -eq $state.Points) "Round trip failed for $packed"
    return $copy
}

# Independent cumulative totals from the 2024 character advancement table.
$thresholds = 0,0,300,900,2700,6500,14000,23000,34000,48000,64000,85000,100000,120000,140000,165000,195000,225000,265000,305000,355000
foreach ($level in 0..19) {
    Assert-Progression ([RimDND.Experience]::Cost($level) -eq ($thresholds[$level+1]-$thresholds[$level])) "XP cost after level $level"
    Assert-Progression ([RimDND.Experience]::Total($level+1) -eq $thresholds[$level+1]) "XP total after level $level"
}
Assert-Progression ([RimDND.Experience]::Cost(20) -eq 0) 'XP beyond the level cap'
Assert-Progression ([RimDND.Experience]::Migrate(1,945) -eq 600) 'Banked full level plus half the next level'
Assert-Progression ([RimDND.Experience]::Work -eq 20 -and [RimDND.Experience]::WorkCap -eq 2000 -and [RimDND.Experience]::Combat -eq 50) 'XP award rates'
Assert-Progression ([RimDND.Experience]::Defeat(39,0) -eq 100 -and [RimDND.Experience]::Defeat(40,0) -eq 200) 'Defeat band boundary'
Assert-Progression ([RimDND.Experience]::Defeat(40,2) -eq 450 -and [RimDND.Experience]::Rating(40,2) -eq '2') 'Classed defeat rating'
Assert-Progression ([RimDND.Experience]::Defeat(9000,20) -eq 155000 -and [RimDND.Experience]::RaidCost(10000,20) -eq 10000) 'Top defeat band'

$paths = [Enum]::GetValues([RimDND.PathClass])
$fighter = [RimDND.PathClass]::Fighter
$wizard = [RimDND.PathClass]::Wizard
$style = [RimDND.Progression]::Styles[0]
$stats = @('SmoothingSpeed','WorkSpeedGlobal')
$stats += [regex]::Matches((Get-Content "$source/Effects.cs" -Raw), '"(\w+)",\s*new Effect\(') | ForEach-Object { $_.Groups[1].Value }
Assert-Progression ($paths.Length -eq 12) 'Expected twelve classes'
$count = 0
foreach ($path in $paths) {
    $options = [RimDND.ClassCatalog]::Options($path)
    Assert-Progression ($options.Count -eq 4 -and ($options | Sort-Object -Unique).Count -eq 4) "Subclass options for $path"
    $trainings = [RimDND.Progression]::Trainings($path)
    $asiRanks = @(4,8,12,16)
    if ($path -eq $fighter) { $asiRanks += 6,14 }
    if ($path -eq 'Rogue') { $asiRanks += 10 }

    foreach ($option in $options) {
        $training = $trainings[$count % $trainings.Length]
        $count++
        $features = @([RimDND.ClassCatalog]::For($path, $option))
        Assert-Progression (($features | Where-Object { $_.Subclass -ceq $option -and $_.Rank -eq 3 })) "Missing level 3 for $option"
        foreach ($feature in $features) {
            Assert-Progression ($feature.Rank -in 1..20 -and $feature.Name) "Invalid feature on $option"
            if ($feature.Reserved) { Assert-Progression (!$feature.Changes.Count) "Reserved stat change on $($feature.Name)" }
            foreach ($key in $feature.Changes.Keys) {
                Assert-Progression ($key -cin $stats) "Unknown $key on $($feature.Name)"
            }
        }
        $state = [RimDND.Progression]::new()
        $points = 0
        foreach ($rank in 1..20) {
            $context = "$path / $option at $rank"
            $cost = $thresholds[$rank]-$thresholds[$rank-1]
            $pick = if ($rank -eq 1) { $training } else { '' }
            $stance = if ($rank -eq 1 -and $path -eq $fighter) { $style } else { '' }
            $sub = if ($rank -eq 3) { $option } else { '' }
            $decision = $state.NextDecision($path,$sub,$pick)
            $choice = if ($decision) { $decision.Options[0] } else { '' }
            Assert-Progression ($state.CanTake($path) -and $state.Cost -eq $cost) "Eligibility or price at $context"
            Assert-Progression ($state.NeedsTraining($path) -eq ($rank -eq 1)) "Training timing at $context"
            if ($cost) {
                $state.XP = $cost-1
                Assert-RejectedStep $state $path $pick $stance $sub $choice
            }
            $state.XP = $cost+17
            if ($rank -eq 1) {
                Assert-RejectedStep $state $path 'invalid' $stance ''
                Assert-RejectedStep $state $path $pick 'invalid' ''
                Assert-RejectedStep $state $path $pick $stance $option
            }
            if ($rank -eq 3) {
                Assert-RejectedStep $state $path '' '' ''
                Assert-RejectedStep $state $path '' '' 'invalid'
            }
            Assert-RejectedStep $state $path $pick $stance $sub 'invalid'
            if ($decision) {
                Assert-RejectedStep $state $path $pick $stance $sub ''
                foreach ($candidate in $decision.Options) {
                    $trial = Restore-Progression $state
                    Assert-Progression ($trial.Take($path,$pick,$stance,$sub,$candidate)) "Rejected $candidate at $context"
                    $trial = Restore-Progression $trial
                    Assert-Progression ($trial.Pick($rank) -ceq $candidate) "Lost $candidate at $context"
                }
            }
            Assert-Progression ($state.Take($path,$pick,$stance,$sub,$choice)) "Failed at $context"
            if ($rank -in $asiRanks) { $points += 2 }
            Assert-Progression ($state.Points -eq $points -and $state.XP -eq 17) "ASI or XP at $context"
            Assert-Progression ($state.Level -eq $rank -and $state.Rank($path) -eq $rank) "Rank at $context"
            if ($rank -ge 3) { Assert-Progression ($state.Subclass($path) -ceq $option) "Lost $option" }
            if ($path -eq $fighter) {
                $attacks = 1 + [int]($rank -ge 5) + [int]($rank -ge 11) + [int]($rank -eq 20)
                Assert-Progression ($state.Attacks -eq $attacks) "Attack count at $context"
            }
            $state = Restore-Progression $state
        }
        $state.XP = 100000
        Assert-Progression (!$state.CanTake($path)) "Missing cap for $option"
        Assert-RejectedStep $state $path '' '' ''
        foreach ($key in $stats) {
            $factor = $state.Factor($key)
            Assert-Progression ([double]::IsFinite($factor) -and $factor -gt 0) "Invalid $key on $option"
        }

        $scores = [int[]](19,10,10,10,10,20)
        $before = $state.Pack()
        foreach ($bad in @((0,0,0,0,0,0),(2,0,0,0,0,0),(0,-1,0,0,0,0),(0,0,0,0,0,1),(0,9,9,0,0,0),(0,1))) {
            Assert-Progression (!$state.Spend($scores,$bad) -and $state.Pack() -ceq $before) "Invalid spend on $option"
        }
        Assert-Progression ($state.Spend($scores, (1,1,0,0,0,0))) "Spend failed for $option"
        $state = Restore-Progression $state
        Assert-Progression ($state.Spent(0) -eq 1 -and $state.Spent(1) -eq 1 -and $state.Points -eq ($points-2)) "Spend persistence on $option"
    }
}

# Take every class once, then advance eight of them in reverse order.
$state = [RimDND.Progression]::new()
$state.XP = 355000
foreach ($path in ($paths + $paths[11..4])) {
    $training = if (!$state.Level) { 'Athletics' } else { '' }
    $stance = if (!$state.Level) { $style } else { '' }
    $decision = $state.NextDecision($path,'',$training)
    $choice = if ($decision) { $decision.Options[0] } else { '' }
    Assert-Progression ($state.Take($path,$training,$stance,'',$choice)) "Multiclass failed on $path"
}
$state = Restore-Progression $state
Assert-Progression (@($state.Classes).Count -eq 12 -and !$state.Points -and $state.Level -eq 20 -and !$state.XP) 'Multiclass counts or total XP'
Assert-RejectedStep $state $fighter '' '' ''

# All 20 ways to reach Fighter 3 / Wizard 3, including interrupted class runs.
$orders = 0
foreach ($mask in 0..63) {
    $bits = [Convert]::ToString($mask,2).PadLeft(6,'0')
    if (($bits -replace '0','').Length -ne 3) { continue }
    $orders++
    $state = [RimDND.Progression]::new()
    $state.XP = 18500
    $legacy = ''
    for ($i = 0; $i -lt 6; $i++) {
        $path = if ($bits[$i] -eq '1') { $fighter } else { $wizard }
        $legacy += $path.ToString()[0]
        $rank = $state.Rank($path)+1
        $needs = !$i -or ($bits[$i] -ne $bits[0] -and $rank -eq 3)
        $pick = if (!$needs) { '' } elseif ($path -eq $fighter) { 'Athletics' } else { 'Scholarship' }
        $stance = if ($path -eq $fighter -and $rank -eq 1) { $style } else { '' }
        $sub = if ($rank -ne 3) { '' } elseif ($path -eq $fighter) { 'Champion' } else { 'Evocation' }
        Assert-Progression ($state.NeedsTraining($path) -eq $needs) "Training timing at $legacy"
        if ($stance) { Assert-RejectedStep $state $path $pick '' $sub }
        if ($pick) { Assert-RejectedStep $state $path '' $stance $sub }
        Assert-Progression ($state.Take($path,$pick,$stance,$sub)) "Failed level $legacy"
        $state = Restore-Progression $state
        Assert-Progression ($state.ClassAt($i+1) -eq $path) "Order at $legacy"
    }
    # Halfway from level 6 to 7 on the old 1050 XP cost becomes 4500 of 9000 XP.
    $old = [RimDND.Progression]::Unpack("1|525|$legacy|$style|Athletics|Scholarship")
    Assert-Progression ($old.Pack() -ceq $state.Pack()) "Legacy import $legacy"
}

$valid = $state.Pack()

# Expertise can apply to a proficiency gained on the same level.
$rogue = [RimDND.PathClass]::Rogue
$bard = [RimDND.PathClass]::Bard
$state = [RimDND.Progression]::new()
$state.XP = 355000
Assert-Progression (!$state.ExpertiseOptions().Count -and $state.ExpertiseOptions('Athletics')[0] -ceq 'Athletics') 'Pending proficiency missing'
Assert-RejectedStep $state $rogue 'Athletics' '' '' 'Scouting'
Assert-Progression ($state.Take($rogue,'Athletics','','','Athletics')) 'Rogue rank 1 expertise'
Assert-Progression ($state.IsExpert('Athletics') -and !$state.ExpertiseOptions().Count) 'Duplicate expertise offered'
Assert-Progression ($state.Take($bard,'','','','')) 'Bard dip'
Assert-Progression ($null -eq $state.NextDecision($bard)) 'Exhausted expertise should skip'
Assert-RejectedStep $state $bard '' '' '' 'Athletics'
Assert-Progression ($state.Take($bard,'','','','')) 'Bard unable to skip exhausted choices'
Assert-Progression ($state.Take($bard,'Diplomacy','','Lore','')) 'Bard proficiency'
foreach ($rank in 2..5) {
    $sub = if ($rank -eq 3) { 'Thief' } else { '' }
    Assert-Progression ($state.Take($rogue,'','',$sub,'')) "Rogue rank $rank"
}
Assert-Progression (($state.NextDecision($rogue).Options -join ',') -ceq 'Diplomacy') 'Only unused proficiency should remain'
Assert-RejectedStep $state $rogue '' '' '' 'Athletics'
Assert-Progression ($state.Take($rogue,'','','','Diplomacy')) 'Expertise in a different class proficiency'
$state = Restore-Progression $state
Assert-Progression ($state.IsExpert('Diplomacy') -and $state.Multiplier($bard) -eq 2 -and $state.Multiplier($rogue) -eq 4) 'Tier must follow granting class'
Assert-Progression ([Math]::Abs($state.Factor('CarryingCapacity')-1.20) -lt 0.000001) 'Rogue Athletics bonus'
$oldExpert = ($state.Pack() -replace '^3\|','2|' -replace '\|Athletics,,,,,,,,Diplomacy\|','|Tinkering,,Oratory,,,,,,Infiltration|')
Assert-Progression ($oldExpert.Contains('Tinkering')) 'Invalid old expertise fixture'
$migrated = [RimDND.Progression]::Unpack($oldExpert)
Assert-Progression ($migrated.Level -eq 9 -and $migrated.Pick(1) -ceq 'Athletics' -and !$migrated.Pick(3) -and $migrated.Pick(9) -ceq 'Diplomacy') 'Legacy expertise migration'

# A new class must choose a different proficiency. Old duplicates migrate deterministically.
$state = [RimDND.Progression]::new()
$state.XP = 100000
foreach ($path in $fighter, [RimDND.PathClass]::Barbarian) {
    foreach ($rank in 1..5) {
        $pick = if ($state.NeedsTraining($path)) { $state.AvailableTrainings($path)[0] } else { '' }
        $stance = if ($path -eq $fighter -and $rank -eq 1) { 'Dueling' } else { '' }
        $sub = if ($rank -eq 3) { [RimDND.ClassCatalog]::Options($path)[0] } else { '' }
        if ($path -eq 'Barbarian' -and $rank -eq 3) {
            Assert-Progression ('Athletics' -notin $state.AvailableTrainings($path)) 'Known proficiency offered'
            Assert-RejectedStep $state $path 'Athletics' '' $sub ''
        }
        Assert-Progression ($state.Take($path,$pick,$stance,$sub)) "Training at $path $rank"
    }
}
$state = Restore-Progression $state
Assert-Progression ($state.Attacks -eq 2) 'Extra Attack stacked across classes'
Assert-Progression ([Math]::Abs($state.Factor('CarryingCapacity') - 1.10*1.15) -lt 0.000001) 'Athletics and Champion'
$duplicate = $state.Pack().Replace('Field Engineering','Athletics')
$oldDuplicate = [RimDND.Progression]::Unpack(($duplicate -replace '^3\|\d+\|','2|705|'))
Assert-Progression ($oldDuplicate.Level -eq 10 -and $oldDuplicate.Training('Barbarian') -ceq 'Field Engineering' -and $oldDuplicate.XP -eq 10500) 'Legacy duplicate or XP migration'

# Four classes can learn the entire Barbarian proficiency list before Barbarian 3.
$state = [RimDND.Progression]::new()
$state.XP = 355000
Assert-Progression ($state.Take($fighter,'Athletics',$style,'','')) 'Starting proficiency'
foreach ($entry in @(@('Rogue','Field Engineering'),@('Druid','Animal Handling'),@('Monk','Scouting'),@('Barbarian',''))) {
    $path = [RimDND.PathClass]$entry[0]
    foreach ($rank in 1..3) {
        $training = if ($rank -eq 3) { $entry[1] } else { '' }
        $sub = if ($rank -eq 3) { [RimDND.ClassCatalog]::Options($path)[0] } else { '' }
        $decision = $state.NextDecision($path,$sub,$training)
        $choice = if ($decision) { $decision.Options[0] } else { '' }
        if ($rank -eq 3 -and $path -eq 'Barbarian') {
            Assert-Progression (!$state.NeedsTraining($path) -and !$state.AvailableTrainings($path).Count) 'Exhausted proficiency must skip'
            Assert-RejectedStep $state $path 'Athletics' '' $sub $choice
        }
        Assert-Progression ($state.Take($path,$training,'',$sub,$choice)) "Proficiency exhaustion at $path $rank"
    }
}
$state = Restore-Progression $state
Assert-Progression (!$state.Training('Barbarian')) 'Exhausted class gained duplicate proficiency'

foreach ($bad in '', 'garbage', '1|9999999999999999999999|W|||Medicine', '1|-1|W|||Medicine',
    '1|8|WX|||Medicine', '1|8|F||Athletics|', '1|8|F|Defense|Medicine|',
    ($valid -replace 'Athletics','Bogus'), ($valid -replace 'Champion','Bogus'),
    $duplicate, ($valid -replace '\|0,0,0,0,0,0$','|1,0,0,0,0,0'), ($valid -replace '^3','4')) {
    $decoded = [RimDND.Progression]::Unpack($bad)
    Assert-Progression (!$decoded.Level -and !$decoded.XP) "Malformed save granted levels or XP from $bad"
}
"PASS: $count subclasses through level 20, 355000 XP, proficiency and expertise, ASI spending, 12 classes, $orders interleavings, save versions 1–3."

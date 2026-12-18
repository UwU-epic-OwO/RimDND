$ErrorActionPreference = 'Stop'
$source = Join-Path $PSScriptRoot '../Source'
$files = 'Progression.cs','ClassCatalog.cs','MagicClasses.cs','Martial.cs','ClassDecisions.cs' | ForEach-Object { Join-Path $source $_ }
Add-Type -Path $files

function Assert-Progression($condition, [string]$reason) {
    if (!$condition) { throw $reason }
}

function Assert-RejectedStep($state, $path, $training, $style, $subclass) {
    $before = $state.Pack()
    Assert-Progression (!$state.Take($path, $training, $style, $subclass)) "Accepted $path '$training' '$style' '$subclass' from $before"
    Assert-Progression ($state.Pack() -ceq $before) "Rejected step modified $before"
}

function Restore-Progression($state) {
    $packed = $state.Pack()
    $copy = [RimDND.Progression]::Unpack($packed)
    Assert-Progression ($copy.Pack() -ceq $packed -and $copy.Points -eq $state.Points) "Round trip failed for $packed"
    return $copy
}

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
            $cost = if ($rank -eq 1) { 0 } else { 600 + 90*($rank-2) }
            $pick = if ($rank -eq 1) { $training } else { '' }
            $stance = if ($rank -eq 1 -and $path -eq $fighter) { $style } else { '' }
            $sub = if ($rank -eq 3) { $option } else { '' }
            Assert-Progression ($state.CanTake($path) -and $state.Cost -eq $cost) "Eligibility or price at $context"
            Assert-Progression ($state.NeedsTraining($path) -eq ($rank -eq 1)) "Training timing at $context"
            if ($cost) {
                $state.XP = $cost-1
                Assert-RejectedStep $state $path $pick $stance $sub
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
            Assert-Progression ($state.Take($path,$pick,$stance,$sub)) "Failed at $context"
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
$state.XP = 100000
foreach ($path in ($paths + $paths[11..4])) {
    $training = if (!$state.Level) { 'Athletics' } else { '' }
    $stance = if (!$state.Level) { $style } else { '' }
    Assert-Progression ($state.Take($path,$training,$stance,'')) "Multiclass failed on $path"
}
$state = Restore-Progression $state
Assert-Progression (@($state.Classes).Count -eq 12 -and !$state.Points -and $state.Level -eq 20) 'Multiclass counts'
Assert-RejectedStep $state $fighter '' '' ''

# All 20 ways to reach Fighter 3 / Wizard 3, including interrupted class runs.
$orders = 0
foreach ($mask in 0..63) {
    $bits = [Convert]::ToString($mask,2).PadLeft(6,'0')
    if (($bits -replace '0','').Length -ne 3) { continue }
    $orders++
    $state = [RimDND.Progression]::new()
    $state.XP = 10000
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
    $old = [RimDND.Progression]::Unpack("1|$($state.XP)|$legacy|$style|Athletics|Scholarship")
    Assert-Progression ($old.Pack() -ceq $state.Pack()) "Legacy import $legacy"
}

$valid = $state.Pack()

# Shared training adds across classes before the Champion's separate factor.
$state = [RimDND.Progression]::new()
$state.XP = 100000
foreach ($path in $fighter, [RimDND.PathClass]::Barbarian) {
    foreach ($rank in 1..5) {
        $pick = if ($state.NeedsTraining($path)) { 'Athletics' } else { '' }
        $stance = if ($path -eq $fighter -and $rank -eq 1) { 'Dueling' } else { '' }
        $sub = if ($rank -eq 3) { [RimDND.ClassCatalog]::Options($path)[0] } else { '' }
        Assert-Progression ($state.Take($path,$pick,$stance,$sub)) "Shared training at $path $rank"
    }
}
$state = Restore-Progression $state
Assert-Progression ($state.Attacks -eq 2) 'Extra Attack stacked across classes'
Assert-Progression ([Math]::Abs($state.Factor('CarryingCapacity') - 1.20*1.15) -lt 0.000001) 'Shared Athletics tiers'

foreach ($bad in '', 'garbage', '1|9999999999999999999999|W|||Medicine', '1|-1|W|||Medicine',
    '1|8|WX|||Medicine', '1|8|F||Athletics|', '1|8|F|Defense|Medicine|',
    ($valid -replace 'Athletics','Bogus'), ($valid -replace 'Champion','Bogus'),
    ($valid -replace '\|0,0,0,0,0,0$','|1,0,0,0,0,0'), ($valid -replace '^2','3')) {
    $decoded = [RimDND.Progression]::Unpack($bad)
    Assert-Progression (!$decoded.Level -and !$decoded.XP) "Malformed save granted levels or XP from $bad"
}
"PASS: $count subclasses through level 20, ASI spending, 12-class progression, $orders interleavings, legacy and modern saves."

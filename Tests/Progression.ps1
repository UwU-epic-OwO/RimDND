$ErrorActionPreference = 'Stop'
Add-Type -Path "$PSScriptRoot/../Source/Progression.cs"

function Assert-Progression($condition, [string]$reason) {
    if (!$condition) { throw $reason }
}

function Assert-RejectedStep($state, $path, $training, $style) {
    $before = $state.Pack()
    $bank = $state.XP
    Assert-Progression (!$state.Take($path, $training, $style)) "Accepted $path '$training' '$style' from $before"
    Assert-Progression ($state.Pack() -ceq $before -and $state.XP -eq $bank) "Rejected step modified $before"
}

$fighter = [RimDND.PathClass]::Fighter
$wizard = [RimDND.PathClass]::Wizard
$style = [RimDND.Progression]::Styles[0]
$magic = [RimDND.Progression]::Trainings($wizard)[0]
foreach ($path in $fighter, $wizard) {
    foreach ($training in [RimDND.Progression]::Trainings($path)) {
        $state = [RimDND.Progression]::new()
        $choice = if ($path -eq $fighter) { $style } else { '' }
        Assert-Progression ($state.Take($path, $training, $choice)) "Invalid starting option $training"
        Assert-Progression ([RimDND.Progression]::Describe($training)) "Missing description for $training"
    }
}

# All 20 ways to reach Fighter 3 / Wizard 3, including interrupted class runs.
$orders = 0
foreach ($mask in 0..63) {
    $bits = [Convert]::ToString($mask, 2).PadLeft(6, '0')
    if (($bits -replace '0','').Length -ne 3) { continue }
    $orders++
    $state = [RimDND.Progression]::new()
    $f = $w = 0
    for ($i = 0; $i -lt 6; $i++) {
        $isFighter = $bits[$i] -eq '1'
        $path = if ($isFighter) { $fighter } else { $wizard }
        $rank = if ($isFighter) { $f } else { $w }
        $needs = $i -eq 0 -or ($bits[$i] -ne $bits[0] -and $rank -eq 2)
        $training = if (!$needs) { '' } elseif ($isFighter) { 'Athletics' } else { $magic }
        $choice = if ($isFighter -and !$f) { $style } else { '' }
        $context = "$bits level $($i+1)"
        Assert-Progression ($state.CanTake($path) -and $state.Cost -eq (600*$i)) "Eligibility or cost at $context"
        Assert-Progression ($state.NeedsTraining($path) -eq $needs) "Wrong training timing at $context"
        if ($i) {
            $state.XP = 600*$i - 1
            Assert-RejectedStep $state $path $training $choice
        }
        $state.XP = 600*$i + 17
        Assert-RejectedStep $state $path 'invalid' $choice
        Assert-RejectedStep $state $path $training 'invalid'
        if ($training) { Assert-RejectedStep $state $path '' $choice }
        if ($choice) { Assert-RejectedStep $state $path $training '' }
        Assert-Progression ($state.Take($path, $training, $choice)) "Failed valid step at $context"
        if ($isFighter) { $f++ } else { $w++ }
        $packed = $state.Pack()
        $state = [RimDND.Progression]::Unpack($packed)
        Assert-Progression ($state.Pack() -ceq $packed -and $state.XP -eq 17) "Save or XP mismatch at $context"
        Assert-Progression ($state.Level -eq ($i+1) -and $state.Fighter -eq $f -and $state.Wizard -eq $w) "Counts at $context"
        for ($j = 0; $j -le $i; $j++) {
            $expected = if ($bits[$j] -eq '1') { $fighter } else { $wizard }
            Assert-Progression ($state.ClassAt($j+1) -eq $expected) "Order at $context"
        }
        $trained = $bits[0] -eq '1' -or $f -eq 3
        $carry = if ($trained) { 1.05 } else { 1.0 }
        Assert-Progression ([Math]::Abs($state.Factor('CarryingCapacity') - $carry) -lt 0.000001) "Athletics at $context"
        if ($f) { Assert-Progression ($state.Style -ceq $style) "Style at $context" }
        if ($trained) { Assert-Progression ($state.FighterTraining -ceq 'Athletics') "Fighter training at $context" }
        if ($bits[0] -eq '0' -or $w -eq 3) { Assert-Progression ($state.WizardTraining -ceq $magic) "Wizard training at $context" }
    }
    $state.XP = 100000
    foreach ($path in $fighter, $wizard) {
        Assert-Progression (!$state.CanTake($path)) "Cap missing for $path"
        Assert-RejectedStep $state $path '' ''
    }
}

$state = [RimDND.Progression]::new()
Assert-RejectedStep $state $wizard 'Athletics' ''
Assert-RejectedStep $state $fighter $magic $style
foreach ($option in [RimDND.Progression]::Styles) {
    $state = [RimDND.Progression]::new()
    Assert-Progression ($state.Take($fighter, 'Scouting', $option)) "Style rejected $option"
    Assert-Progression ([RimDND.Progression]::Describe($option)) "Missing description for $option"
}
$state.XP = 3600
foreach ($rank in 1..3) {
    $choice = if ($rank -eq 3) { 'Investigation' } else { '' }
    Assert-Progression ($state.Take($wizard, $choice, '')) "Wizard $rank"
}
Assert-Progression ($state.XP -eq 0) 'Exact XP budget'
Assert-Progression ($state.Factor('HuntingStealth') -eq 1.09) 'Add overlapping positive bonuses'
Assert-Progression ($state.Factor('PawnTrapSpringChance') -eq 0.91) 'Add overlapping negative bonuses'

foreach ($bad in '', 'garbage', '1|9999999999999999999999|W|||Medicine', '1|-1|W|||Medicine',
    '2|8|W|||Medicine', '1|8|WX|||Medicine', '1|8|WWWW|||Medicine',
    '1|8|F||Athletics|', '1|8|F|Defense|Medicine|', ($packed -replace 'Athletics','Bogus')) {
    $decoded = [RimDND.Progression]::Unpack($bad)
    Assert-Progression ($decoded.Level -eq 0 -and $decoded.XP -eq 0) "Malformed save granted levels or XP from $bad"
}
"PASS: $orders class orders, training and style choices, XP costs, caps, save round trips and malformed input."

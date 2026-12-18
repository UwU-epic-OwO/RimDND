using namespace System.Drawing
using namespace System.Drawing.Drawing2D
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$folder=Join-Path $PSScriptRoot '../Textures/Things/RimRealms'
New-Item -ItemType Directory -Force -Path $folder | Out-Null
$image=[Bitmap]::new(512,512)
$g=[Graphics]::FromImage($image)
$g.SmoothingMode='AntiAlias'
$g.TranslateTransform(256,256)
function New-Stroke($hex,$width){
    $pen=[Pen]::new([Color]::FromArgb([Convert]::ToInt32($hex,16)),[single]$width)
    $pen.LineJoin='Round'
    $pen.StartCap=$pen.EndCap='Round'
    $pen
}
function Draw-Ring($pen,$r){$g.DrawEllipse($pen,-$r,-$r,(2*$r),(2*$r))}
function Draw-Kite($pen,[int]$y,[int]$w,[int]$h){
    $g.DrawPolygon($pen,[Point[]]@([Point]::new(0,$y-$h),[Point]::new($w,$y),[Point]::new(0,$y+$h),[Point]::new(-$w,$y)))
}
$path=[GraphicsPath]::new()
$path.AddEllipse(-255,-255,510,510)
$halo=[PathGradientBrush]::new($path)
$blend=[ColorBlend]::new(8)
$blend.Positions=[single[]]@(0,.11,.14,.32,.36,.55,.8,1)
$blend.Colors=[Color[]]@('0000ffef','b400e0dc','ed003d50','ed003744','cd00d6ca','83004864','b4009da4','f06effff' | ForEach-Object {[Color]::FromArgb([Convert]::ToInt32($_,16))})
$halo.InterpolationColors=$blend
$g.FillPath($halo,$path)
$gold=New-Stroke ffffd472 5
$light=New-Stroke fffff1b5 3
$blue=New-Stroke ff85ffff 4
$glow=New-Stroke 6900ffed 14
$shadow=New-Stroke cb003341 10
foreach($r in 221,174,56){Draw-Ring $shadow $r; Draw-Ring $gold $r}
foreach($r in 232,164,44){Draw-Ring $glow $r; Draw-Ring $blue $r}
Draw-Ring $light 214
Draw-Ring $light 181
# Six families of angular sigils, separated by the eight compass points.
for($i=0;$i -lt 48;$i++){
    if($i%6){
        $g.DrawLine($gold,0,-208,0,-187)
        $s=if($i%2){1}else{-1}
        $g.DrawLine($gold,0,-196,(8*$s),-205)
        $g.DrawLine($light,0,-192,(-8*$s),(-190-4*($i%5)))
        if($i%3){$g.DrawLine($light,(-8*$s),-206,0,-200)}
        if($i%4){$g.DrawLine($light,(8*$s),-197,0,-188)}
    }
    $g.RotateTransform(7.5)
}
$star=[PointF[]]@(for($i=0;$i -lt 8;$i++){
    $a=$i*3*[Math]::PI/4
    [PointF]::new(154*[Math]::Sin($a),-154*[Math]::Cos($a))
})
foreach($pen in $glow,$shadow,$gold,$light){$g.DrawPolygon($pen,$star)}
for($i=0;$i -lt 8;$i++){
    Draw-Kite $shadow -202 14 44
    Draw-Kite $gold -202 14 44
    Draw-Kite $blue -202 6 17
    $g.DrawLine($blue,0,-82,0,-122)
    $g.RotateTransform(22.5)
    Draw-Kite $blue -120 10 22
    $g.DrawLine($light,0,-99,0,-62)
    $g.RotateTransform(22.5)
}
foreach($i in 1..4){
    $g.DrawLine($shadow,0,-32,0,-6)
    $g.DrawLine($light,0,-32,0,-6)
    $g.RotateTransform(90)
}
Draw-Kite $gold 0 17 17
$g.Dispose()
$image.Save((Join-Path $folder 'Circle.png'),[Imaging.ImageFormat]::Png)
foreach($item in $image,$path,$halo,$gold,$light,$blue,$glow,$shadow){$item.Dispose()}

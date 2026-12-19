# Run with pwsh -STA -File Tools/PlanarSprites.ps1. Uses Windows vector geometry.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore,PresentationFramework,WindowsBase
$dest=Join-Path $PSScriptRoot '../Textures/Things/RimRealms/Spirits'
New-Item -ItemType Directory -Force -Path $dest|Out-Null
function Paint-Shape($fill,$path,$width=7,$stroke='211d26'){
    $brush=if($fill){[Windows.Media.Brushes]::Transparent.Clone();}
    if($fill){$brush.Color=[Windows.Media.ColorConverter]::ConvertFromString("#$fill")}
    $pen=if($width){[Windows.Media.Pen]::new([Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString("#$stroke")),$width)}
    if($pen){$pen.LineJoin='Round';$pen.StartLineCap='Round';$pen.EndLineCap='Round'}
    $ctx.DrawGeometry($brush,$pen,[Windows.Media.Geometry]::Parse($path))
}
function Paint-Pair([scriptblock]$draw){
    & $draw
    $ctx.PushTransform([Windows.Media.ScaleTransform]::new(-1,1,128,128))
    & $draw
    $ctx.Pop()
}
function Paint-Wing {
    Paint-Shape d2e4e7 'M99,126 C64,124 47,94 20,68 Q14,118 42,141 L27,135 Q28,168 61,178 L47,178 Q58,205 94,196 L109,164 Z'
    Paint-Shape fff8db 'M90,129 C55,110 51,104 24,77 Q22,110 57,136 L39,134 Q49,149 80,161 L61,162 Q71,178 94,174 Z' 0
    Paint-Shape '' 'M42,141 L64,151 M61,178 L76,181' 5
    Paint-Shape e8ad48 'M102,142 Q64,130 51,117 Q56,148 85,150 L71,151 Q78,168 101,166 Z' 4
}
function Paint-Celestial($side,$back){
    if(!$side -and !$back){Paint-Pair {Paint-Wing}}
    Paint-Shape f9eacc 'M97,116 Q78,132 88,169 L72,221 Q128,249 184,221 L168,169 Q178,132 159,116 Z'
    Paint-Shape '87a8b9' 'M89,147 Q85,163 94,168 L79,218 Q110,232 128,225 L103,207 L114,164 Z M159,152 Q164,192 143,229 L178,218 Z' 0
    Paint-Shape '' 'M80,209 Q128,231 176,209' 7 d99937
    if(!$side){
        Paint-Shape '287d85' 'M100,128 L156,128 L147,170 L150,217 L128,234 L106,217 L109,170 Z' 5
        Paint-Shape '' 'M113,180 L114,213 L128,224 L142,213 L143,180' 4 f6c452
        Paint-Shape d89937 'M89,132 L167,132 L166,155 L128,179 L90,155 Z' 5
        Paint-Shape fff5ae 'M128,135 L141,154 L128,171 L115,154 Z' 4
        Paint-Shape fff5ae 'M128,181 L134,197 L128,210 L122,197 Z' 0
    }else{
        Paint-Shape '287d85' 'M154,141 L164,144 L164,166 L179,219 L166,223 L154,182 Z' 4
        Paint-Shape f7c34e 'M157,125 L175,152 L161,175 L146,150 Z' 5
    }
    if($back){Paint-Pair {Paint-Wing}}
    if($side){$ctx.PushTransform([Windows.Media.TranslateTransform]::new(12,0))}
    Paint-Shape fff2d8 'M128,43 Q86,44 80,90 L70,127 Q88,144 128,149 Q168,144 186,127 L176,90 Q170,44 128,43 Z'
    Paint-Shape afc6ce 'M83,96 Q94,131 136,143 Q93,141 75,125 Z' 0
    if(!$back){
        if($side){
            Paint-Shape '313047' 'M160,71 Q183,85 180,122 L160,139 L136,128 Q138,99 160,71 Z' 6
            Paint-Shape fff9a3 'M158,99 Q171,94 169,106 Q167,121 159,116 Q154,113 158,99 Z' 0
            Paint-Shape '' 'M130,131 Q129,102 159,65' 6 e3ab3d
        }else{
            Paint-Shape '303048' 'M128,70 Q90,86 91,123 L128,142 L165,123 Q166,86 128,70 Z' 6
            Paint-Pair {Paint-Shape fff9a3 'M106,100 Q114,96 116,105 Q117,119 109,117 Q102,116 106,100 Z' 0}
            Paint-Shape '' 'M85,121 Q82,82 128,63 Q174,82 171,121' 6 e3ab3d
            Paint-Shape fff6a8 'M128,47 L137,63 L128,81 L119,63 Z' 4
        }
    }else{
        Paint-Shape '' 'M89,109 L128,135 L167,109' 6 e3ab3d
        Paint-Shape fcf3d5 'M128,87 L140,106 L128,125 L116,106 Z' 4
    }
    Paint-Shape '' 'M80,34 C80,17 176,17 176,34 C176,51 80,51 80,34 Z' 13
    Paint-Shape '' 'M80,34 C80,17 176,17 176,34 C176,51 80,51 80,34 Z' 7 ffd55c
    if($side){$ctx.Pop();$ctx.PushTransform([Windows.Media.TranslateTransform]::new(25,0));Paint-Wing;$ctx.Pop()}
}
function Paint-Horn {
    Paint-Shape a34330 'M94,96 C39,100 21,47 63,20 Q54,59 100,58 Z'
    Paint-Shape f6a548 'M59,29 Q35,59 69,77 L93,76 L94,63 Q55,61 59,29 Z' 0
    Paint-Shape '' 'M67,88 L76,60 M47,68 L59,57' 5
}
function Paint-Fiend($side,$back){
    Paint-Shape '822635' 'M73,140 L183,140 L192,227 L156,215 L144,236 L92,221 L66,228 Z'
    Paint-Shape '464150' 'M68,135 L128,109 L188,135 L168,197 L128,221 L88,197 Z'
    Paint-Shape '69616c' 'M79,141 L128,155 L175,141 L159,161 L128,177 L96,161 Z' 0
    Paint-Shape '' 'M87,173 L128,194 L169,173 M91,190 L128,210 L165,190' 6
    if(!$side){
        Paint-Pair {
            Paint-Shape '534657' 'M88,111 L43,111 L22,158 L58,169 L100,146 Z'
            Paint-Shape df6132 'M52,131 L28,92 L65,108 L76,128 Z' 6
            Paint-Shape '' 'M34,150 L58,156 L83,143' 5 e99843
        }
        if(!$back){
            Paint-Shape e35a26 'M95,138 L128,150 L161,138 L144,176 L128,190 L112,176 Z' 5
            Paint-Shape ffd861 'M128,146 L138,163 L128,181 L118,163 Z' 0
        }
        Paint-Pair {Paint-Horn}
    }else{$ctx.PushTransform([Windows.Media.TranslateTransform]::new(21,0))}
    Paint-Shape '922331' 'M128,48 Q71,44 73,94 L82,126 L103,131 L128,150 L153,131 L174,126 L183,94 Q185,44 128,48 Z'
    Paint-Shape cd4830 'M84,83 Q124,62 171,75 L176,103 L155,117 L128,139 L101,112 Z' 0
    if($back){
        Paint-Shape '40313b' 'M84,72 Q128,26 172,72 L165,112 L128,144 L91,112 Z' 6
        Paint-Shape '' 'M108,86 L128,112 L148,86' 7 ed8233
    }elseif($side){
        Paint-Horn
        Paint-Shape ffba33 'M147,94 L178,84 L167,104 L149,109 Z' 5
        Paint-Shape f4d597 'M152,120 L163,115 L161,133 Z' 3
    }else{
        Paint-Pair {
            Paint-Shape ffba33 'M85,85 L118,97 L113,110 L92,105 Z' 5
            Paint-Shape f4d597 'M100,116 L112,119 L109,133 Z' 3
        }
        Paint-Shape '4e3645' 'M115,50 L128,32 L141,50 L128,85 Z' 6
        Paint-Shape ffcc49 'M128,45 L134,52 L128,70 L122,52 Z' 0
    }
    if($side){
        $ctx.Pop()
        Paint-Shape '534657' 'M113,126 L72,116 L48,155 L84,176 L133,154 Z'
        Paint-Shape df6132 'M75,140 L46,97 L88,113 L104,135 Z' 6
        Paint-Shape '' 'M62,151 L87,163 L119,150' 5 e99843
    }
}
foreach($kind in 'celestial','fiend'){
    foreach($direction in 'south','east','north'){
        $visual=[Windows.Media.DrawingVisual]::new()
        $ctx=$visual.RenderOpen()
        & "Paint-$kind" ($direction -eq 'east') ($direction -eq 'north')
        $ctx.Close()
        $bitmap=[Windows.Media.Imaging.RenderTargetBitmap]::new(256,256,96,96,[Windows.Media.PixelFormats]::Pbgra32)
        $bitmap.Render($visual)
        $encoder=[Windows.Media.Imaging.PngBitmapEncoder]::new()
        $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
        $stream=[IO.File]::Create((Join-Path $dest "${kind}_$direction.png"))
        try{$encoder.Save($stream)}finally{$stream.Dispose()}
    }
}

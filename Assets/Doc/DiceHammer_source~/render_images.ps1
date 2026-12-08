# 사용법: .\render_images.ps1                    (4장 모두)
#         .\render_images.ps1 02_crossnet_hud    (일부만. 여러 장을 한 번에 찍으면 가끔 하나가 빠지므로 한 장씩 권장)
# img\*.html을 Edge headless로 2배 해상도 PNG로 찍어 ..\DiceHammer_images\에 저장한다.
# 이 폴더는 이름 끝의 ~ 때문에 Unity가 가져오지 않는다 (git만 추적).
param([string[]]$Names)
$docRoot = Split-Path $PSScriptRoot -Parent
$imgSource = Join-Path $PSScriptRoot "img"
$imgOutput = Join-Path $docRoot "DiceHammer_images"
$edge = "C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"

$windowSizes = [ordered]@{
    "01_core_loop"     = "1200,540"
    "02_crossnet_hud"  = "1200,720"
    "03_roll_sequence" = "1200,720"
    "04_boss_cycle"    = "1200,600"
}

if ($null -eq $Names -or $Names.Count -eq 0) { $Names = @($windowSizes.Keys) }

foreach ($name in $Names) {
    if ($windowSizes.Contains($name) -eq $false) { Write-Warning "알 수 없는 이미지: $name"; continue }
    $htmlPath = Join-Path $imgSource "$name.html"
    $pngPath = Join-Path $imgOutput "$name.png"
    $url = "file:///" + ($htmlPath -replace '\\','/')
    Start-Process -FilePath $edge -ArgumentList @(
        "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=2",
        "--virtual-time-budget=3000", "--window-size=$($windowSizes[$name])",
        "--screenshot=`"$pngPath`"", "`"$url`""
    ) -Wait -NoNewWindow
}
Get-ChildItem $imgOutput -Filter *.png | Select-Object Name, Length, LastWriteTime

param(
    [string]$Configuration = 'Release',
    [string]$Runtime = 'win-x64',
    [string]$Output = "dist\single"
)

$proj = 'PDF_Comments-Extractor_App.csproj'
Write-Host "Publishing project $proj (Configuration=$Configuration, Runtime=$Runtime) to $Output"

# create output folder
if (Test-Path $Output) { Remove-Item $Output -Recurse -Force }
New-Item -ItemType Directory -Path $Output | Out-Null

dotnet publish $proj -c $Configuration -r $Runtime --self-contained true /p:PublishSingleFile=true /p:PublishTrimmed=false -o $Output

if (Test-Path "spinner.gif") {
    Copy-Item "spinner.gif" $Output -Force
    Write-Host "Copied spinner.gif to $Output"
}

if (Test-Path "PDFCommentExtractor.exe") {
    Copy-Item "PDFCommentExtractor.exe" $Output -Force
    Write-Host "Copied PDFCommentExtractor.exe to $Output"
}

Write-Host "Publish complete. Output folder: $Output"

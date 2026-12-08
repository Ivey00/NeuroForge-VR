param([Parameter(Mandatory=$true)][string]$Destination)
$ErrorActionPreference='Stop'
$projectRoot=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$backupRoot=[IO.Path]::GetFullPath($Destination)
if($backupRoot.StartsWith($projectRoot,[StringComparison]::OrdinalIgnoreCase)){throw 'Backup must be outside the Unity project.'}
New-Item -ItemType Directory -Path $backupRoot -Force|Out-Null
$sourceFiles=@()
foreach($directory in @('Assets','Packages','ProjectSettings','Documentation','.vscode')){
    $directoryPath=Join-Path $projectRoot $directory
    if(Test-Path -LiteralPath $directoryPath){$sourceFiles+=Get-ChildItem -LiteralPath $directoryPath -Recurse -File}
}
foreach($name in @('AGENTS.md','.gitignore')){$sourceFiles+=Get-Item -LiteralPath (Join-Path $projectRoot $name)}
$entries=@()
foreach($file in $sourceFiles){
    $relative=$file.FullName.Substring($projectRoot.Length+1)
    $target=Join-Path $backupRoot $relative
    New-Item -ItemType Directory -Path ([IO.Path]::GetDirectoryName($target)) -Force|Out-Null
    Copy-Item -LiteralPath $file.FullName -Destination $target -Force
    $sourceHash=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    if((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $sourceHash){throw "Hash mismatch: $relative"}
    $entries+=[pscustomobject]@{path=$relative;sha256=$sourceHash;bytes=$file.Length}
}
$artifacts=@()
$apkRoot=Join-Path $backupRoot 'Artifacts/Android'
New-Item -ItemType Directory -Path $apkRoot -Force|Out-Null
foreach($apk in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Builds/Android') -Filter '*.apk' -File){
    $target=Join-Path $apkRoot $apk.Name
    Copy-Item -LiteralPath $apk.FullName -Destination $target -Force
    $hash=(Get-FileHash -LiteralPath $apk.FullName -Algorithm SHA256).Hash
    if((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $hash){throw "APK hash mismatch: $($apk.Name)"}
    $artifacts+=[pscustomobject]@{path=('Artifacts/Android/'+$apk.Name);sha256=$hash;bytes=$apk.Length}
}
Push-Location $projectRoot
try{
    $bundle=Join-Path $backupRoot 'Repository.bundle'
    & git bundle create $bundle --all
    if($LASTEXITCODE -ne 0){throw 'Git bundle creation failed'}
    # Windows PowerShell treats Git's successful stderr status as a NativeCommandError.
    # Inspect the native exit code; preserve the complete verification output.
    $previousPreference=$ErrorActionPreference
    $ErrorActionPreference='Continue'
    $verification=& git bundle verify $bundle 2>&1
    $verificationExit=$LASTEXITCODE
    $ErrorActionPreference=$previousPreference
    $verification|Out-String|Set-Content -LiteralPath (Join-Path $backupRoot 'Git-Bundle-Verification.txt')
    if($verificationExit -ne 0){throw 'Git bundle verification failed'}
    $commit=(& git rev-parse HEAD).Trim()
    $heads=& git bundle list-heads $bundle
    if(-not ($heads -match $commit)){throw 'Backup bundle does not contain current HEAD'}
}finally{Pop-Location}
$manifest=[pscustomobject]@{
    created=(Get-Date).ToString('o');verified=$true;gitBundleVerified=$true;commit=$commit
    fileCount=$entries.Count;originalModelFiles=@($entries|Where-Object {$_.path -like 'Assets\_NeuroForge\Models\*'}).Count
    apkCount=$artifacts.Count;bundleSha256=(Get-FileHash -LiteralPath $bundle -Algorithm SHA256).Hash
    files=$entries;artifacts=$artifacts
}
$manifest|ConvertTo-Json -Depth 6|Set-Content -LiteralPath (Join-Path $backupRoot 'Backup-Verification.json') -Encoding UTF8
[pscustomobject]@{destination=$backupRoot;verified=$true;commit=$commit;files=$entries.Count;originalModelFiles=$manifest.originalModelFiles;apks=$artifacts.Count}|ConvertTo-Json

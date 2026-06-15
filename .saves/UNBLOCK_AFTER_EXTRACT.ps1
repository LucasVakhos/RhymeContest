# Запустить из корня распакованного решения RhymeContest.
Get-ChildItem -Recurse | Unblock-File
Write-Host "Web-mark снят со всех файлов. Теперь можно делать dotnet clean/restore/build." -ForegroundColor Green

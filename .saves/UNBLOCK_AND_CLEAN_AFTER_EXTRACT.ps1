Get-ChildItem -Recurse | Unblock-File
Get-ChildItem -Recurse -Directory -Include bin,obj | Remove-Item -Recurse -Force
Write-Host "RhymeContest: files unblocked and bin/obj removed."

Add-Type -AssemblyName System.Reflection.Metadata
$runtimePaths = [AppDomain]::CurrentDomain.GetAssemblies() | ForEach-Object { $_.Location } | Where-Object { $_ -and (Test-Path $_) } | Sort-Object -Unique
$paths = [System.Collections.Generic.List[string]]::new($runtimePaths)
$paths.Add('C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0\DevExpress.ExpressApp.v25.2.dll')
$paths.Add('C:\Users\Admin\.nuget\packages\devexpress.expressapp.conditionalappearance\25.2.7\lib\net8.0\DevExpress.ExpressApp.ConditionalAppearance.v25.2.dll')
$resolver = New-Object System.Reflection.Metadata.PathAssemblyResolver($paths)
$mlc = New-Object System.Reflection.MetadataLoadContext($resolver)
$asm = $mlc.LoadFromAssemblyPath('C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0\DevExpress.ExpressApp.v25.2.dll')
$types = $asm.GetTypes() | Where-Object { $_.Name -like '*ModelClass*' -or $_.Name -like '*ModelMember*' -or $_.Name -like '*ViewItemVisibility*' }
foreach ($t in $types) {
  Write-Output "$($t.FullName)"
}

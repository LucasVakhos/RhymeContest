$folder = 'C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0'
$runtimePath = [System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory()
$paths = Get-ChildItem -Path $runtimePath -Filter *.dll | ForEach-Object { $_.FullName }
$paths += Join-Path $folder 'DevExpress.ExpressApp.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.ExpressApp.ConditionalAppearance.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.ExpressApp.Security.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.ExpressApp.EFCore.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.EntityFrameworkCore.Security.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.Persistent.Base.v25.2.dll'
$paths += Join-Path $folder 'DevExpress.Persistent.BaseImpl.EFCore.v25.2.dll'
$handler = {
    param($sender, $args)
    $name = New-Object Reflection.AssemblyName $args.Name
    $path = $paths | Where-Object { [System.IO.Path]::GetFileNameWithoutExtension($_) -ieq $name.Name }
    if ($path) { [Reflection.Assembly]::ReflectionOnlyLoadFrom($path[0]) } else { $null }
}
[AppDomain]::CurrentDomain.add_ReflectionOnlyAssemblyResolve($handler)
$asm = [Reflection.Assembly]::ReflectionOnlyLoadFrom((Join-Path $folder 'DevExpress.ExpressApp.v25.2.dll'))
$type = $asm.GetType('DevExpress.ExpressApp.Model.IModelMemberViewItem')
if ($type -eq $null) { Write-Output 'IModelMemberViewItem not found'; exit 1 }
$type.GetMembers() | ForEach-Object { Write-Output "$($_.MemberType) $($_.Name)" }

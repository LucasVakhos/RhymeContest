$folder = 'C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0'
$handler = { param($sender,$args) $name = New-Object Reflection.AssemblyName $args.Name; $path = Join-Path $folder ($name.Name + '.dll'); if (Test-Path $path) { [Reflection.Assembly]::ReflectionOnlyLoadFrom($path) } else { $null } }
[AppDomain]::CurrentDomain.add_ReflectionOnlyAssemblyResolve($handler)
$asm = [Reflection.Assembly]::ReflectionOnlyLoadFrom((Join-Path $folder 'DevExpress.ExpressApp.v25.2.dll'))
$type = $asm.GetType('DevExpress.ExpressApp.Model.IModelMemberViewItem')
if ($type -eq $null) { Write-Output 'IModelMemberViewItem not found'; exit 1 }
$type.GetMembers() | ForEach-Object { Write-Output "$($_.MemberType) $($_.Name)" }

Add-Type -Path 'C:\Users\Admin\.nuget\packages\devexpress.expressapp\25.2.7\lib\net8.0\DevExpress.ExpressApp.v25.2.dll'
Add-Type -Path 'C:\Users\Admin\.nuget\packages\devexpress.expressapp.conditionalappearance\25.2.7\lib\net8.0\DevExpress.ExpressApp.ConditionalAppearance.v25.2.dll'
$asms = [AppDomain]::CurrentDomain.GetAssemblies()
foreach ($asm in $asms) {
  foreach ($t in $asm.GetTypes()) {
    if ($t.Name -like '*ModelClass*' -or $t.Name -like '*ViewItemVisibility*' -or $t.Name -like '*ModelMember*') {
      Write-Output $t.FullName
    }
  }
}

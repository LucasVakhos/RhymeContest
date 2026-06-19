# RhymeContest 45 -> 46

## Fixes

1. `RhymeContest.Blazor.Server/App.razor`
   - changed XAF root component to fully-qualified markup:
     `<DevExpress.ExpressApp.Blazor.Components.XafApplication />`
   - this avoids Razor compile error: `Found markup element with unexpected name 'XafApplication'`.

2. `RhymeContest.Win/WinApplication.cs`
   - temporarily disabled custom `RCSplashScreen`.

3. `RhymeContest.Win/RhymeContest.Win.csproj`
   - excluded `RCSplashScreen.cs`, `RCSplashScreen.Designer.cs`, `RCSplashScreen.resx` from build.
   - this avoids MSBuild error for downloaded `.resx` files with Mark-of-the-Web.

## If Windows still complains about web marks

Run from solution folder:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

DevExpress license and NuGet source-mapping messages are warnings, not project-code errors.

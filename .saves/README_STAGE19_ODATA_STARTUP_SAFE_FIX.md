# Stage 19 OData Startup Safe Fix

Fixes runtime TargetInvocationException in Startup.cs during OData EDM model creation.

What it does:
- Backs up `RhymeContest.Blazor.Server\Startup.cs` to `.bak_odata_startup`.
- Replaces the XAF OData route component builder:
  `AddRouteComponents("api/odata", new EdmModelBuilder(...).GetEdmModel(), ...)`
  with a safe startup configuration:
  `AddOData(options => options.EnableQueryFeatures(100))`.
- Keeps MVC controllers and Blazor startup alive.
- Temporarily disables `/api/odata` route generation until the EDM model is reviewed.

Run from solution root:

```powershell
.\FIX_STAGE19_ODATA_STARTUP.ps1
dotnet restore --no-cache
dotnet build
dotnet run --project .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj
```

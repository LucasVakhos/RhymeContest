# Stage 19 Too Many Redirects Fix

Fixes ERR_TOO_MANY_REDIRECTS on `/contests`.

Cause: `_Host.cshtml` is used by Blazor fallback routing for `/contests`, but it contained `Response.Redirect("/contests")`, so `/contests` redirected to itself forever.

Run from solution root:

```powershell
.\FIX_STAGE19_TOO_MANY_REDIRECTS.ps1
dotnet build
```

Then restart the Blazor Server app.

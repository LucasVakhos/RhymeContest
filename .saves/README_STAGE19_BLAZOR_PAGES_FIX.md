# Stage 19 Blazor Pages Fix

Fixes the remaining Blazor Server compile errors:

- `Pages/Index.cshtml`: removed invalid Blazor component code from Razor Page.
- `Pages/Donations.razor`: renamed component member `Donations` to `DonationItems`.
- `Pages/LiveLeaderboard.razor`: removed direct `IHubContext<LiveContestHub>` dependency and switched to offline-safe leaderboard service view.

Run from solution root after extracting:

```powershell
.\FIX_STAGE19_BLAZOR_PAGES.ps1
dotnet restore --no-cache
dotnet build
```

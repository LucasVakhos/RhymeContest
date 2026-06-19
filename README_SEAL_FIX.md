# VoteSystem v3.5 Seal Fix

Fixes build error:

`VoteServiceV3_4_Xaf cannot derive from sealed type VoteServiceV3_5_Xaf`

Change:
- `public sealed class VoteServiceV3_5_Xaf`
- replaced with `public class VoteServiceV3_5_Xaf`

Copy file to:

`RhymeContest.Module\Services\Voting\VoteServiceV3_5_Xaf.cs`

Then run:

```powershell
dotnet clean
dotnet build
```

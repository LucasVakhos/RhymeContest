# Stage 19 — model compatibility fix

Исправляет ошибки после SCC Theatre + Submission:

- `Contest.Host`
- `Contest.SubmissionEndsAt`
- `Contest.LifecycleStatus`
- `ContestEntry.IsPreviouslyPublished`
- `ContestRating.IsCounted / IsPenalty / VoteFingerprint / VoterIpAddress / PenaltyReason / CreatedOn`
- `ApplicationUser.SiteRoles`
- `ContestMembership.IsActive`
- DTO `ID` переведены на `Guid`, потому что текущие `ContestEntry` и `ContestRating` наследуются от XAF `BaseObject`.

После распаковки:

```powershell
.\FIX_STAGE19_MODEL_COMPAT.ps1
dotnet restore --no-cache
dotnet build
```

Own Permissions pass
====================

Добавлено:
- Security/PermissionScope.cs
- ApplicationPermission.Scope
- IRhymeContestSecurityProvider.IsGranted(user, object, permission)
- проверка PermissionScope.Own для ContestEntry.Author, ContestRating.Voter, ContestMembership.User, ApplicationUser
- проверка PermissionScope.Contest для объектов конкурса через ContestMembership с ролями Judge/Organizer
- сидинг прав Poet -> ContestEntry Update Own, Reader -> ContestRating Update Own
- EF Core mapping для Scope и уникальных индексов правил/участников конкурса

Важно:
- DevExpress PermissionPolicyUser пока не удаляется. Это гибридный этап.
- dotnet build в этой среде не выполнен, потому что dotnet SDK здесь недоступен.

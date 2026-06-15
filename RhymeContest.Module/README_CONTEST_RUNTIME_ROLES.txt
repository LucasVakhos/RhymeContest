RhymeContest Security: Contest Runtime Roles
============================================

Добавлен слой локальных ролей конкурса поверх глобальных SiteRoles.

Что изменено:

1. BusinessObjects/Security/ContestMembership.cs
   - добавлены AssignedOn, AssignedBy, IsActive.
   - теперь назначение роли можно отключать без удаления истории.

2. BusinessObjects/ApplicationUser.cs
   - добавлены helper-методы:
     IsJudgeInContest(int contestId)
     IsOrganizerInContest(int contestId)
     HasContestRole(int contestId, ContestRole role)

3. BusinessObjects/Security/RhymeContestSecurityProvider.cs
   - добавлен overload:
     IsGranted(ApplicationUser? user, Contest contest, PermissionType permission)
   - добавлены проверки:
     IsContestJudge(...)
     IsContestOrganizer(...)
   - Organizer в конкретном конкурсе получает полный доступ к этому конкурсу.
   - Judge получает Read-доступ к своему конкурсу.
   - Contest-scoped права учитывают только активные ContestMembership.

4. BusinessObjects/RhymeContestDbContext.cs
   - ContestMembership.IsActive получает default true.
   - ContestMembership.AssignedOn получает default GETDATE().
   - AssignedBy настроен с DeleteBehavior.Restrict.

Пример использования:

    if (_security.IsGranted(user, contest, PermissionType.Update)) {
        // Organizer конкурса, Moderator или Administrator
    }

    if (_security.IsContestJudge(user, contest)) {
        // пользователь является судьёй именно этого конкурса
    }

Следующий логичный этап:
- запрет голосования за себя;
- голосование только судьями назначенного конкурса;
- одно голосование за одну работу;
- Organizer может назначать Judge/Participant внутри своего конкурса.

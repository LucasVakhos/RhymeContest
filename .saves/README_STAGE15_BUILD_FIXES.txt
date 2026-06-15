STAGE 15 BUILD FIXES

Исправлено под ошибки из списка:

1) Contest.Topics / Contest.TopicSuggestions
   - В Contest.cs добавлены коллекции Topics и TopicSuggestions.
   - В конструкторе Contest они инициализируются ObservableCollection.
   - Добавлен using RhymeContest.Module.BusinessObjects.Lifecycle.

2) ContestEntry.Topic
   - В ContestEntry.cs добавлено навигационное свойство Topic типа ContestTopic?.
   - Добавлен using RhymeContest.Module.BusinessObjects.Lifecycle.

3) NotMapped
   - В PdfExportRequest.cs и PoetPatronSubscription.cs добавлен using System.ComponentModel.DataAnnotations.Schema.

4) ContestRevealEntrySnapshot
   - Убран дубль класса ContestRevealEntrySnapshot из отдельного файла.
   - Оставлена версия, вложенная рядом с ContestRevealSnapshot, потому что на неё уже завязаны SnapshotId, Ratings и DbContext.

5) Updater
   - Убран дубль Updater.cs из папки DatabaseUpdate.
   - Оставлен более полный RhymeContest.Module/DatabaseUpdate.cs с ролями Guest/Reader/Poet/Moderator/Administrator.

6) Central Package Management
   - В RhymeContest.Blazor.Server.csproj убрана Version="8.0.0" у Microsoft.AspNetCore.SignalR.Client.

7) DevExpress.Win.Design
   - Из RhymeContest.Win.csproj удалён PackageReference DevExpress.Win.Design, потому что пакет отсутствует в источниках.
   - DevExpress.ExpressApp.Win.Design оставлен.

8) DbContext
   - Добавлены DbSet для ContestTopic, ContestTopicSuggestion, ContestTopicSelectionVote.
   - Добавлены связи Contest -> Topics, Contest -> TopicSuggestions, TopicSuggestion -> Votes, ContestEntry -> Topic.

Важно:
- bin/obj удалены, чтобы Visual Studio пересобрала проект с чистого листа.
- Если в родительской папке решения используется Directory.Packages.props, версия Microsoft.AspNetCore.SignalR.Client должна быть задана там через <PackageVersion Include="Microsoft.AspNetCore.SignalR.Client" Version="8.0.0" />.

# Stage 18 — деплойный фундамент

Добавлено:

- `Dockerfile` для production-образа Blazor Server.
- `docker-compose.yml` с SQL Server и приложением.
- `.dockerignore`.
- `deploy/iis/web.config` для IIS publish-папки.
- `deploy/linux/nginx-rhymecontest.conf` для reverse proxy и SignalR/WebSocket.
- `deploy/linux/rhymecontest.service` для systemd.
- `.github/workflows/build.yml` для CI: restore, build, publish.

Команды:

```powershell
docker compose up --build
```

```powershell
dotnet publish .\RhymeContest.Blazor.Server\RhymeContest.Blazor.Server.csproj -c Release -o .\publish
```

Для HTTPS на Linux обычно ставится nginx + certbot, а приложение слушает локальный `http://127.0.0.1:8080`.

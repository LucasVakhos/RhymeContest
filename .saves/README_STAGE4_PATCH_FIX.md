# Stage 4 patch fix

Исправлено:

1. `IntBaseObject` теперь корректно реализует `IObjectSpaceLink` для текущей версии XAF:
   - `ObjectSpace` имеет публичный `set`;
   - удалён ошибочный explicit-метод `IObjectSpaceLink.SetObjectSpace(...)`.

2. `ContestWorkflowController` больше не переопределяет несуществующий `OnCurrentObjectChanged()`:
   - подписка на `View.CurrentObjectChanged` добавлена в `OnActivated()`;
   - отписка добавлена в `OnDeactivated()`.

3. Добавлен `UNBLOCK_AFTER_ZIP_EXTRACT.ps1` для снятия Windows web-mark после распаковки архива.

После распаковки на Windows желательно выполнить:

```powershell
Get-ChildItem -Recurse | Unblock-File
```

Затем очистить `bin`/`obj` и пересобрать решение.

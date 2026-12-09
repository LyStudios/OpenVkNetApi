<div class="vk-card">

# wall.getArchiveYears

Возвращает список годов, за которые у пользователя или сообщества имеются архивированные посты.

# Вызов метода

```csharp
var years = await api.Wall.GetArchiveYearsAsync(
    ownerId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<int>` со списком годов, в которых присутствуют записи архива стены.

</div>

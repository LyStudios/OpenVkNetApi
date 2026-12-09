<div class="vk-card">

# calls.getHistory

Возвращает историю совершенных и принятых аудио/видео вызовов текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var history = await api.Calls.GetHistoryAsync(
    count: 20,
    startMessageId: 0
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `count` | `int` | `20` | — |
| `startMessageId` | `int` | `0` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `extended` | `bool` | `false` | — |
| `nextPagePaginationMarker` | `string` | `""` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [CallsHistory](/reference/models/calls/calls-history), содержащий общее количество звонков `Count` и список объектов звонков `Items`.

</div>

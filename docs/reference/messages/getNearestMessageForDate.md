<div class="vk-card">

# messages.getNearestMessageForDate

Возвращает идентификатор сообщения, ближайшего к указанной дате.

# Вызов метода

```csharp
var message = await api.Messages.GetNearestMessageForDateAsync(
    peerId: 2000000001,
    date: 1700000000
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога/беседы. |
| `date` | `long` | явное значение | Unix timestamp целевой даты. |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `userId` | `long?` | явное значение | — |
| `chatId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

При наличии сообщения клиент возвращает `Message` с идентификатором, ID диалога, датой и ID внутри беседы. Остальные поля полного сообщения сервер в этом вызове не возвращает. При явном JSON `null` метод возвращает `null`.

</div>

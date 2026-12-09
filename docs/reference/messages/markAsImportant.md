<div class="vk-card">

# messages.markAsImportant

Помечает или снимает отметку «важное» с сообщений.

# Вызов метода

```csharp
var processed = await api.Messages.MarkAsImportantAsync(
    messageIds: new long[] { 101, 102 },
    important: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `messageIds` | `IEnumerable<long>` | явное значение | — |
| `important` | `bool` | `true`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `cmids` | `string` | явное значение | — |
| `conversationMessageIds` | `string` | явное значение | — |
| `peerId` | `long?` | явное значение | — |
| `groupId` | `long?` | явное значение | — |
| `userId` | `long?` | явное значение | — |
| `chatId` | `long?` | явное значение | — |
| `domain` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `List<int>` — список идентификаторов успешно обработанных сообщений.

</div>

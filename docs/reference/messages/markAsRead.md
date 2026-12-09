<div class="vk-card">

# messages.markAsRead

Помечает сообщения как прочитанные.

# Вызов метода

```csharp
int result = await api.Messages.MarkAsReadAsync(
    peerId: 2000000001,
    startMessageId: 1234
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `messageIds` | `IEnumerable<long>` | `null`, явное значение | — |
| `peerId` | `long` | `0`, явное значение | — |
| `startMessageId` | `long` | `0`, явное значение | — |
| `markConversationAsRead` | `bool` | `false`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `userId` | `long?` | явное значение | — |
| `chatId` | `long?` | явное значение | — |
| `domain` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешной отметки о прочтении.

</div>

<div class="vk-card">

# messages.pin

Закрепляет сообщение в беседе или диалоге.

# Вызов метода

```csharp
var pinned = await api.Messages.PinAsync(
    peerId: 2000000001,
    messageId: 1234
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор назначения (диалога или чата). |
| `messageId` | `long` | `0`, явное значение | — |
| `conversationMessageId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `cmid` | `long?` | явное значение | Идентификатор сообщения в рамках беседы (`conversation_message_id`). |
| `domain` | `string` | явное значение | — |
| `userId` | `long?` | явное значение | — |
| `groupId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает объект закрепленного сообщения `Message`.

</div>

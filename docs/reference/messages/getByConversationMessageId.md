<div class="vk-card">

# messages.getByConversationMessageId

Возвращает сообщения по их идентификаторам внутри беседы (`conversation_message_id`).

# Вызов метода

```csharp
var messages = await api.Messages.GetByConversationMessageIdAsync(
    peerId: 2000000001,
    conversationMessageIds: new long[] { 1, 2, 3 }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога/беседы. |
| `conversationMessageIds` | `IEnumerable<long>` | явное значение | Список локальных идентификаторов сообщений в беседе. |
| `extended` | `bool` | `false` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `Collection<Message>`, содержащий количество найденных элементов и список сообщений.

</div>

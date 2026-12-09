<div class="vk-card">

# messages.getMessageViewers

Возвращает список пользователей, прочитавших конкретное сообщение в беседе.

# Вызов метода

```csharp
var viewers = await api.Messages.GetMessageViewersAsync(
    peerId: 2000000001,
    conversationMessageId: 15
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор беседы. |
| `conversationMessageId` | `long` | `0` | — |
| `messageId` | `long` | `0` | — |
| `extended` | `bool` | `false` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `Collection<MessageViewer>`, содержащий количество читателей и список `MessageViewer` с `UserId` и временем прочтения `ReadDate`.

</div>

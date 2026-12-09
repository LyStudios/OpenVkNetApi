<div class="vk-card">

# messages.getConversationMembers

Возвращает полный список участников беседы вместе с их ролями (владелец, администратор, модератор).

# Вызов метода

```csharp
var members = await api.Messages.GetConversationMembersAsync(
    peerId: 2000000001,
    extended: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор беседы (`2000000000 + chat_id`). |
| `extended` | `bool` | `false` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `ExtendedCollection<ConversationMember>`, содержащий список участников с их ролями `MemberId`, `IsAdmin`, `IsOwner`, `JoinDate`, а также коллекцию профилей `Profiles`.

</div>

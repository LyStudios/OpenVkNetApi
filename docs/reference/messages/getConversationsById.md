<div class="vk-card">

# messages.getConversationsById

Возвращает информацию о диалогах или беседах по их идентификаторам назначения (`peer_ids`).

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к сообщениям.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.Enums;

var conversations = await api.Messages.GetConversationsByIdAsync(peerIds: "1,2", extended: true, fields: UserFields.Sex);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerIds` | `string`, `IEnumerable<long>` | явное значение | Список идентификаторов диалогов, разделенных запятыми. |
| `extended` | `bool` | `false`, явное значение | Возвращать ли дополнительную информацию о собеседниках (в поле profiles/groups). |
| `fields` | `UserFields` | `UserFields.None`, явное значение | Список дополнительных полей профилей пользователей для расширенного ответа. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `groupId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `ExtendedCollection<Conversation>`, содержащую список объектов [Conversation](/reference/models/messages/conversation).

</div>

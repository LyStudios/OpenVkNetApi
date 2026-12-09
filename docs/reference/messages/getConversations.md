<div class="vk-card">

# messages.getConversations

Возвращает список диалогов и бесед (активных бесед) текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к сообщениям.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var parameters = new MessagesGetConversationsParams
{
    Count = 10,
    Offset = 0,
    Filter = "all"
};

var conversations = await api.Messages.GetConversationsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `MessagesGetConversationsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества бесед. |
| `Count` | `int` | `count` | `20` | Количество возвращаемых бесед/диалогов. |
| `Filter` | `string` | `filter` | `"all"` | Фильтр диалогов (например, `all` — все, `unread` — только непрочитанные, `important` — отмеченные важными). |
| `Extended` | `bool` | `extended` | `false` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `GroupId` | `long?` | `group_id` | `null` | — |

[Исходник `MessagesGetConversationsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Messages/MessagesGetConversationsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `ExtendedCollection<ConversationAndMessage>`, содержащую список объектов [ConversationAndMessage](/reference/models/messages/conversation-and-message).

</div>

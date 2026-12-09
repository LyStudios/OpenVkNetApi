<div class="vk-card">

# messages.getHistory

Возвращает историю сообщений для указанного диалога или беседы.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к сообщениям.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var parameters = new MessagesGetHistoryParams
{
    PeerId = 1,
    Count = 20,
    Offset = 0
};

var messagesHistory = await api.Messages.GetHistoryAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `MessagesGetHistoryParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества сообщений. |
| `Count` | `int` | `count` | `20` | Количество сообщений, которое необходимо получить. |
| `UserId` | `long?` | `user_id` | `null` | Идентификатор пользователя, историю переписки с которым нужно получить (рекомендуется использовать `PeerId`). |
| `PeerId` | `long?` | `peer_id` | `null` | — |
| `StartMessageId` | `long?` | `start_message_id` | `null` | — |
| `Rev` | `bool` | `rev` | `false` | — |
| `Extended` | `bool` | `extended` | `false` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `GroupId` | `long?` | `group_id` | `null` | — |
| `ChatId` | `long?` | `chat_id` | `null` | — |
| `PreviewLength` | `int?` | `preview_length` | `null` | — |

[Исходник `MessagesGetHistoryParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Messages/MessagesGetHistoryParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `ExtendedCollection<Message>`, содержащую список объектов [Message](/reference/models/messages/message).

</div>

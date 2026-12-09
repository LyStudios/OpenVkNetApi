<div class="vk-card">

# messages.edit

Редактирует текст или вложения отправленного сообщения.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Редактировать сообщения можно только в течение 24 часов с момента их отправки.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var parameters = new MessagesEditParams
{
    PeerId = 1,
    MessageId = 4567,
    Message = "Исправленный текст сообщения"
};

int result = await api.Messages.EditAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `MessagesEditParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `MessageId` | `long` | `message_id` | `0` | Идентификатор редактируемого сообщения. |
| `ConversationMessageId` | `long?` | `conversation_message_id` | `null` | — |
| `Message` | `string` | `message` | `""` | Новый текст сообщения. |
| `Attachment` | `string` | `attachment` | `""` | Новый список медиавложений, разделенных запятыми. |
| `PeerId` | `long` | `peer_id` | `0` | Идентификатор диалога/собеседника. |
| `KeepForwardMessages` | `bool?` | `keep_forward_messages` | `null` | — |
| `GroupId` | `long?` | `group_id` | `null` | — |
| `Domain` | `string` | `domain` | `null` | — |
| `UserId` | `long?` | `user_id` | `null` | — |

[Исходник `MessagesEditParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Messages/MessagesEditParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного редактирования.

</div>

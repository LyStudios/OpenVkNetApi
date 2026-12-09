<div class="vk-card">

# messages.send

Отправляет сообщение пользователю, сообществу или в беседу.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя или сообщества с правами на отправку сообщений.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var parameters = new MessagesSendParams
{
    PeerId = 1,
    Message = "Привет! Как дела?",
    RandomId = new Random().Next()
};

var sentIds = await api.Messages.SendAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `MessagesSendParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `long?` | `user_id` | `null` | Идентификатор пользователя, которому отправляется сообщение (устарело, рекомендуется использовать `PeerId`). |
| `PeerId` | `long?` | `peer_id` | `null` | — |
| `RandomId` | `long?` | `random_id` | `null` | Уникальный идентификатор, предназначенный для предотвращения повторной отправки одного и того же сообщения. |
| `Domain` | `string` | `domain` | `null` | — |
| `ChatId` | `long?` | `chat_id` | `null` | — |
| `UserIds` | `string` | `user_ids` | `null` | — |
| `Message` | `string` | `message` | `null` | Текст сообщения. |
| `StickerId` | `int?` | `sticker_id` | `null` | — |
| `ForGodSakePleaseDoNotReportAboutMyOnlineActivity` | `bool` | `forGodSakePleaseDoNotReportAboutMyOnlineActivity` | `false` | — |
| `Attachment` | `string` | `attachment` | `null` | Медиавложения к сообщению, перечисленные через запятую (например, `photo100_500,doc200_600`). |
| `GroupId` | `long?` | `group_id` | `null` | — |
| `Unnoticed` | `bool?` | `unnoticed` | `null` | — |
| `Guid` | `long?` | `guid` | `null` | — |
| `ReplyTo` | `long?` | `reply_to` | `null` | — |
| `ForwardMessages` | `string` | `forward_messages` | `null` | — |
| `Forward` | `string` | `forward` | `null` | — |
| `Latitude` | `double?` | `lat` | `null` | — |
| `Longitude` | `double?` | `long` | `null` | — |

[Исходник `MessagesSendParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Messages/MessagesSendParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает список `List<long>`, содержащий уникальные идентификаторы отправленных сообщений.

</div>

## Несколько адресатов

Для одного адресата используйте `SendAsync` с `PeerId`. Передайте `UserIds` для серверной формы `user_ids`, которая возвращает список числовых ID. Для формы `peer_ids` используйте `SendToPeersAsync`. Проверенная версия OpenVK принимает до 25 адресатов и может вернуть успех для одних и ошибку для других.

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var results = await api.Messages.SendToPeersAsync(new long[] { 1, 2 }, new MessagesSendParams
{
    Message = "Привет!"
});
foreach (var result in results)
    Console.WriteLine(result.Error?.Description ?? result.MessageId?.ToString());
```

`MessagesSendParams` также поддерживает `GroupId`, `ChatId`, `Domain`, `StickerId`, `ReplyTo`, `ForwardMessages`, JSON-описание `Forward`, `Guid`, `Unnoticed`, `Latitude` и `Longitude`. Для повторной отправки одиночного сообщения сохраняйте исходный `RandomId`. В пакетных ветках `user_ids` и `peer_ids` проверенный сервер сам создаёт случайные ID для отдельных отправок.

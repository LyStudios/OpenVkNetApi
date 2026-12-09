<div class="vk-card">

# messages.getLongPollHistory

Возвращает историю событий и обновлений в диалогах пользователя, пропущенных с момента последнего запроса к Long Poll.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Метод используется для возобновления работы клиента после сетевых сбоев.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var parameters = new MessagesGetLongPollHistoryParams
{
    Ts = 12345678,
    Pts = 4567
};

var updates = await api.Messages.GetLongPollHistoryAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `MessagesGetLongPollHistoryParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Ts` | `long` | `ts` | `-1` | Последнее известное значение таймштампа событий Long Poll. |
| `PreviewLength` | `int` | `preview_length` | `0` | — |
| `EventsLimit` | `int` | `events_limit` | `1000` | — |
| `MsgsLimit` | `int` | `msgs_limit` | `1000` | Максимальное количество сообщений, которое необходимо вернуть. |
| `GroupId` | `long?` | `group_id` | `null` | — |
| `Pts` | `long?` | `pts` | `null` | — |
| `LongPollVersion` | `int?` | `lp_version` | `null` | — |
| `UserFields` | `UserFields` | `fields` | `None` | Типизированные поля профиля. |
| `Fields` | `string` | `fields` | `null` | — |
| `Onlines` | `bool?` | `onlines` | `null` | — |

[Исходник `MessagesGetLongPollHistoryParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Messages/MessagesGetLongPollHistoryParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [LongPollHistory](/reference/models/messages/long-poll-history), содержащий списки новых сообщений, измененных статусов и профилей участников.

</div>

OpenVK-IM возвращает `new_pts` и `new_ts`. Для продолжения запроса используйте `PersistentCursor` и `NewTs`. Свойство `NewPts` сохранено как 32-битное представление и выбрасывает `OverflowException`, если курсор превышает его диапазон. Модель также принимает связанные профили сообществ в `Groups`.

Задавайте дополнительные поля через `MessagesGetLongPollHistoryParams.UserFields`. Если явно задано строковое свойство `Fields`, оно имеет приоритет.

<div class="vk-card">

# messages.getChatModerators

Возвращает список идентификаторов модераторов групповой беседы.

# Вызов метода

```csharp
var moderators = await api.Messages.GetChatModeratorsAsync(
    chatId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | `0` | — |
| `chatId` | `long` | `0` | Идентификатор беседы. |
| `extended` | `bool` | `false` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `ChatModerators`, содержащий идентификатор создателя `OwnerId` и список ID модераторов `Moderators`.

</div>

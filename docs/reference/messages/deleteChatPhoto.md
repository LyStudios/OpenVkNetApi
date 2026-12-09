<div class="vk-card">

# messages.deleteChatPhoto

Удаляет аватар (фотографию) групповой беседы.

# Вызов метода

```csharp
var result = await api.Messages.DeleteChatPhotoAsync(
    chatId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | Идентификатор беседы. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `ChatPhotoResult`, содержащий идентификатор служебного сообщения `MessageId` и объект беседы `Chat`.

</div>

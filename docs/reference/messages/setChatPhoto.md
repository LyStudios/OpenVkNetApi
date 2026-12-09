<div class="vk-card">

# messages.setChatPhoto

Устанавливает фотографию групповой беседы, предварительно загруженную через upload-сервер.

# Вызов метода

```csharp
var result = await api.Messages.SetChatPhotoAsync(
    chatId: 1,
    file: "uploaded_file",
    hash: "upload_hash"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | — |
| `file` | `string` | явное значение | Ответ сервера загрузки фотографий в формате JSON. |
| `hash` | `string` | явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `ChatPhotoResult`, содержащий идентификатор служебного сообщения `MessageId` и объект обновленного чата `Chat`.

</div>

<div class="vk-card">

# photos.getChatUploadServer

Возвращает адрес сервера для загрузки фотографии беседы.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var server = await api.Photos.GetChatUploadServerAsync(
    chatId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [PhotosUploadServer](/reference/models/photos/photos-upload-server) с адресом `UploadUrl`.

</div>

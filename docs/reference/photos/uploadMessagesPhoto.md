<div class="vk-card">

# photos.uploadMessagesPhoto

Высокоуровневый вспомогательный метод для загрузки фотографии в личные сообщения из потока данных (`Stream`).

<div class="vk-warning">
  <span>💡 Метод автоматически получает upload-сервер сообщений, отправляет multipart-запрос и вызывает `photos.saveMessagesPhoto`.</span>
</div>

# Вызов метода

```csharp
using (var stream = File.OpenRead("picture.jpg"))
{
    var photos = await api.Photos.UploadMessagesPhotoAsync(
        photoStream: stream,
        fileName: "picture.jpg"
    );
}
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `photoStream` | `Stream` | явное значение | Поток с бинарными данными фотографии. |
| `fileName` | `string` | явное значение | Имя файла фотографии. |
| `groupId` | `long` | `0` | — |
| `peerId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<Photo>` с сохраненным объектом фотографии, готовым к прикреплению в сообщение в формате `photo{owner_id}_{id}`.

</div>

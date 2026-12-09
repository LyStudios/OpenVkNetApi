<div class="vk-card">

# photos.getTags

Возвращает список отметок людей на фотографии.

# Вызов метода

```csharp
var tags = await api.Photos.GetTagsAsync(
    ownerId: 1,
    photoId: 10
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | `0` | Идентификатор владельца фотографии. |
| `photoId` | `int` | `0` | Идентификатор фотографии. |
| `pid` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<PhotoTag>` со списком объектов отметок [PhotoTag](/reference/models/photos/photo-tag).

</div>

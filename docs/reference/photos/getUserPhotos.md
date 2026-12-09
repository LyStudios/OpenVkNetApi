<div class="vk-card">

# photos.getUserPhotos

Возвращает список фотографий, на которых отмечен указанный пользователь.

# Вызов метода

```csharp
var photos = await api.Photos.GetUserPhotosAsync(
    userId: 1,
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | `0` | — |
| `userId` | `int` | `0` | Идентификатор пользователя. |
| `extended` | `bool` | `false` | Расширенная информация (лайки, комментарии). |
| `offset` | `int` | `0` | Смещение для пагинации. |
| `count` | `int` | `100` | Количество фотографий. |
| `photoSizes` | `bool` | `false` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExtendedCollection&lt;Photo&gt;](/reference/models/extended-collection) со списком фотографий с отметками пользователя.

</div>

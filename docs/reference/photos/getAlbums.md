<div class="vk-card">

# photos.getAlbums

Возвращает список фотоальбомов пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Photos;

var parameters = new PhotosGetAlbumsParams
{
    OwnerId = 1,
    Count = 5
};

var albumsCollection = await api.Photos.GetAlbumsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `PhotosGetAlbumsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int?` | `owner_id` | `null` | Идентификатор владельца альбомов. Для сообщества укажите отрицательное значение. |
| `AlbumIds` | `string` | `album_ids` | `""` | Идентификаторы конкретных альбомов через запятую. |
| `Offset` | `int` | `offset` | `0` | Смещение выборки. |
| `Count` | `int` | `count` | `100` | Максимальное количество альбомов. |
| `NeedSystem` | `bool` | `need_system` | `true` | — |
| `NeedCovers` | `bool` | `need_covers` | `true` | Возвращать ли обложки для альбомов. |
| `PhotoSizes` | `bool` | `photo_sizes` | `false` | Возвращать ли доступные размеры обложки. |

[Исходник `PhotosGetAlbumsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Photos/PhotosGetAlbumsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Album>`, содержащую список объектов альбомов [Album](/reference/models/photos/album).

</div>

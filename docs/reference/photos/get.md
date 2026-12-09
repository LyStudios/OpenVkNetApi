<div class="vk-card">

# photos.get

Возвращает список фотографий из указанного альбома.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Photos;

var parameters = new PhotosGetParams
{
    OwnerId = 1,
    AlbumId = "12",
    Count = 10
};

var photosCollection = await api.Photos.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `PhotosGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `AlbumId` | `string` | `album_id` | `null` | Идентификатор альбома. Принимает числовой ID или системные имена: `"profile"`, `"wall"`, `"saved"`. |
| `PhotoIds` | `string` | `photo_ids` | `""` | Список идентификаторов фотографий через запятую. |
| `Extended` | `bool` | `extended` | `false` | Возвращать ли дополнительную информацию (лайки, теги и др.). |
| `PhotoSizes` | `bool` | `photo_sizes` | `false` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества фотографий. |
| `Count` | `int` | `count` | `10` | Количество возвращаемых фотографий. |
| `Limit` | `int?` | `limit` | `null` | Лимит возвращаемых фотографий (альтернативное имя для Count в OpenVK). |
| `Rev` | `bool?` | `rev` | `null` | — |

[Исходник `PhotosGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Photos/PhotosGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Photo>` с объектами фотографий [Photo](/reference/models/photos/photo).

</div>

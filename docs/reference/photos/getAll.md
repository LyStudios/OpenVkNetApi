<div class="vk-card">

# photos.getAll

Возвращает все фотографии пользователя или сообщества в одном списке (включая системные альбомы).

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Photos;

var parameters = new PhotosGetAllParams
{
    OwnerId = 1,
    Count = 10
};

var allPhotos = await api.Photos.GetAllAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `PhotosGetAllParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `Extended` | `bool` | `extended` | `false` | Возвращать ли дополнительную информацию (лайки, комменты). |
| `Offset` | `int` | `offset` | `0` | Смещение выборки. |
| `Count` | `int` | `count` | `100` | Максимальное количество фотографий. |
| `PhotoSizes` | `bool` | `photo_sizes` | `false` | — |

[Исходник `PhotosGetAllParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Photos/PhotosGetAllParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Photo>` с объектами фотографий [Photo](/reference/models/photos/photo).

</div>

<div class="vk-card">

# photos.getComments

Возвращает список комментариев к указанной фотографии.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Photos;

var parameters = new PhotosGetCommentsParams
{
    OwnerId = 1,
    PhotoId = 123,
    Count = 10
};

var commentsCollection = await api.Photos.GetCommentsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `PhotosGetCommentsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `PhotoId` | `int` | `photo_id` | `0` | Идентификатор фотографии. |
| `NeedLikes` | `bool` | `need_likes` | `false` | Возвращать ли информацию об отметках "Мне нравится". |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки комментариев. |
| `Count` | `int` | `count` | `100` | Количество комментариев, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Sort` | `string` | `sort` | `null` | Сортировка комментариев (`asc` — по возрастанию даты, `desc` — по убыванию). |
| `Pid` | `long?` | `pid` | `null` | — |

[Исходник `PhotosGetCommentsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Photos/PhotosGetCommentsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает расширенную коллекцию `ExtendedCollection<PhotoComment>` с комментариями [PhotoComment](/reference/models/photos/photo-comments).

</div>

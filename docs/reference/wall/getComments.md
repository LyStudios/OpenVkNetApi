<div class="vk-card">

# wall.getComments

Возвращает список комментариев к записи на стене.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Wall;

var parameters = new WallGetCommentsParams
{
    OwnerId = 1,
    PostId = 123,
    Count = 10
};

var commentsData = await api.Wall.GetCommentsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `WallGetCommentsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `PostId` | `int` | `post_id` | `0` | Идентификатор записи на стене. |
| `NeedLikes` | `bool` | `need_likes` | `true` | Возвращать ли лайки к комментариям. |
| `Offset` | `int` | `offset` | `0` | Смещение относительно начала выборки комментариев. |
| `Count` | `int` | `count` | `10` | Количество комментариев, которое необходимо получить. |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Sort` | `string` | `sort` | `"asc"` | Порядок сортировки комментариев (`asc` — по возрастанию даты, `desc` — по убыванию). |
| `Extended` | `bool` | `extended` | `false` | Возвращать ли дополнительную информацию о профилях и сообществах авторов комментариев. |

[Исходник `WallGetCommentsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Wall/WallGetCommentsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallGetComments`, содержащий общее количество комментариев (`Count`) и список комментариев в поле `Items` (объекты `WallComment`).

</div>

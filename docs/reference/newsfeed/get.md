<div class="vk-card">

# newsfeed.get

Возвращает список записей (постов) из ленты новостей текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedGetParams
{
    Count = 10,
    Filters = "post"
};

var news = await api.Newsfeed.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NewsfeedGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `StartFrom` | `string` | `start_from` | `"0"` | Идентификатор, необходимый для получения следующей страницы результатов (пагинация нового стиля). |
| `StartTime` | `int` | `start_time` | `0` | — |
| `EndTime` | `int` | `end_time` | `0` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества записей. |
| `Count` | `int` | `count` | `30` | Количество записей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |
| `ForGodSakePleaseDoNotReportAboutMyOnlineActivity` | `bool` | `forGodSakePleaseDoNotReportAboutMyOnlineActivity` | `false` | — |
| `WithAlienWallPosts` | `bool` | `with_alien_wall_posts` | `false` | — |
| `Filters` | `string` | `filters` | `"post"` | — |
| `ListId` | `int?` | `list_id` | `null` | — |
| `ReturnBanned` | `bool?` | `return_banned` | `null` | — |
| `ReturnNsfw` | `bool?` | `return_nsfw` | `null` | — |

[Исходник `NewsfeedGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Newsfeed/NewsfeedGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [NewsfeedCollection](/reference/models/newsfeed/newsfeed-collection), содержащий список объектов [Post](/reference/models/wall/post).

</div>

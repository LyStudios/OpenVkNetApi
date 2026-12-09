<div class="vk-card">

# newsfeed.getGlobal

Возвращает глобальный (общий) список записей (постов) со всего сервера OpenVK.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedGetGlobalParams
{
    Count = 15
};

var globalNews = await api.Newsfeed.GetGlobalAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NewsfeedGetGlobalParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `StartFrom` | `string` | `start_from` | `"0"` | Идентификатор для получения следующей страницы результатов. |
| `StartTime` | `int` | `start_time` | `0` | — |
| `EndTime` | `int` | `end_time` | `0` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества записей. |
| `Count` | `int` | `count` | `30` | Количество записей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |
| `Rss` | `bool` | `rss` | `false` | — |
| `ReturnBanned` | `bool` | `return_banned` | `false` | — |
| `WithAlienWallPosts` | `bool` | `with_alien_wall_posts` | `false` | — |
| `ReturnNsfw` | `bool?` | `return_nsfw` | `null` | — |

[Исходник `NewsfeedGetGlobalParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Newsfeed/NewsfeedGetGlobalParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [NewsfeedCollection](/reference/models/newsfeed/newsfeed-collection), содержащий список объектов [Post](/reference/models/wall/post).

</div>

Для RSS используйте `Newsfeed.GetGlobalRssAsync`. Передавайте параметры запроса через `NewsfeedGetGlobalParams`.

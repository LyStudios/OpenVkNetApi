<div class="vk-card">

# newsfeed.getRecommended

Возвращает рекомендованные записи (посты) для текущего пользователя. Является псевдонимом (алиасом) метода `getGlobal`.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedGetGlobalParams
{
    Count = 10
};

var recommendedNews = await api.Newsfeed.GetRecommendedAsync(parameters);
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

Для RSS используйте `Newsfeed.GetRecommendedRssAsync`. Передавайте параметры запроса через `NewsfeedGetGlobalParams`.

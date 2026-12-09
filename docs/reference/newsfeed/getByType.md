<div class="vk-card">

# newsfeed.getByType

Возвращает список новостей, отфильтрованных по определенному типу.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedGetByTypeParams
{
    FeedType = "top",
    Count = 10
};

var photoNews = await api.Newsfeed.GetByTypeAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NewsfeedGetByTypeParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `FeedType` | `string` | `feed_type` | `"top"` | Тип возвращаемых новостей (например, `photo` — новости с фотографиями, `post` — посты на стене). |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `StartFrom` | `string` | `start_from` | `"0"` | Идентификатор для получения следующей страницы результатов. |
| `StartTime` | `int` | `start_time` | `0` | — |
| `EndTime` | `int` | `end_time` | `0` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества записей. |
| `Count` | `int` | `count` | `30` | Количество записей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |
| `ReturnBanned` | `bool` | `return_banned` | `false` | — |

[Исходник `NewsfeedGetByTypeParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Newsfeed/NewsfeedGetByTypeParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [NewsfeedCollection](/reference/models/newsfeed/newsfeed-collection), содержащий список объектов [Post](/reference/models/wall/post).

</div>

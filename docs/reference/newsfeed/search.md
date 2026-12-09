<div class="vk-card">

# newsfeed.search

Позволяет искать посты (записи на стенах) по ключевому слову или фразе по всему серверу OpenVK.

<div class="vk-warning">
  <span>💡 Этот метод является открытым и не требует авторизации пользователя.</span>
</div>


# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedSearchParams
{
    Query = "bocchi",
    Count = 10
};

var searchResults = await api.Newsfeed.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NewsfeedSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Query` | `string` | `q` | `""` | Поисковый запрос (ключевое слово или фраза). |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `StartFrom` | `string` | `start_from` | `"0"` | Идентификатор для получения следующей страницы результатов (возвращается в `NextFrom`). |
| `StartTime` | `int` | `start_time` | `0` | Начальный UNIX-таймштамп для фильтрации результатов. |
| `EndTime` | `int` | `end_time` | `0` | Конечный UNIX-таймштамп для фильтрации результатов. |
| `Count` | `int` | `count` | `30` | Количество записей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `true` | `true`, если необходимо получить расширенную информацию о пользователях и сообществах. |

[Исходник `NewsfeedSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Newsfeed/NewsfeedSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [NewsfeedCollection](/reference/models/newsfeed/newsfeed-collection), содержащий список объектов [Post](/reference/models/wall/post) и строку `NextFrom` для пагинации.

</div>

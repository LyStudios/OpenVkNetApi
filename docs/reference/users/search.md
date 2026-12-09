<div class="vk-card">

# users.search

Выполняет поиск пользователей по текстовому запросу и различным фильтрам.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Users;

var parameters = new UsersSearchParams
{
    Q = "Иван",
    Count = 10
};

var searchResult = await api.Users.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `UsersSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Q` | `string` | `q` | `null` | Поисковый запрос (имя, фамилия, никнейм). |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Offset` | `int` | `offset` | `0` | Смещение относительно начала выборки. |
| `Count` | `int` | `count` | `100` | Количество пользователей, которое необходимо получить. |
| `City` | `string` | `city` | `""` | — |
| `Hometown` | `string` | `hometown` | `""` | — |
| `Sex` | `int` | `sex` | `3` | — |
| `Status` | `int` | `status` | `0` | — |
| `Online` | `bool` | `online` | `false` | — |
| `Sort` | `int` | `sort` | `0` | — |
| `PolitViews` | `int` | `polit_views` | `0` | — |
| `FavMusic` | `string` | `fav_music` | `""` | — |
| `FavFilms` | `string` | `fav_films` | `""` | — |
| `FavShows` | `string` | `fav_shows` | `""` | — |
| `FavBooks` | `string` | `fav_books` | `""` | — |
| `Interests` | `string` | `interests` | `""` | — |

[Исходник `UsersSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Users/UsersSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список найденных объектов пользователей [User](/reference/models/users/user).

</div>

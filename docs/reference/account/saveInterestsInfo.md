<div class="vk-card">

# account.saveInterestsInfo

Редактирует информацию об интересах и увлечениях текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Account;

var parameters = new SaveInterestsInfoParams
{
    FavMusic = "Рок, Электроника",
    FavGames = "RPG, Стратегии",
    About = "Разработчик на C#"
};

var result = await api.Account.SaveInterestsInfoAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `SaveInterestsInfoParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Interests` | `string` | `interests` | `null` | Интересы пользователя. |
| `FavMusic` | `string` | `fav_music` | `null` | Любимая музыка. |
| `FavFilms` | `string` | `fav_films` | `null` | — |
| `FavShows` | `string` | `fav_shows` | `null` | — |
| `FavBooks` | `string` | `fav_books` | `null` | — |
| `FavQuote` | `string` | `fav_quote` | `null` | — |
| `FavGames` | `string` | `fav_games` | `null` | Любимые игры. |
| `About` | `string` | `about` | `null` | Информация «О себе». |

[Исходник `SaveInterestsInfoParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Account/SaveInterestsInfoParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [AccountSaveInterests](/reference/models/account/account-save-interests), содержащий статус сохранения изменений.

</div>

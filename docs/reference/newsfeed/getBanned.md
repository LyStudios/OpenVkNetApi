<div class="vk-card">

# newsfeed.getBanned

Возвращает список пользователей и сообществ, которые были скрыты (забанены) из ленты новостей текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Newsfeed;

var parameters = new NewsfeedGetBannedParams
{
    Fields = OpenVkNetApi.Models.Enums.UserFields.Online | OpenVkNetApi.Models.Enums.UserFields.Sex
};

var bannedList = await api.Newsfeed.GetBannedAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NewsfeedGetBannedParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Extended` | `bool` | `extended` | `false` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `NameCase` | `string` | `name_case` | `"nom"` | — |
| `Merge` | `bool` | `merge` | `false` | — |

[Исходник `NewsfeedGetBannedParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Newsfeed/NewsfeedGetBannedParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [NewsfeedGetBanned](/reference/models/newsfeed/newsfeed-get-banned), содержащий списки забаненных пользователей и сообществ.

</div>

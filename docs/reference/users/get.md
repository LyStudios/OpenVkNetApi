<div class="vk-card">

# users.get

Возвращает расширенную информацию об одном или нескольких пользователях по их идентификаторам.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Users;
using OpenVkNetApi.Models.Enums;

var parameters = new UsersGetParams
{
    UserIds = "1,2",
    Fields = UserFields.Sex | UserFields.Bdate | UserFields.Status
};

var usersList = await api.Users.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `UsersGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserIds` | `string` | `user_ids` | `"0"` | Идентификаторы пользователей, разделенные запятыми. |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | Битовые флаги запрашиваемых дополнительных полей профиля. |
| `Offset` | `int` | `offset` | `0` | — |
| `Count` | `int` | `count` | `100` | — |
| `AuthUser` | `string` | `authuser` | `null` | — |
| `NameCase` | `string` | `name_case` | `null` | Падеж для склонения имени и фамилии пользователя (например, `nom`, `gen`, `dat`). |

[Исходник `UsersGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Users/UsersGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает список `List<User>`, содержащий объекты профилей пользователей [User](/reference/models/users/user).

</div>

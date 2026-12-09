<div class="vk-card">

# users.getFollowers

Возвращает список подписчиков указанного пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Users;

var parameters = new UsersGetFollowersParams
{
    UserId = 12,
    Count = 10
};

var followers = await api.Users.GetFollowersAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `UsersGetFollowersParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `int` | `user_id` | `0` | Идентификатор пользователя, подписчиков которого нужно получить. |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Offset` | `int` | `offset` | `0` | Смещение относительно начала выборки. |
| `Count` | `int` | `count` | `100` | Количество подписчиков, которое необходимо получить. |

[Исходник `UsersGetFollowersParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Users/UsersGetFollowersParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список объектов пользователей [User](/reference/models/users/user).

</div>

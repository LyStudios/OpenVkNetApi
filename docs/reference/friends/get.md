<div class="vk-card">

# friends.get

Возвращает список друзей пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Friends;
using OpenVkNetApi.Models.Enums;

var parameters = new FriendsGetParams
{
    UserId = 1,
    Count = 10,
    Offset = 0,
    Fields = UserFields.Sex | UserFields.Online
};

var friendsCollection = await api.Friends.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `FriendsGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `int` | `user_id` | `0` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | Список дополнительных полей профилей пользователей, которые необходимо вернуть. |
| `Offset` | `int` | `offset` | `0` | Смещение, необходимое для выборки определенного подмножества друзей. |
| `Count` | `int` | `count` | `100` | Количество возвращаемых друзей. |

[Исходник `FriendsGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Friends/FriendsGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список объектов [User](/reference/models/users/user).

</div>

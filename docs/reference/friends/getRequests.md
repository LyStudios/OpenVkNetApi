<div class="vk-card">

# friends.getRequests

Возвращает список полученных (входящих) или отправленных (исходящих) заявок на добавление в друзья.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Friends;

var parameters = new FriendsGetRequestsParams
{
    Out = false, // Получить входящие заявки
    Count = 20,
    Offset = 0
};

var requests = await api.Friends.GetRequestsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `FriendsGetRequestsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Out` | `bool` | `out` | `false` | Направление заявок: `false` — входящие заявки, `true` — исходящие заявки. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества заявок. |
| `Count` | `int` | `count` | `100` | Количество возвращаемых заявок. |
| `Extended` | `bool` | `extended` | `false` | — |
| `Suggested` | `bool` | `suggested` | `false` | — |
| `NeedMessages` | `bool?` | `need_messages` | `null` | — |
| `NeedMutual` | `bool?` | `need_mutual` | `null` | — |

[Исходник `FriendsGetRequestsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Friends/FriendsGetRequestsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список объектов пользователей [User](/reference/models/users/user), которые отправили или получили заявку.

</div>

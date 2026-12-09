<div class="vk-card">

# groups.getMembers

Возвращает список участников указанного сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Для закрытых сообществ пользователь должен быть их участником или администратором.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Groups;
using OpenVkNetApi.Models.Enums;

var parameters = new GroupsGetMembersParams
{
    GroupId = 12,
    Count = 20,
    Offset = 0,
    Fields = UserFields.Online
};

var membersCollection = await api.Groups.GetMembersAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GroupsGetMembersParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества участников. |
| `Count` | `int` | `count` | `10` | Количество участников, которое необходимо получить. |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | Список дополнительных полей профилей пользователей, которые необходимо вернуть. |
| `Filter` | `string` | `filter` | `null` | — |

[Исходник `GroupsGetMembersParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Groups/GroupsGetMembersParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список объектов пользователей [User](/reference/models/users/user).

</div>

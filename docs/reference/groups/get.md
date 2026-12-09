<div class="vk-card">

# groups.get

Возвращает список сообществ (групп, публичных страниц, мероприятий) указанного пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Groups;

var parameters = new GroupsGetParams
{
    UserId = 1,
    Count = 10,
    Offset = 0
};

var groupsCollection = await api.Groups.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GroupsGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `int` | `user_id` | `0` | — |
| `Fields` | `GroupFields` | `fields` | `GroupFields.None` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества сообществ. |
| `Count` | `int` | `count` | `6` | Количество сообществ, которое необходимо получить. |
| `Online` | `bool` | `online` | `false` | — |
| `Filter` | `string` | `filter` | `"groups"` | Список типов сообществ, которые необходимо вернуть, разделенных запятыми (например, `admin,editor,moder,groups,publics,events`). |
| `Extended` | `bool` | `extended` | `false` | — |
| `MessagesEnabled` | `bool?` | `messages_enabled` | `null` | — |

[Исходник `GroupsGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Groups/GroupsGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Group>`, содержащую список объектов [Group](/reference/models/groups/group).

</div>

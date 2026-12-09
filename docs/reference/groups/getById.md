<div class="vk-card">

# groups.getById

Возвращает детальную информацию об одном или нескольких сообществах по их идентификаторам.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Groups;
using OpenVkNetApi.Models.Enums;

var parameters = new GroupsGetByIdParams
{
    GroupIds = "1,2",
    Fields = GroupFields.Description | GroupFields.MembersCount
};

var groupsList = await api.Groups.GetByIdAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GroupsGetByIdParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupIds` | `string` | `group_ids` | `""` | Список идентификаторов сообществ, разделенных запятыми. |
| `GroupId` | `string` | `group_id` | `""` | Идентификатор одного сообщества (альтернатива списку `GroupIds`). |
| `Fields` | `GroupFields` | `fields` | `GroupFields.None` | — |
| `Offset` | `int` | `offset` | `0` | — |
| `Count` | `int` | `count` | `500` | — |

[Исходник `GroupsGetByIdParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Groups/GroupsGetByIdParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает список `List<Group>`, содержащий объекты сообществ [Group](/reference/models/groups/group).

</div>

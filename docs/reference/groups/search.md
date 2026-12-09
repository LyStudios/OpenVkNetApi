<div class="vk-card">

# groups.search

Выполняет поиск сообществ по текстовому запросу.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Groups;

var parameters = new GroupsSearchParams
{
    Q = "новости",
    Count = 10,
    Offset = 0
};

var groupsCollection = await api.Groups.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GroupsSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Q` | `string` | `q` | `null` | Текст поискового запроса. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества сообществ. |
| `Count` | `int` | `count` | `100` | Количество сообществ, которое необходимо получить. |
| `Fields` | `GroupFields` | `fields` | `GroupFields.None` | — |

[Исходник `GroupsSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Groups/GroupsSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Group>`, содержащую список найденных объектов сообществ [Group](/reference/models/groups/group).

</div>

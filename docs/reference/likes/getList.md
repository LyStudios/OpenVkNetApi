<div class="vk-card">

# likes.getList

Возвращает список пользователей, оценивших указанный объект отметкой «Мне нравится».

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Likes;

var parameters = new LikesGetListParams
{
    Type = "post",
    OwnerId = 1,
    ItemId = 12,
    Count = 50
};

// 1. Получить только список ID пользователей (Collection<int>)
var userIds = await api.Likes.GetListAsync(parameters);

// 2. Получить список полных объектов пользователей (Collection<User>)
var users = await api.Likes.GetListExtendedAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `LikesGetListParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Type` | `string` | `type` | `null` | Тип объекта (например, `post`, `comment`, `photo`). |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца объекта. |
| `ItemId` | `int` | `item_id` | `0` | Уникальный идентификатор объекта. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества пользователей. |
| `Count` | `int` | `count` | `10` | Количество пользователей, которое необходимо вернуть. |
| `SkipOwn` | `bool` | `skip_own` | `false` | — |

[Исходник `LikesGetListParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Likes/LikesGetListParams.cs)

</div>

<div class="vk-card">

# Результат

В зависимости от вызываемого метода:
* При обычном вызове (`GetListAsync`) возвращает коллекцию `Collection<int>`, содержащую числовые идентификаторы пользователей.
* При расширенном вызове (`GetListExtendedAsync`) возвращает коллекцию `Collection<User>`, содержащую список объектов пользователей [User](/reference/models/users/user).

</div>

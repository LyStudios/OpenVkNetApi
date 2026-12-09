<div class="vk-card">

# wall.get

Возвращает список записей со стены пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Wall;

var parameters = new WallGetParams
{
    OwnerId = 1,
    Count = 10,
    Filter = "owner"
};

var wallData = await api.Wall.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `WallGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `Domain` | `string` | `domain` | `""` | Короткий адрес пользователя или сообщества (например, `durov`). |
| `Offset` | `int` | `offset` | `0` | Смещение, необходимое для выборки определенного подмножества записей. |
| `Count` | `int` | `count` | `30` | Количество записей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | Возвращать ли дополнительную информацию о профилях и сообществах. |
| `Filter` | `string` | `filter` | `"all"` | Определяет типы возвращаемых записей (`all`, `owner`, `others`). |
| `Rss` | `bool` | `rss` | `false` | — |
| `ArchiveYear` | `int?` | `archive_year` | `null` | — |

[Исходник `WallGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Wall/WallGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallGet`, содержащий общее количество записей (`Count`) и список объектов [Post](/reference/models/wall/post) в поле `Items`.

</div>

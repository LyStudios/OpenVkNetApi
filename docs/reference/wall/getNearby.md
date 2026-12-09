<div class="vk-card">

# wall.getNearby

Возвращает список постов с ближайшими гео-метками относительно выбранного поста.

## Вызов метода

```csharp
var nearbyPosts = await api.Wall.GetNearbyPostsAsync(ownerId: 10, postId: 42);
// Совместимый вариант, возвращающий WallGet с заполненным полем NearbyPosts:
var wallGet = await api.Wall.GetNearbyAsync(ownerId: 10, postId: 42);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | — |
| `postId` | `int` | явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

`GetNearbyPostsAsync` возвращает `List<WallNearbyPost>` (массив объектов [WallNearbyPost](/reference/models/wall/wall-nearby-post), соответствующий формату ответа OpenVK). `GetNearbyAsync` сохранён для обратной совместимости: он возвращает объект [WallGet](/reference/models/wall/wall-get) с заполненным свойством `NearbyPosts` и полем `Count`.

</div>

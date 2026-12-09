<div class="vk-card">

# video.getComments

Возвращает список комментариев к видеозаписи.

# Вызов метода

```csharp
var comments = await api.Video.GetCommentsAsync(
    videoId: 10,
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `videoId` | `int` | явное значение | Идентификатор видеозаписи. |
| `ownerId` | `int` | `0` | Идентификатор владельца видеозаписи. |
| `needLikes` | `bool` | `false` | Возвращать ли информацию о лайках к комментариям. |
| `offset` | `int` | `0` | Смещение. |
| `count` | `int` | `20` | — |
| `sort` | `string` | `"asc"` | Порядок сортировки (`"asc"` или `"desc"`). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExtendedCollection&lt;VideoComment&gt;](/reference/models/comments/video-comment) со списком комментариев.

</div>

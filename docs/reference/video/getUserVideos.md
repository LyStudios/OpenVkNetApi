<div class="vk-card">

# video.getUserVideos

Возвращает список видеозаписей указанного пользователя или сообщества.

# Вызов метода

```csharp
var videos = await api.Video.GetUserVideosAsync(
    userId: 1,
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `int` | `0` | Идентификатор владельца видеозаписей (пользователя или группы с минусом). |
| `offset` | `int` | `0` | Смещение для выборки. |
| `count` | `int` | `30` | — |
| `extended` | `bool` | `false` | Расширенная информация о видео. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [Collection&lt;Video&gt;](/reference/models/video/video) со списком видеозаписей.

</div>

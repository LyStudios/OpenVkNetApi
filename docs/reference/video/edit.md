<div class="vk-card">

# video.edit

Редактирует данные видеозаписи (название, описание).

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var result = await api.Video.EditAsync(
    ownerId: 1,
    videoId: 10,
    name: "Новое название видео",
    desc: "Обновленное описание"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | — |
| `videoId` | `int` | явное значение | Идентификатор видеозаписи. |
| `name` | `string` | `null` | Новое название видеозаписи. |
| `desc` | `string` | `null` | Новое описание видеозаписи. |
| `noComments` | `bool` | `false` | — |
| `repeat` | `bool` | `false` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [VideoEditResult](/reference/models/video/video-edit-result) с результатом редактирования.

</div>

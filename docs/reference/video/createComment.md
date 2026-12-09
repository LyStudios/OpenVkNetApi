<div class="vk-card">

# video.createComment

Создает новый комментарий к видеозаписи.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var result = await api.Video.CreateCommentAsync(
    videoId: 10,
    message: "Отличное видео!"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `videoId` | `int` | явное значение | Идентификатор видеозаписи. |
| `ownerId` | `int` | `0` | Идентификатор владельца видеозаписи. |
| `message` | `string` | `""` | Текст комментария. |
| `text` | `string` | `""` | — |
| `replyToCid` | `int` | `0` | — |
| `replyToComment` | `int` | `0` | ID комментария, на который пишется ответ. |
| `stickerId` | `int` | `0` | ID прикрепляемого стикера. |
| `attachments` | `string` | `""` | Прикрепляемые медиавложения через запятую. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [VideoCreateCommentResult](/reference/models/video/video-create-comment-result) с идентификатором созданного комментария `CommentId`.

</div>

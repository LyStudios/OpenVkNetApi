<div class="vk-card">

# video.deleteComment

Удаляет комментарий к видеозаписи.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
bool ok = await api.Video.DeleteCommentAsync(
    commentId: 100
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `commentId` | `int` | `0` | Идентификатор удаляемого комментария. |
| `videoId` | `int` | `0` | — |
| `cid` | `int` | `0` | — |
| `ownerId` | `int` | `0` | Идентификатор владельца видеозаписи. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `bool` (`true` при успешном удалении).

</div>

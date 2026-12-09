<div class="vk-card">

# photos.deleteComment

Удаляет комментарий под фотографией. В OpenVK обработчик `photos.deleteComment` закомментирован, а удаление любых комментариев выполняется через `wall.deleteComment` — метод `Photos.DeleteCommentAsync` автоматически перенаправляет вызов на `wall.deleteComment`.

## Вызов метода

```csharp
int result = await api.Photos.DeleteCommentAsync(commentId: 456, ownerId: 123);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `commentId` | `int` | явное значение | — |
| `ownerId` | `int` | `0` | Идентификатор владельца фотографии. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного удаления.

</div>

<div class="vk-card">

# likes.delete

Удаляет отметку «Мне нравится» с указанного объекта (поста, комментария, фотографии и т.д.).

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var result = await api.Likes.DeleteAsync(type: "post", ownerId: 1, itemId: 12);
Console.WriteLine($"Всего лайков: {result.Likes}");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `type` | `string` | явное значение | Тип объекта (например, `post` — запись на стене, `comment` — комментарий, `photo` — фотография, `video` — видеозапись). |
| `ownerId` | `int` | явное значение | Идентификатор владельца объекта. |
| `itemId` | `int` | явное значение | Уникальный идентификатор объекта. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [LikesAdd](/reference/models/likes/likes-add), содержащий обновленное количество отметок «Мне нравится» у объекта.

</div>

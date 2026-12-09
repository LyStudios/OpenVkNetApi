<div class="vk-card">

# photos.deleteTag

Удаляет отметку с фотографии.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
int result = await api.Photos.DeleteTagAsync(
    ownerId: 1,
    photoId: 10,
    tagId: 5
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | ID владельца фотографии. |
| `tagId` | `int` | явное значение | ID удаляемой отметки. |
| `photoId` | `int` | `0` | ID фотографии. |
| `pid` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `int` (`true` при успешном удалении).

</div>

<div class="vk-card">

# photos.putTag

Добавляет отметку человека на фотографию.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
int tagId = await api.Photos.PutTagAsync(
    ownerId: 1,
    photoId: 10,
    uid: 2,
    x: 25.5f,
    y: 30.0f,
    x2: 45.0f,
    y2: 50.0f
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | ID владельца фотографии. |
| `photoId` | `int` | `0` | ID фотографии. |
| `uid` | `int` | `0` | — |
| `x` | `float` | `0.0f` | — |
| `y` | `float` | `0.0f` | — |
| `x2` | `float` | `100.0f` | — |
| `y2` | `float` | `100.0f` | — |
| `pid` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `int` — идентификатор созданной отметки.

</div>

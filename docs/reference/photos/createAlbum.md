<div class="vk-card">

# photos.createAlbum

Создает новый пустой фотоальбом.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
var newAlbum = await api.Photos.CreateAlbumAsync(
    title: "Мой новый альбом",
    groupId: 0,
    description: "Описание альбома"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `title` | `string` | явное значение | Название фотоальбома. |
| `groupId` | `int` | `0` | Идентификатор сообщества, если альбом создается в сообществе. |
| `description` | `string` | `""` | Текстовое описание альбома. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект созданного альбома [Album](/reference/models/photos/album).

</div>

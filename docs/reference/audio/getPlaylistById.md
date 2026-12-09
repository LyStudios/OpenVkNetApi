<div class="vk-card">

# audio.getPlaylistById

Возвращает информацию о плейлисте (альбоме) по его идентификатору.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

## Вызов метода

```csharp
var playlist = await api.Audio.GetPlaylistByIdAsync(
    ownerId: 1,
    playlistId: 12
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | `0` | Идентификатор владельца плейлиста. Для сообщества используйте отрицательное значение. |
| `playlistId` | `int` | `0` | Уникальный числовой идентификатор плейлиста. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект плейлиста [Album](/reference/models/audio/album).

</div>

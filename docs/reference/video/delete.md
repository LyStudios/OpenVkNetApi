<div class="vk-card">

# video.delete

Удаляет видеозапись.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
bool ok = await api.Video.DeleteAsync(
    ownerId: 1,
    videoId: 10
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int` | явное значение | Идентификатор владельца видеозаписи. |
| `videoId` | `int` | явное значение | Идентификатор видеозаписи. |
| `targetId` | `int?` | `null` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `bool` (`true` при успешном удалении).

</div>

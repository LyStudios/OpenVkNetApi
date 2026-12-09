<div class="vk-card">

# audio.getById

Возвращает информацию об аудиозаписях по их идентификаторам.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
var audios = await api.Audio.GetByIdAsync(
    audios: "1_456,1_789",
    needUser: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `audios` | `string` | явное значение | Идентификаторы аудиозаписей, разделенные запятыми, в формате `owner_id_audio_id`. |
| `hash` | `string` | `null` | Специфический хеш безопасности для доступа. |
| `needUser` | `bool` | `false` | Возвращать ли профили пользователей, загрузивших эти аудиозаписи. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Audio>` с объектами аудиозаписей [Audio](/reference/models/audio/audio).

</div>

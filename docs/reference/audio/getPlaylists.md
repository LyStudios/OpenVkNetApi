<div class="vk-card">

# audio.getPlaylists

Возвращает список плейлистов (альбомов) пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Audio;

var parameters = new AudioGetAlbumsParams
{
    OwnerId = 1,
    Count = 10
};

var playlists = await api.Audio.GetPlaylistsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `AudioGetAlbumsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца плейлистов. Для сообщества укажите отрицательное значение. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки. |
| `Count` | `int` | `count` | `50` | Количество плейлистов, которое необходимо получить. |
| `DropPrivate` | `bool` | `drop_private` | `true` | — |

[Исходник `AudioGetAlbumsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Audio/AudioGetAlbumsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Album>` с объектами плейлистов [Album](/reference/models/audio/album).

</div>

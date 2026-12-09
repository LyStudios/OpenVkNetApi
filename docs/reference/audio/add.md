<div class="vk-card">

# audio.add

Добавляет аудиозапись в коллекцию пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Audio;

var parameters = new AudioAddParams
{
    AudioId = 456,
    OwnerId = 1
};

string newAudioId = await api.Audio.AddAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `AudioAddParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `AudioId` | `int` | `audio_id` | `0` | Идентификатор добавляемой аудиозаписи. |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца аудиозаписи. |
| `GroupId` | `int?` | `group_id` | `null` | Идентификатор сообщества, если аудиозапись добавляется в сообщество. |
| `AlbumId` | `int?` | `album_id` | `null` | — |

[Исходник `AudioAddParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Audio/AudioAddParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает строку (`string`) — идентификатор добавленной аудиозаписи.

</div>

<div class="vk-card">

# audio.get

Возвращает список аудиозаписей пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Audio;

var parameters = new AudioGetParams
{
    OwnerId = 1,
    Count = 10
};

var audioList = await api.Audio.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `AudioGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца аудиозаписей. Для сообщества укажите отрицательное значение. |
| `AlbumId` | `int` | `album_id` | `0` | — |
| `AudioIds` | `string` | `audio_ids` | `""` | Идентификаторы конкретных аудиозаписей через запятую. |
| `NeedUser` | `bool` | `need_user` | `true` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки подмножества аудиозаписей. |
| `Count` | `int` | `count` | `100` | Количество возвращаемых аудиозаписей. |
| `UploadedOnly` | `bool` | `uploaded_only` | `false` | — |
| `NeedSeed` | `bool` | `need_seed` | `false` | — |
| `ShuffleSeed` | `string` | `shuffle_seed` | `null` | — |
| `Shuffle` | `bool` | `shuffle` | `false` | — |
| `Hash` | `string` | `hash` | `null` | — |

[Исходник `AudioGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Audio/AudioGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [AudioCollectionWithShuffle](/reference/models/audio/audio-collection-with-shuffle), содержащий список аудиозаписей [Audio](/reference/models/audio/audio).

</div>

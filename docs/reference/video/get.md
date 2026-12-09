<div class="vk-card">

# video.get

Возвращает список видеозаписей по заданным фильтрам.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Video;

var parameters = new VideoGetParams
{
    OwnerId = 1,
    Count = 10
};

var videoCollection = await api.Video.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `VideoGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `Videos` | `string` | `videos` | `""` | Список видеозаписей через запятую в формате `owner_id_video_id`. |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |
| `Offset` | `int` | `offset` | `0` | Смещение выборки. |
| `Count` | `int` | `count` | `30` | Количество видеозаписей, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | Возвращать ли дополнительную информацию (лайки, возможность комментировать). |
| `VideoId` | `long?` | `video_id` | `null` | — |
| `Gid` | `long?` | `gid` | `null` | — |

[Исходник `VideoGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Video/VideoGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает расширенную коллекцию `ExtendedCollection<Video>` с объектами видеозаписей [Video](/reference/models/video/video).

</div>

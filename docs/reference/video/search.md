<div class="vk-card">

# video.search

Выполняет поиск видеозаписей по текстовому запросу.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Video;

var parameters = new VideoSearchParams
{
    Q = "клип",
    Count = 10
};

var videoCollection = await api.Video.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `VideoSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Q` | `string` | `q` | `""` | Поисковый запрос. |
| `Sort` | `int` | `sort` | `0` | Сортировка (например, 2 — по дате добавления). |
| `Offset` | `int` | `offset` | `0` | Смещение относительно начала выборки. |
| `Count` | `int` | `count` | `10` | Количество видеозаписей. |
| `Extended` | `bool` | `extended` | `false` | — |
| `Fields` | `UserFields` | `fields` | `UserFields.None` | — |

[Исходник `VideoSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Video/VideoSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает расширенную коллекцию `ExtendedCollection<Video>` с найденными объектами видеозаписей [Video](/reference/models/video/video).

</div>

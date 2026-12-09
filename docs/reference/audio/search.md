<div class="vk-card">

# audio.search

Выполняет поиск аудиозаписей по текстовому запросу.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Audio;

var parameters = new AudioSearchParams
{
    Query = "Miku",
    Count = 10
};

var searchResult = await api.Audio.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `AudioSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Query` | `string` | `q` | `null` | Текст поискового запроса. |
| `AutoComplete` | `bool` | `auto_complete` | `false` | — |
| `Lyrics` | `bool` | `lyrics` | `false` | — |
| `PerformerOnly` | `bool` | `performer_only` | `false` | — |
| `Sort` | `int` | `sort` | `2` | — |
| `SearchOwn` | `bool` | `search_own` | `false` | — |
| `Offset` | `int` | `offset` | `0` | Смещение выборки. |
| `Count` | `int` | `count` | `30` | Количество возвращаемых треков. |
| `Hash` | `string` | `hash` | `null` | — |

[Исходник `AudioSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Audio/AudioSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Audio>` с найденными объектами аудиозаписей [Audio](/reference/models/audio/audio).

</div>

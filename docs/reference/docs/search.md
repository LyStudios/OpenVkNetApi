<div class="vk-card">

# docs.search

Выполняет глобальный поиск по публичным документам системы OpenVK.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Docs;

var parameters = new DocsSearchParams
{
    Q = "дипломная работа",
    Count = 10,
    Offset = 0
};

var docsCollection = await api.Docs.SearchAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `DocsSearchParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Q` | `string` | `q` | `""` | Поисковый запрос (ключевые слова для поиска). |
| `SearchOwn` | `bool` | `search_own` | `false` | — |
| `Order` | `int` | `order` | `-1` | — |
| `Count` | `int` | `count` | `30` | Количество документов, которое необходимо вернуть. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества документов. |
| `ReturnTags` | `bool` | `return_tags` | `false` | — |
| `Type` | `int` | `type` | `0` | — |
| `Tags` | `string` | `tags` | `null` | — |

[Исходник `DocsSearchParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Docs/DocsSearchParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Doc>`, содержащую список найденных объектов [Doc](/reference/models/docs/doc).

</div>

<div class="vk-card">

# docs.get

Возвращает список документов пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Docs;

var parameters = new DocsGetParams
{
    Count = 10,
    Offset = 0,
    Type = 1 // Текстовые документы
};

var docsCollection = await api.Docs.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `DocsGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Count` | `int` | `count` | `30` | Количество документов, которое необходимо вернуть. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества документов. |
| `Type` | `int` | `type` | `-1` | — |
| `OwnerId` | `int?` | `owner_id` | `null` | Идентификатор владельца документов (если не передан, возвращаются документы текущего пользователя). |
| `ReturnTags` | `bool` | `return_tags` | `false` | — |
| `Order` | `int` | `order` | `0` | — |

[Исходник `DocsGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Docs/DocsGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Doc>`, содержащую список объектов [Doc](/reference/models/docs/doc).

</div>

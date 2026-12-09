<div class="vk-card">

# board.getTopics

Возвращает список тем в обсуждениях сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Board;

var parameters = new BoardGetTopicsParams
{
    GroupId = 1,
    Count = 10,
    Offset = 0
};

var topicsList = await api.Board.GetTopicsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `BoardGetTopicsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | Идентификатор сообщества, темы которого необходимо получить. |
| `TopicIds` | `string` | `topic_ids` | `""` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества тем. |
| `Count` | `int` | `count` | `10` | Количество тем, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |
| `Preview` | `bool` | `preview` | `false` | — |
| `PreviewLength` | `int` | `preview_length` | `90` | — |

[Исходник `BoardGetTopicsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Board/BoardGetTopicsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [BoardTopics](/reference/models/board/board-topics), содержащий список тем обсуждений.

</div>

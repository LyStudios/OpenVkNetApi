<div class="vk-card">

# board.getComments

Возвращает список комментариев к теме обсуждения в сообществе.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Board;

var parameters = new BoardGetCommentsParams
{
    GroupId = 1,
    TopicId = 12,
    Count = 20,
    Offset = 0
};

var commentsList = await api.Board.GetCommentsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `BoardGetCommentsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | Идентификатор сообщества, в котором находится тема. |
| `TopicId` | `int` | `topic_id` | `0` | Идентификатор темы обсуждения. |
| `NeedLikes` | `bool` | `need_likes` | `false` | — |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества комментариев. |
| `Count` | `int` | `count` | `10` | Количество комментариев, которое необходимо получить. |
| `Extended` | `bool` | `extended` | `false` | — |

[Исходник `BoardGetCommentsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Board/BoardGetCommentsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [BoardCommentsList](/reference/models/board/board-comments-list), содержащий список объектов комментариев.

</div>

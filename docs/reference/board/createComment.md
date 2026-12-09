<div class="vk-card">

# board.createComment

Добавляет новый комментарий в существующую тему обсуждения.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Тема должна быть открыта для комментирования.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Board;

var parameters = new BoardCreateCommentParams
{
    GroupId = 1,
    TopicId = 12,
    Message = "Полностью поддерживаю автора!"
};

int commentId = await api.Board.CreateCommentAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `BoardCreateCommentParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | Идентификатор сообщества, в котором находится тема. |
| `TopicId` | `int` | `topic_id` | `0` | Идентификатор темы обсуждения. |
| `Message` | `string` | `message` | `""` | Текст комментария. |
| `FromGroup` | `bool` | `from_group` | `true` | — |
| `StickerId` | `int?` | `sticker_id` | `null` | — |
| `Attachments` | `string` | `attachments` | `null` | — |

[Исходник `BoardCreateCommentParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Board/BoardCreateCommentParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает уникальный идентификатор созданного комментария (`int`).

</div>

<div class="vk-card">

# board.addTopic

Создает новую тему в обсуждениях группы/сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. У пользователя должны быть права на создание тем в данном сообществе.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Board;

var parameters = new BoardAddTopicParams
{
    GroupId = 1,
    Title = "Обсуждение новой версии",
    Text = "Здесь вы можете оставлять свои отзывы и предложения."
};

int topicId = await api.Board.AddTopicAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `BoardAddTopicParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | Идентификатор сообщества, в котором создается тема. |
| `Title` | `string` | `title` | `null` | Заголовок темы обсуждения. |
| `Text` | `string` | `text` | `null` | Текст первого (стартового) сообщения в теме. |
| `FromGroup` | `bool` | `from_group` | `true` | — |

[Исходник `BoardAddTopicParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Board/BoardAddTopicParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает уникальный идентификатор созданной темы (`int`).

</div>

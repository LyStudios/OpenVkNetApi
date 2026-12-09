<div class="vk-card">

# polls.create

Создает новый опрос, который затем можно прикрепить к записи или сообщению.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Polls;

var parameters = new PollsCreateParams
{
    Question = "Какой язык программирования ваш любимый?",
    Answers = new[] { "C#", "PHP", "JavaScript" },
    IsAnonymous = true
};

var poll = await api.Polls.CreateAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `PollsCreateParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Question` | `string` | `question` | `null` | Текст вопроса опроса. |
| `DisableUnvote` | `bool` | `disable_unvote` | `false` | — |
| `IsAnonymous` | `bool` | `is_anonymous` | `false` | Анонимный ли опрос. |
| `IsMultiple` | `bool` | `is_multiple` | `false` | — |
| `EndDate` | `int` | `end_date` | `0` | — |

[Исходник `PollsCreateParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Polls/PollsCreateParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект созданного опроса [Poll](/reference/models/polls/poll).

</div>

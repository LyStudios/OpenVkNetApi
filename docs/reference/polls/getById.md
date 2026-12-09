<div class="vk-card">

# polls.getById

Возвращает детальную информацию об опросе по его идентификатору.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.Enums;

var pollData = await api.Polls.GetByIdAsync(
    pollId: 45,
    extended: true,
    fields: UserFields.Photo50 | UserFields.Domain
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `pollId` | `int` | явное значение | Идентификатор опроса. |
| `extended` | `bool` | `false` | Возвращать ли дополнительную информацию о проголосовавших. |
| `fields` | `UserFields` | `UserFields.None` | Дополнительные поля профилей пользователей, если `extended` установлен в `true`. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `PollsGetById`, содержащий поле `Poll` с детальной информацией об опросе [Poll](/reference/models/polls/poll).

</div>

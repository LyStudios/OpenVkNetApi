<div class="vk-card">

# account.getBanned

Возвращает список пользователей, добавленных в черный список текущего аккаунта.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.Enums;

var bannedUsers = await api.Account.GetBannedAsync(offset: 0, count: 50, fields: UserFields.Sex);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `offset` | `int` | `0` | Смещение, необходимое для выборки определенного подмножества пользователей. |
| `count` | `int` | `100` | Количество пользователей, которое необходимо вернуть. |
| `fields` | `UserFields` | `UserFields.None` | Список дополнительных полей профилей пользователей, которые необходимо вернуть. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<User>`, содержащую список объектов [User](/reference/models/users/user).

</div>

<div class="vk-card">

# account.getCounters

Возвращает счетчики непрочитанных сообщений, новых заявок в друзья, уведомлений и др.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var counters = await api.Account.GetCountersAsync(filter: "friends,messages");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `filter` | `string` | `""` | Список счетчиков, которые необходимо получить, разделенных запятыми (например, `friends,messages,notifications`). |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [AccountCounters](/reference/models/account/account-counters) со значениями запрошенных счетчиков.

</div>

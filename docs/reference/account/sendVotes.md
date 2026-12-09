<div class="vk-card">

# account.sendVotes

Переводит голоса (внутреннюю валюту) со своего счета на счет другого пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Перевод голосов необратим.</span>
</div>

# Вызов метода

```csharp
var balance = await api.Account.SendVotesAsync(receiverId: 1, value: 10, message: "Спасибо за помощь!");
Console.WriteLine($"Остаток баланса: {balance.Votes}");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `receiverId` | `int` | явное значение | Идентификатор пользователя-получателя перевода. |
| `value` | `int` | явное значение | Количество переводимых голосов. |
| `message` | `string` | `""` | Сопроводительное сообщение к переводу. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [AccountBalance](/reference/models/account/account-balance) с обновленным балансом текущего пользователя.

</div>

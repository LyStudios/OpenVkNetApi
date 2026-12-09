<div class="vk-card">

# auth.getExchangeTokensInfo

Возвращает информацию о токенах обмена сессиями для межсервисной аутентификации.

# Вызов метода

```csharp
var info = await api.Auth.GetExchangeTokensInfoAsync(
    exchangeTokens: "exchange_token_abc"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `exchangeTokens` | `string` | `""` | — |
| `targetAppId` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExchangeTokenInfo](/reference/models/auth/exchange-token-info) со сроком жизни и привязанными данными.

</div>

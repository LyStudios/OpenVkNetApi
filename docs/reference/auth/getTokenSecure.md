<div class="vk-card">

# auth.getTokenSecure

Безопасно генерирует временный токен авторизации.

# Вызов метода

```csharp
var token = await api.Auth.GetTokenSecureAsync(
    nonce: "random_nonce_123"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `nonce` | `string` | `null` | Случайная уникальная строка (nonce). |
| `apiId` | `int?` | `null` | Идентификатор приложения. |
| `clientId` | `string` | `null` | Идентификатор клиента. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [AuthSecureToken](/reference/models/auth/auth-secure-token), содержащий безопасный токен и секрет.

</div>

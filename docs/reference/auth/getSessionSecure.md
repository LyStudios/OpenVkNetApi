<div class="vk-card">

# auth.getSessionSecure

Выполняет безопасную аутентификацию по учетным данным пользователя и возвращает сессионный токен.

# Вызов метода

```csharp
var session = await api.Auth.GetSessionSecureAsync(
    login: "my_login",
    password: "my_password"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `login` | `string` | `null`, явное значение | Логин пользователя. |
| `password` | `string` | `null`, явное значение | Пароль пользователя. |
| `apiId` | `int?` | `null`, явное значение | Идентификатор приложения. |
| `clientId` | `string` | `null`, явное значение | Идентификатор клиента. |
| `code` | `string` | `null`, явное значение | Код двухфакторной аутентификации (если требуется). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `username` | `string` | явное значение | — |
| `digest` | `string` | явное значение | — |
| `nonce` | `string` | явное значение | — |
| `scope` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает [AuthSecureSession](/reference/models/auth/auth-secure-session), содержащий токен доступа и идентификатор пользователя.

</div>

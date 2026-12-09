<div class="vk-card">

# execute.getUserInfo

Возвращает агрегированную информацию о текущем пользователе (профиль, настройки аккаунта, счетчики, начальные данные ленты новостей) за один HTTP-запрос.

## Вызов метода

```csharp
var userInfo = await api.Execute.GetUserInfoAsync();
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `fields` | `UserFields` | `UserFields.None` | Список дополнительных полей профиля пользователя для возврата. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [ExecuteUserInfo](/reference/models/execute/execute-user-info), содержащий скомпонованные данные пользователя.

</div>

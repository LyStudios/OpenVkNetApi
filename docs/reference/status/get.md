<div class="vk-card">

# status.get

Возвращает статус пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
var status = await api.Status.GetAsync(userId: 12, groupId: 0);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `int` | `0` | Идентификатор пользователя, статус которого нужно получить. |
| `groupId` | `int` | `0` | Идентификатор сообщества, статус которого нужно получить. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект статуса [UserStatus](/reference/models/status/user-status).

</div>

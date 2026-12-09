<div class="vk-card">

# account.unregisterDevice

Отменяет регистрацию устройства для отправки Push-уведомлений.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Метод следует вызывать при выходе из учетной записи на устройстве.</span>
</div>

# Вызов метода

```csharp
int result = await api.Account.UnregisterDeviceAsync(
    token: "device_push_token_xyz"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `token` | `string` | явное значение | Токен устройства, для которого отменяется регистрация. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешной отмены регистрации.

</div>

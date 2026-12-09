<div class="vk-card">

# account.registerDevice

Регистрирует устройство для отправки Push-уведомлений.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Метод используется мобильными и настольными клиентами для регистрации FCM/APNs токенов.</span>
</div>

# Вызов метода

```csharp
int result = await api.Account.RegisterDeviceAsync(
    token: "device_push_token_xyz",
    deviceModel: "Lumia 950",
    systemVersion: "Windows 10 Mobile"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `token` | `string` | явное значение | Уникальный токен устройства для сервиса push-уведомлений. |
| `deviceModel` | `string` | `""` | Модель устройства. |
| `deviceYear` | `string` | `""` | — |
| `systemVersion` | `string` | `""` | Версия операционной системы. |
| `settings` | `string` | `""` | Сериализованный JSON с настройками push-уведомлений. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешной регистрации устройства.

</div>

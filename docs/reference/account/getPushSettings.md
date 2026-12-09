<div class="vk-card">

# account.getPushSettings

Возвращает настройки push-уведомлений для текущего устройства или аккаунта.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var pushSettings = await api.Account.GetPushSettingsAsync(
    token: "device_token_xyz"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `token` | `string` | `""` | Идентификатор устройства для push-уведомлений. |
| `peerId` | `long` | `0` | — |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [AccountPushSettings](/reference/models/account/account-push-settings) с флагами включенных категорий уведомлений.

</div>

`AccountPushSettings.Sound` имеет тип `int?`. Если IM Broker возвращает JSON `true` или `false`, библиотека преобразует значение в `1` или `0`.

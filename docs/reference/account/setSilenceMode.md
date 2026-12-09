<div class="vk-card">

# account.setSilenceMode

Управляет режимом «Не беспокоить» (беззвучный режим уведомлений) для устройства или конкретного чата.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
int result = await api.Account.SetSilenceModeAsync(
    token: "device_push_token_xyz",
    time: 3600,
    peerId: 2000000001
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `token` | `string` | явное значение | Токен устройства. |
| `time` | `int` | `0`, явное значение | — |
| `peerId` | `long` | `0`, явное значение | — |
| `sound` | `int` | `0`, явное значение | — |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |
| `disabledMentions` | `int?` | явное значение | — |
| `disabledMassMentions` | `int?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного сохранения параметров.

</div>

<div class="vk-card">

# messages.getLongPollServer

Возвращает адрес сервера, ключ сессии и последний таймштамп для подключения к службе Long Poll сообщений.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя или сообщества.</span>
</div>

# Вызов метода

```csharp
var lpInfo = await api.Messages.GetLongPollServerAsync(needPts: 1, lpVersion: 3);
Console.WriteLine($"Адрес сервера: {lpInfo.Server}");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `needPts` | `int` | `1`, явное значение | Возвращать ли поле `pts`, необходимое для получения упущенной истории событий (`0` — не возвращать, `1` — возвращать). |
| `lpVersion` | `int` | `3`, явное значение | Версия протокола Long Poll. |
| `groupId` | `long?` | `null`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `useSsl` | `int?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает объект [LongPollServerInfo](/reference/models/messages/long-poll-server-info), содержащий ключ сессии (`Key`), хост сервера (`Server`) и временную метку (`Ts`).

</div>

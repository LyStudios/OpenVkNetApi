<div class="vk-card">

# notifications.fetch

Получает новые уведомления (метод для периодического получения обновлений / лонгполлинга).

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к уведомлениям.</span>
</div>

## Вызов метода

```csharp
using System.Threading;

CancellationTokenSource cts = new CancellationTokenSource();
var fetchResult = await api.Notifications.FetchAsync(lastId: "0", ct: cts.Token);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `lastId` | `string` | `"0"` | Идентификатор последнего обработанного уведомления. |
| `ct` | `CancellationToken` | `default` | Токен отмены для асинхронной операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [NotificationsFetch](/reference/models/notifications/notifications-fetch), содержащий список новых уведомлений, профили упомянутых пользователей и сообществ, а также идентификаторы для последующих запросов (`NextLastId`, `NewLastId`).

</div>

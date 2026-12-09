<div class="vk-card">

# notifications.get

Возвращает список уведомлений для текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к уведомлениям.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Notifications;

var parameters = new NotificationsGetParams
{
    Count = 10,
    Offset = 0
};

var collection = await api.Notifications.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NotificationsGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Count` | `int` | `count` | `10` | Количество возвращаемых уведомлений. |
| `From` | `string` | `from` | `""` | Токен для получения следующей страницы уведомлений. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества уведомлений. |
| `StartFrom` | `string` | `start_from` | `""` | Значение `start_from`, полученное в предыдущем запросе для пагинации. |
| `Filters` | `string` | `filters` | `""` | Список фильтров уведомлений через запятую (например, `"mentions,likes"`). |
| `StartTime` | `int` | `start_time` | `0` | Unix-время, начиная с которого необходимо вернуть уведомления. |
| `EndTime` | `int` | `end_time` | `0` | Unix-время, до которого необходимо вернуть уведомления. |
| `Archived` | `bool` | `archived` | `false` | Возвращать ли архивные уведомления. |

[Исходник `NotificationsGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Notifications/NotificationsGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию [ExtendedNotificationsCollection](/reference/models/notifications/extended-notifications-collection) с объектами [Notification](/reference/models/notifications/notification).

</div>

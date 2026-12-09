<div class="vk-card">

# reports.add

Отправляет жалобу на пользователя, сообщество или контент.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Reports;

var parameters = new ReportsAddParams
{
    Type = "user",
    OwnerId = 12,
    Reason = 0,
    Comment = "Спам и оскорбления в комментариях"
};

int result = await api.Reports.AddAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `ReportsAddParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца объекта. |
| `Comment` | `string` | `comment` | `""` | Дополнительный комментарий к жалобе. |
| `Reason` | `int` | `reason` | `0` | Причина жалобы (числовое значение от 0 до 8). |
| `Type` | `string` | `type` | `""` | Тип объекта жалобы (`user` — пользователь, `group` — сообщество, `post` — запись на стене и т.д.). |
| `ReportSource` | `string` | `report_source` | `""` | — |

[Исходник `ReportsAddParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Reports/ReportsAddParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного отправления жалобы.

</div>

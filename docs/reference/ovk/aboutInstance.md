<div class="vk-card">

# ovk.aboutInstance

Возвращает подробную информацию и статистику о текущем инстансе OpenVK.

<div class="vk-info">
  <span>💡 Для вызова этого метода не требуется авторизация пользователя (токен необязателен).</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.Enums;

var info = await api.Ovk.AboutInstanceAsync(
    fields: OvkInstanceFields.Statistics | OvkInstanceFields.Links,
    adminFields: UserFields.Photo50 | UserFields.Domain,
    groupFields: GroupFields.None
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `fields` | `OvkInstanceFields` | `OvkInstanceFields.None` | Битовые флаги для выбора возвращаемых полей инстанса (статистика, ссылки, администраторы, популярные сообщества). |
| `adminFields` | `UserFields` | `UserFields.None` | Дополнительные поля профилей администраторов, если они запрашиваются. |
| `groupFields` | `GroupFields` | `GroupFields.None` | Дополнительные поля профилей сообществ, если они запрашиваются. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [OvkAboutInstance](/reference/models/ovk/ovk-about-instance), содержащий запрошенную информацию о текущем инстансе OpenVK.

</div>

<div class="vk-card">

# wall.getSubscriptions

Возвращает список сообществ и пользователей, на чьи записи на стене подписан пользователь.

# Вызов метода

```csharp
var subs = await api.Wall.GetSubscriptionsAsync(
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `offset` | `int` | `0` | Смещение для выборки. |
| `count` | `int` | `20` | Количество подписок. |
| `extended` | `bool` | `false` | Возвращать ли полные объекты сообществ/пользователей. |
| `fields` | `UserFields` | `UserFields.None` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExtendedCollection&lt;Group&gt;](/reference/models/extended-collection) со списком подписок на стены.

</div>

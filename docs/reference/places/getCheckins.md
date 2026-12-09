<div class="vk-card">

# places.getCheckins

Возвращает список отметок пользователей (чекинов) в местах.

# Вызов метода

```csharp
var checkins = await api.Places.GetCheckinsAsync(
    latitude: 55.7558,
    longitude: 37.6173,
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `latitude` | `double` | `0.0` | — |
| `longitude` | `double` | `0.0` | — |
| `offset` | `int` | `0` | — |
| `count` | `int` | `20` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `Collection<Checkin>`, содержащий количество элементов `Count` и список отметок `Items`.

</div>

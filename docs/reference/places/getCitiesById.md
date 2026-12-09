<div class="vk-card">

# places.getCitiesById

Возвращает информацию о городах по их идентификаторам.

# Вызов метода

```csharp
var cities = await api.Places.GetCitiesByIdAsync(
    cityIds: new[] { 1, 2 }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `cityIds` | `IEnumerable<int>` | явное значение | Коллекция идентификаторов городов. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<PlaceCity>` с объектами найденных городов.

</div>

<div class="vk-card">

# places.getCountriesById

Возвращает информацию о странах по их идентификаторам.

# Вызов метода

```csharp
var countries = await api.Places.GetCountriesByIdAsync(
    countryIds: new[] { 1, 2 }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `countryIds` | `IEnumerable<int>` | явное значение | Коллекция идентификаторов стран. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<PlaceCountry>` с объектами найденных стран.

</div>

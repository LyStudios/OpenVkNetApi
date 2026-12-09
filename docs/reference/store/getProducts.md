<div class="vk-card">

# store.getProducts

Возвращает список продуктов магазина (например, наборов стикеров) с поддержкой фильтрации по купленным или активным.

# Вызов метода

```csharp
var products = await api.Store.GetProductsAsync(
    type: "stickers",
    filters: "purchased",
    extended: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `type` | `string` | `"stickers"` | — |
| `filters` | `string` | `""` | Фильтры (например `"purchased"`, `"active"`). |
| `extended` | `bool` | `true` | Возвращать ли полные данные о наборе. |
| `count` | `int` | `50` | — |
| `offset` | `int` | `0` | Смещение для пагинации. |
| `productIds` | `IEnumerable<int>` | `null` | Конкретный список идентификаторов продуктов. |
| `userId` | `int` | `0` | Идентификатор пользователя для фильтрации. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [Collection&lt;StoreProduct&gt;](/reference/models/store/store-product), содержащую общее число продуктов и список товаров.

</div>

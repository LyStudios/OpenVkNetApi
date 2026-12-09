<div class="vk-card">

# store.getStockItems

Возвращает товары витрины магазина по категориям каталога.

# Вызов метода

```csharp
var items = await api.Store.GetStockItemsAsync(
    type: "stickers",
    section: "free"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `type` | `string` | `"stickers"` | Тип товаров (`"stickers"`). |
| `section` | `string` | `""` | Секция каталога (`"free"`, `"all"`, `"popular"`). |
| `extended` | `bool` | `true` | Расширенная информация о товарах. |
| `count` | `int` | `50` | Количество записей на странице. |
| `offset` | `int` | `0` | Смещение для пагинации. |
| `merchant` | `string` | `""` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [Collection&lt;StoreProduct&gt;](/reference/models/store/store-product) с товарами витрины.

</div>

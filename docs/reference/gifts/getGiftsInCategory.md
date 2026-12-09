<div class="vk-card">

# gifts.getGiftsInCategory

Возвращает список доступных подарков внутри конкретной категории.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var catalogGifts = await api.Gifts.GetGiftsInCategoryAsync(id: 3, page: 1);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `id` | `int` | явное значение | Уникальный идентификатор категории подарков. |
| `page` | `int` | `1` | Номер страницы для пагинации списка подарков внутри категории. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает список `List<CatalogGift>`, содержащий объекты [CatalogGift](/reference/models/gifts/catalog-gift).

</div>

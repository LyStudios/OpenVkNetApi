<div class="vk-card">

# gifts.getCategories

Возвращает список категорий подарков из каталога.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var categories = await api.Gifts.GetCategoriesAsync(extended: true, page: 1);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `extended` | `bool` | `false` | Возвращать ли расширенную информацию о категориях (например, предзагруженный список подарков). |
| `page` | `int` | `1` | Номер страницы для пагинации категорий. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает список `List<GiftCategory>`, содержащий объекты [GiftCategory](/reference/models/gifts/gift-category).

</div>

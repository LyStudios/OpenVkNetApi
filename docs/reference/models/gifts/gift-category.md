<div class="vk-card">

# Объект GiftCategory (Категория подарков)

Представляет категорию подарков в каталоге.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор категории. |
| **Name** <br> `string` | Название категории подарков. |
| **Description** <br> `string` | Описание категории. |
| **Thumbnail** <br> `string` | URL-адрес обложки категории. |
| **Localizations** <br> `Dictionary<string, GiftCategoryLocalization>` | Словарь локализованных названий и описаний категории по коду языка (значения типа [GiftCategoryLocalization](/reference/models/gifts/gift-category-localization), `localizations`). |

</div>

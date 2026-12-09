<div class="vk-card">

# Объект StoreProduct (Товар магазина)

Представляет товар (например, набор стикеров) в каталоге магазина OpenVK, включая поля-обёртки метода `store.getStockItems`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Идентификатор товара (`id`). |
| **Type** <br> `string` | Тип товара (например, `"stickers"`) (`type`). |
| **Title** <br> `string` | Название товара (`title`). |
| **Name** <br> `string` | Имя товара (псевдоним для `Title`) (`name`). |
| **Description** <br> `string` | Описание товара (`description`). |
| **Author** <br> `string` | Автор / создатель товара (`author`). |
| **Purchased** <br> `int` | Признак покупки товара текущим пользователем (`1` — куплен, `0` — нет) (`purchased`). |
| **Active** <br> `int` | Признак активности товара (`1` — активен, `0` — нет) (`active`). |
| **Price** <br> `int` | Стоимость товара в голосах/монетах (`price`). |
| **PriceStr** <br> `string` | Отформатированная строка стоимости (например, `"Бесплатно"` или `"10 монет"`) (`price_str`). |
| **Photo128** <br> `string` | URL превью-изображения размером 128px (`photo_128`). |
| **Photo256** <br> `string` | URL превью-изображения размером 256px (`photo_256`). |
| **Photo512** <br> `string` | URL превью-изображения размером 512px (`photo_512`). |
| **IsAnimated** <br> `bool` | Содержит ли набор анимированные стикеры (`is_animated`). |
| **StickersCount** <br> `int` | Количество стикеров в наборе (`stickers_count`). |
| **StickerIds** <br> `List<int>` | Список идентификаторов стикеров в наборе (`sticker_ids`). |
| **Product** <br> [`StoreProduct`](/reference/models/store/store-product) | Вложенный объект товара, возвращаемый методом `store.getStockItems` (`product`). |
| **CanPurchase** <br> `int?` | Можно ли приобрести товар (`1` или `0`, возвращается `store.getStockItems`) (`can_purchase`). |
| **Free** <br> `int?` | Является ли товар бесплатным (`1` или `0`, возвращается `store.getStockItems`) (`free`). |
| **IsNew** <br> `int?` | Помечен ли товар как новинка (`1` или `0`, возвращается `store.getStockItems`) (`is_new`). |
| **Promoted** <br> `int` | Флаг продвигаемого товара, возвращаемый методом `store.getProducts` (`promoted`). |
| **PurchaseDate** <br> `long?` | Временная метка Unix совершения покупки товара (`purchase_date`). |
| **Photo35** <br> `string` | URL иконки размером 35px (`photo_35`). |
| **Photo70** <br> `string` | URL иконки размером 70px (`photo_70`). |
| **Photo140** <br> `string` | URL иконки размером 140px (`photo_140`). |
| **Photo296** <br> `string` | URL иконки размером 296px (`photo_296`). |
| **Photo592** <br> `string` | URL иконки размером 592px (`photo_592`). |
| **BaseUrl** <br> `string` | Базовый URL для ресурсов стикеров данного товара (`base_url`). |
| **HasAnimation** <br> `bool` | Признак наличия анимационных ресурсов у товара (`has_animation`). |
| **AnimationUrl** <br> `string` | URL превью-анимации товара, если доступен (`animation_url`). |
| **Stickers** <br> `List<Sticker>` | Список стикеров ([Sticker](/reference/models/stickers/sticker)), принадлежащих товару (`stickers`). |
| **Previews** <br> `List<StoreProductPreview>` | Список вариантов превью-изображений ([StoreProductPreview](/reference/models/store/store-product-preview)) товара (`previews`). |
| **Gift** <br> [`Gift`](/reference/models/gifts/gift) | Представление подарка, связанного с данным набором стикеров, если применимо (`gift`). |

</div>

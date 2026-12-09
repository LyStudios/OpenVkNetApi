<div class="vk-card">

# Объект StickerPack (Набор стикеров)

Представляет набор стикеров (стикерпак) в OpenVK API.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор набора стикеров (`id`). |
| **Title** <br> `string` | Название набора стикеров (`title`). |
| **Name** <br> `string` | Имя набора стикеров (псевдоним для `Title`) (`name`). |
| **Author** <br> `string` | Автор стикерпака (`author`). |
| **Description** <br> `string` | Описание набора стикеров (`description`). |
| **Price** <br> `int` | Стоимость стикерпака в голосах/монетах (`price`). |
| **Purchased** <br> `bool` | Приобретён ли набор текущим пользователем (`purchased`). |
| **Active** <br> `bool` | Активен ли набор стикеров (`active`). |
| **Slug** <br> `string` | ЧПУ-идентификатор (slug) набора стикеров (`slug`). |
| **EndTime** <br> `long?` | Временная метка Unix окончания продаж лимитированного набора (или `0`) (`end_time`). |
| **Photo35** <br> `string` | URL иконки набора размером 35px (`photo_35`). |
| **Photo70** <br> `string` | URL иконки набора размером 70px (`photo_70`). |
| **Photo128** <br> `string` | URL превью-иконки набора размером 128px (`photo_128`). |
| **Photo140** <br> `string` | URL иконки набора размером 140px (`photo_140`). |
| **Photo256** <br> `string` | URL превью-иконки набора размером 256px (`photo_256`). |
| **Photo296** <br> `string` | URL иконки набора размером 296px (`photo_296`). |
| **Photo512** <br> `string` | URL иконки набора размером 512px (`photo_512`). |
| **IsAnimated** <br> `bool?` | Содержит ли набор анимированные стикеры (`is_animated`). |
| **AnimationUrl** <br> `string` | URL превью-анимации для анимированного набора стикеров (`animation_url`). |
| **StickersCount** <br> `int?` | Общее количество стикеров в наборе (`stickers_count`). |
| **StickerIds** <br> `List<int>` | Список идентификаторов стикеров, входящих в набор (`sticker_ids`). |
| **Stickers** <br> `List<Sticker>` | Список стикеров ([Sticker](/reference/models/stickers/sticker)), входящих в набор (`stickers`). |

</div>

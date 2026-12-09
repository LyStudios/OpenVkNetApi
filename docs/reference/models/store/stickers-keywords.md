<div class="vk-card">

# Объект StickersKeywords (Подсказки стикеров по ключевым словам)

Представляет карту соответствия ключевых слов и эмодзи стикерам для мгновенных подсказок (`OpenVkNetApi.Models.Store.StickersKeywords`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Count** <br> `int` | Общее количество записей ключевых слов (`count`). |
| **Dictionary** <br> `Dictionary<string, List<int>>` | Словарь соответствия ключевых слов/эмодзи спискам идентификаторов стикеров (заполняется из поля `dictionary` как при нативном массиве групп, так и при legacy-объекте; помечено `[JsonIgnore]`). |
| **KeywordGroups** <br> `List<StickerKeywordGroup>` | Список групп подсказок ([StickerKeywordGroup](/reference/models/store/sticker-keyword-group)), возвращаемых нативным API OpenVK в массиве `dictionary` (если `dictionary` пришёл объектом старого формата, остаётся `null`; помечено `[JsonIgnore]`). |
| **BaseUrl** <br> `string` | Базовый URL для изображений стикеров (`base_url`). |
| **StickersHash** <br> `string` | Хэш кэша метаданных стикеров (`stickers_hash`). |
| **ProductsHash** <br> `string` | Хэш кэша доступных товаров (`products_hash`). |
| **Stickers** <br> `List<Sticker>` | Список метаданных стикеров ([Sticker](/reference/models/stickers/sticker)), если запрошены (`stickers`). |

</div>

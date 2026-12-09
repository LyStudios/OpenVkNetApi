<div class="vk-card">

# Объект Sticker (Стикер)

Представляет отдельный стикер из набора в OpenVK API.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **StickerId** <br> `int` | Идентификатор стикера (`sticker_id`). |
| **Id** <br> `int?` | Альтернативный идентификатор стикера, если возвращается API (`id`). |
| **EffectiveId** <br> `int` | Вычисляемый эффективный идентификатор стикера (приоритет у `StickerId`, иначе `Id` или `0`; помечено `[JsonIgnore]`). |
| **ProductId** <br> `int` | Идентификатор товара (набора стикеров), которому принадлежит стикер (`product_id`). |
| **Images** <br> `List<StickerImage>` | Список вариантов изображения стикера ([StickerImage](/reference/models/stickers/sticker-image)) в разных разрешениях без фона (`images`). |
| **ImagesWithBackground** <br> `List<StickerImage>` | Список вариантов изображения стикера ([StickerImage](/reference/models/stickers/sticker-image)) с фоном (`images_with_background`). |
| **AnimationUrl** <br> `string` | URL анимации для анимированных стикеров (`animation_url`). |
| **Emoji** <br> `string` | Эмодзи или ключевые слова, связанные с этим стикером (`emoji`). |
| **IsAnimated** <br> `bool?` | Признак того, является ли стикер анимированным (например, Lottie) (`is_animated`). |
| **Animations** <br> `List<StickerAnimation>` | Список вариантов анимации ([StickerAnimation](/reference/models/stickers/sticker-animation)) для анимированного стикера (`animations`). |
| **IsAllowed** <br> `bool?` | Доступен ли стикер текущему пользователю (`is_allowed`). |
| **Width** <br> `int?` | Ширина стикера в пикселях, если передана напрямую (`width`). |
| **Height** <br> `int?` | Высота стикера в пикселях, если передана напрямую (`height`). |
| **Url** <br> `string` | Прямой URL стикера, если возвращается API (`url`). |
| **Photo64** <br> `string` | URL изображения стикера размером 64px (legacy-поле VK/OpenVK API) (`photo_64`). |
| **Photo128** <br> `string` | URL изображения стикера размером 128px (legacy-поле VK/OpenVK API) (`photo_128`). |
| **Photo256** <br> `string` | URL изображения стикера размером 256px (legacy-поле VK/OpenVK API) (`photo_256`). |
| **Photo352** <br> `string` | URL изображения стикера размером 352px (legacy-поле VK/OpenVK API) (`photo_352`). |
| **Photo512** <br> `string` | URL изображения стикера размером 512px (legacy-поле VK/OpenVK API) (`photo_512`). |
| **Photo352WithBackground** <br> `string` | URL изображения стикера размером 352px с фоном (legacy-поле VK/OpenVK API) (`photo_352_with_background`). |
| **Photo512WithBackground** <br> `string` | URL изображения стикера размером 512px с фоном (legacy-поле VK/OpenVK API) (`photo_512_with_background`). |

# Методы объекта

- **`GetImageUrl(int preferredSize = 256)`** — возвращает наиболее подходящий URL стикера из `Images` либо из legacy-полей (`Photo512`, `Photo352`, `Photo256`, `Photo128`, `Photo64`) или `Url`.
- **`GetResolvedImageUrl(string instanceBaseUrl = null, int preferredSize = 256)`** — возвращает абсолютный URL, разрешая относительный путь относительно `instanceBaseUrl` или формируя фоллбек-адрес `/stickers/{id}/{preferredSize}.png`, если URL не был передан.

</div>

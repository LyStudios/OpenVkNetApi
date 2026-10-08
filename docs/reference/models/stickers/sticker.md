<div class="vk-card">

# Объект Sticker (Стикер)

Представляет отдельный стикер из набора.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **StickerId** <br> `int` | Идентификатор стикера (`sticker_id`). |
| **Id** <br> `int?` | Альтернативный идентификатор стикера (`id`). |
| **EffectiveId** <br> `int` | Эффективный ID стикера (приоритет у `StickerId`, затем `Id`). |
| **ProductId** <br> `int` | Идентификатор набора стикеров, к которому он принадлежит. |
| **Images** <br> `List<StickerImage>` | Изображения стикера в различных разрешениях без фона. |
| **ImagesWithBackground** <br> `List<StickerImage>` | Изображения стикера с фоном. |
| **AnimationUrl** <br> `string` | URL анимации для анимированных стикеров (`animation_url`). |
| **IsAllowed** <br> `bool?` | Доступен ли стикер пользователю. |
| **Photo64** .. **Photo512** <br> `string` | Прямые URL копий стикера (legacy поля VK/OpenVK API: `photo_64`, `photo_128`, `photo_256`, `photo_352`, `photo_512`). |

# Методы объекта

- **`GetImageUrl(int preferredSize = 256)`** — возвращает наиболее подходящий URL стикера из `Images` или фоллбеков `Photo512`/`Photo256`/`Photo128`.
- **`GetResolvedImageUrl(string instanceBaseUrl = null, int preferredSize = 256)`** — возвращает абсолютный URL, резолвя относительный путь инстанции или генерируя фоллбек адрес (`/stickers/{id}/{size}.png`), если список `Images` был пуст.

</div>

<div class="vk-card">

# Объект Photo (Фотография)

Представляет собой фотографию в OpenVK. Содержит как современные поля (`Sizes`, `OriginalPhoto`), так и устаревшие поля размеров для максимальной совместимости.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **PhotoId** <br> `int?` | Устаревший идентификатор фотографии, используемый в старых методах API; обычно дублирует `Id` (JSON-ключ `pid`). |
| **Id** <br> `int` | Уникальный идентификатор фотографии (JSON-ключ `id`). |
| **AccessKey** <br> `string` | Ключ доступа для приватных фотографий, необходимый при прикреплении к сообщениям (JSON-ключ `access_key`). |
| **Aid** <br> `int?` | Устаревший идентификатор альбома; при наличии предпочтительно использовать `AlbumId` (JSON-ключ `aid`). |
| **AlbumId** <br> `int?` | Идентификатор альбома, которому принадлежит фотография (JSON-ключ `album_id`). |
| **OwnerId** <br> `int` | Идентификатор владельца фотографии (JSON-ключ `owner_id`). |
| **UserId** <br> `int` | Идентификатор пользователя, загрузившего фотографию; может отличаться от `OwnerId` (JSON-ключ `user_id`). |
| **Date** <br> `long` | Время загрузки фотографии в формате Unix time (JSON-ключ `date`). |
| **Created** <br> `long` | Время создания фотографии в формате Unix time; часто совпадает с `Date` (JSON-ключ `created`). |
| **Width** <br> `int?` | Ширина оригинального изображения в пикселях (JSON-ключ `width`). |
| **Height** <br> `int?` | Высота оригинального изображения в пикселях (JSON-ключ `height`). |
| **Photo75** <br> `string` | URL миниатюры размером до 75 px (устаревшее поле, JSON-ключ `photo_75`). |
| **SrcSmall** <br> `string` | Альтернативный URL малой миниатюры (устаревший псевдоним, JSON-ключ `src_small`). |
| **Photo130** <br> `string` | URL копии размером около 130 px (JSON-ключ `photo_130`). |
| **Src** <br> `string` | Устаревший общий URL превью (JSON-ключ `src`). |
| **Photo604** <br> `string` | URL копии размером около 604 px (JSON-ключ `photo_604`). |
| **SrcBig** <br> `string` | Альтернативный URL крупного превью (устаревший псевдоним, JSON-ключ `src_big`). |
| **Photo807** <br> `string` | URL копии размером около 807 px (JSON-ключ `photo_807`). |
| **SrcXbig** <br> `string` | Устаревший псевдоним расширенного превью (JSON-ключ `src_xbig`). |
| **Photo1280** <br> `string` | URL копии размером около 1280 px (JSON-ключ `photo_1280`). |
| **SrcXxbig** <br> `string` | Устаревший псевдоним очень крупного превью (JSON-ключ `src_xxbig`). |
| **Photo2560** <br> `string` | URL копии размером около 2560 px (JSON-ключ `photo_2560`). |
| **SrcXxxbig** <br> `string` | Устаревший псевдоним превью максимального размера (JSON-ключ `src_xxxbig`). |
| **Url** <br> `string` | Прямая CDN-ссылка на фотографию (JSON-ключ `url`). |
| **OriginalSource** <br> `string` | URL-адрес оригинального изображения максимального разрешения (JSON-ключ `src_original`). |
| **OriginalPhoto** <br> [OriginalPhoto](/reference/models/photos/original-photo) | Подробные метаданные оригинальной фотографии (JSON-ключ `orig_photo`). |
| **Likes** <br> [PhotoLikes](/reference/models/photos/photo-likes) | Информация об отметках «Мне нравится» на фотографии (JSON-ключ `likes`). |
| **Comments** <br> [PhotoComments](/reference/models/photos/photo-comments) | Информация о комментариях к фотографии (JSON-ключ `comments`). |
| **CanComment** <br> `bool?` | Может ли текущий пользователь комментировать фотографию (JSON-ключ `can_comment`). |
| **CanRepost** <br> `bool?` | Может ли текущий пользователь сделать репост фотографии (JSON-ключ `can_repost`). |
| **HasTags** <br> `bool?` | Имеет ли фотография отметки пользователей (JSON-ключ `has_tags`). |
| **Text** <br> `string` | Текстовое описание фотографии (JSON-ключ `text`). |
| **Sizes** <br> `List<PhotoSize>` | Список доступных размеров фотографии ([PhotoSize](/reference/models/photos/photo-size)) с URL и габаритами; предпочтителен вместо устаревших полей размеров (JSON-ключ `sizes`). |
| **CanLike** <br> `bool?` | Может ли текущий пользователь поставить отметку «Мне нравится» (JSON-ключ `can_like`). |
| **CanPost** <br> `bool?` | Может ли текущий пользователь публиковать комментарии к фотографии (JSON-ключ `can_post`). |
| **CanPublish** <br> `bool?` | Может ли фотография быть опубликована / репостнута (JSON-ключ `can_publish`). |
| **UserLikes** <br> `bool?` | Поставил ли текущий пользователь отметку «Мне нравится» на фотографию (JSON-ключ `user_likes`). |
| **Tags** <br> `Collection<PhotoTag>` | Коллекция отметок ([Collection](/reference/models/collection) объектов [PhotoTag](/reference/models/photos/photo-tag)), возвращаемая при передаче фотографии внутри вложений записей и комментариев (JSON-ключ `tags`). |

</div>

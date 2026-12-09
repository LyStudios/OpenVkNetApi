<div class="vk-card">

# Объект Video (Видеозапись)

Представляет собой видеозапись в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **CanComment** <br> `int?` | Может ли текущий пользователь комментировать видеозапись (JSON-ключ `can_comment`). |
| **CanLike** <br> `int?` | Может ли текущий пользователь поставить отметку «Мне нравится» (JSON-ключ `can_like`). |
| **CanRepost** <br> `int?` | Может ли текущий пользователь сделать репост видеозаписи (JSON-ключ `can_repost`). |
| **CanSubscribe** <br> `int?` | Может ли текущий пользователь подписаться на автора видеозаписи (JSON-ключ `can_subscribe`). |
| **CanAddToFaves** <br> `int?` | Может ли текущий пользователь добавить видеозапись в закладки (JSON-ключ `can_add_to_faves`). |
| **CanAdd** <br> `int?` | Может ли текущий пользователь добавить видеозапись к себе (JSON-ключ `can_add`). |
| **Image** <br> `List<PhotoSize>` | Список обложек (превью) видеозаписи в разных размерах ([PhotoSize](/reference/models/photos/photo-size), JSON-ключ `image`). |
| **Width** <br> `int?` | Ширина видео в пикселях (JSON-ключ `width`). |
| **Height** <br> `int?` | Высота видео в пикселях (JSON-ключ `height`). |
| **Id** <br> `int` | Уникальный идентификатор видеозаписи (JSON-ключ `id`). |
| **Vid** <br> `int?` | Устаревший псевдоним `Id`, возвращаемый OpenVK (JSON-ключ `vid`). |
| **AccessKey** <br> `string` | Ключ доступа для приватных, скрытых или прикреплённых к сообщениям видеозаписей (JSON-ключ `access_key`). |
| **OwnerId** <br> `int` | Идентификатор владельца видеозаписи (JSON-ключ `owner_id`). |
| **UserId** <br> `int?` | Идентификатор пользователя, загрузившего видеозапись (JSON-ключ `user_id`). |
| **Title** <br> `string` | Название видеозаписи (JSON-ключ `title`). |
| **Description** <br> `string` | Описание видеозаписи (JSON-ключ `description`). |
| **IsFavorite** <br> `bool?` | Добавлена ли видеозапись в закладки текущего пользователя (JSON-ключ `is_favorite`). |
| **Files** <br> [VideoFiles](/reference/models/video/video-files) | Ссылки и конечные точки видеофайлов в разных разрешениях (JSON-ключ `files`). |
| **Platform** <br> `string` | Платформа, на которой размещено или воспроизводится видео (JSON-ключ `platform`). |
| **Added** <br> `int?` | Добавлена ли видеозапись в список видео пользователя (`1` — добавлена, `0` — нет, JSON-ключ `added`). |
| **Repeat** <br> `int?` | Флаг зацикленного воспроизведения видео (JSON-ключ `repeat`). |
| **Type** <br> `string` | Тип видеозаписи (JSON-ключ `type`, например, `video`, `music_video`). |
| **IsProcessed** <br> `bool?` | Обработана ли видеозапись сервером и готова ли она к воспроизведению (JSON-ключ `is_processed`). |
| **Reposts** <br> [RepostsInfo](/reference/models/reposts-info) | Информация о репостах видеозаписи (JSON-ключ `reposts`). |
| **Likes** <br> [LikesInfo](/reference/models/likes-info) | Информация об отметках «Мне нравится» (JSON-ключ `likes`). |
| **Duration** <br> `int?` | Длительность видеозаписи в секундах (JSON-ключ `duration`). |
| **Date** <br> `long` | Время загрузки видеозаписи в формате Unix time (JSON-ключ `date`). |
| **Player** <br> `string` | URL-адрес видеоплеера (JSON-ключ `player`). |
| **Views** <br> `int` | Количество просмотров видеозаписи (JSON-ключ `views`). |
| **Comments** <br> `int` | Количество комментариев к видеозаписи (JSON-ключ `comments`). |
| **Photo130** <br> `string` | URL миниатюры видео шириной 130 px (JSON-ключ `photo_130`). |
| **Photo320** <br> `string` | URL миниатюры видео шириной 320 px (JSON-ключ `photo_320`). |
| **Photo800** <br> `string` | URL миниатюры видео шириной 800 px (JSON-ключ `photo_800`). |
| **Thumbnail** <br> `string` | URL миниатюры, возвращаемый для видео внутри вложений записей на стене (JSON-ключ `thumbnail`). |
| **Link** <br> `string` | Ссылка на видео, возвращаемая в уведомлениях (JSON-ключ `link`). |
| **ImageMedium** <br> `string` | URL среднего превью-изображения, возвращаемый в устаревших версиях API (JSON-ключ `image_medium`). |

</div>

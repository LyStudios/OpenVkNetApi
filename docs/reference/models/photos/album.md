<div class="vk-card">

# Объект Album (Фотоальбом)

Представляет собой альбом с фотографиями в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор альбома (JSON-ключ `id`). |
| **Aid** <br> `int?` | Устаревший псевдоним `Id`, возвращаемый OpenVK (JSON-ключ `aid`). |
| **ThumbId** <br> `int` | Идентификатор фотографии, являющейся обложкой альбома (JSON-ключ `thumb_id`). |
| **OwnerId** <br> `int` | Идентификатор владельца альбома (JSON-ключ `owner_id`). |
| **Title** <br> `string` | Название фотоальбома (JSON-ключ `title`). |
| **Description** <br> `string` | Текстовое описание альбома (JSON-ключ `description`). |
| **Created** <br> `long` | Время создания альбома в формате Unix time (JSON-ключ `created`). |
| **Updated** <br> `long` | Время последнего обновления альбома в формате Unix time (JSON-ключ `updated`). |
| **Size** <br> `int` | Количество фотографий в альбоме (JSON-ключ `size`). |
| **CanUpload** <br> `bool` | Может ли текущий пользователь загружать фотографии в этот альбом (JSON-ключ `can_upload`). |
| **ThumbSrc** <br> `string` | URL-адрес обложки альбома (JSON-ключ `thumb_src`). |
| **Privacy** <br> `int?` | Настройка приватности просмотра альбома (JSON-ключ `privacy`). |
| **PrivacyComment** <br> `int?` | Настройка приватности комментирования альбома (JSON-ключ `privacy_comment`). |
| **UploadByAdminsOnly** <br> `int?` | Флаг, указывающий, что загружать фотографии могут только администраторы (JSON-ключ `upload_by_admins_only`). |
| **CommentsDisabled** <br> `int?` | Флаг, указывающий, что комментирование фотографий в альбоме отключено (JSON-ключ `comments_disabled`). |
| **Sizes** <br> `Dictionary<string, PhotoSize>` | Словарь доступных размеров обложки альбома ([PhotoSize](/reference/models/photos/photo-size), JSON-ключ `sizes`). |

</div>

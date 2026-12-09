<div class="vk-card">

# Объект Album (Аудиоальбом / Плейлист)

Представляет собой плейлист (аудиоальбом) в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор альбома (JSON-ключ `id`). |
| **OwnerId** <br> `int` | Идентификатор пользователя или сообщества — владельца плейлиста (JSON-ключ `owner_id`). |
| **Title** <br> `string` | Название аудиоальбома (JSON-ключ `title`). |
| **Description** <br> `string` | Описание аудиоальбома (JSON-ключ `description`). |
| **Size** <br> `int` | Количество аудиозаписей в альбоме (JSON-ключ `size`). |
| **Length** <br> `int` | Суммарная длительность всех аудиозаписей в альбоме в секундах (JSON-ключ `length`). |
| **Created** <br> `int` | Время создания альбома в формате Unix time (JSON-ключ `created`). |
| **Modified** <br> `int?` | Время последнего обновления альбома в формате Unix time (JSON-ключ `modified`). |
| **Accessible** <br> `bool` | Доступен ли альбом текущему пользователю (JSON-ключ `accessible`). |
| **Editable** <br> `bool` | Может ли текущий пользователь редактировать альбом (JSON-ключ `editable`). |
| **Bookmarked** <br> `bool` | Находится ли альбом в закладках текущего пользователя (JSON-ключ `bookmarked`). |
| **Listens** <br> `int` | Количество прослушиваний альбома (JSON-ключ `listens`). |
| **CoverUrl** <br> `string` | URL-адрес обложки плейлиста (JSON-ключ `cover_url`). |
| **Searchable** <br> `bool` | Доступен ли альбом в поиске (JSON-ключ `searchable`). |
| **Thumb** <br> [PlaylistThumb](/reference/models/audio/playlist-thumb) | Информация об обложке (миниатюре) плейлиста (JSON-ключ `thumb`). |

</div>

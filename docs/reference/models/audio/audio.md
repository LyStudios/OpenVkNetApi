<div class="vk-card">

# Объект Audio (Аудиозапись)

Представляет собой аудиофайл (трек) в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **UniqueId** <br> `string` | Уникальный строковый идентификатор аудиозаписи (JSON-ключ `unique_id`). |
| **AudioId** <br> `int?` | Идентификатор аудиозаписи в устаревшем формате (JSON-ключ `aid`). |
| **Id** <br> `int?` | Основной числовой идентификатор аудиозаписи (JSON-ключ `id`). |
| **GlobalId** <br> `int?` | Глобальный идентификатор аудиозаписи в базе данных, используемый методом `audio.beacon` (JSON-ключ `global_id`). |
| **Artist** <br> `string` | Имя исполнителя или название группы (JSON-ключ `artist`). |
| **Performer** <br> `string` | Устаревший псевдоним `Artist`, возвращаемый OpenVK (JSON-ключ `performer`). |
| **Title** <br> `string` | Название композиции (JSON-ключ `title`). |
| **Duration** <br> `int?` | Длительность аудиозаписи в секундах (JSON-ключ `duration`). |
| **Album** <br> [Album](/reference/models/audio/album) | Объект аудиоальбома (плейлиста), к которому принадлежит трек (JSON-ключ `album`). |
| **AlbumId** <br> `string` | Идентификатор альбома (JSON-ключ `album_id`). |
| **Url** <br> `string` | Прямая ссылка на воспроизведение аудиофайла (JSON-ключ `url`). |
| **Listens** <br> `int?` | Количество прослушиваний трека (JSON-ключ `listens`). |
| **Manifest** <br> `string` | Манифест для потокового воспроизведения аудиозаписи (JSON-ключ `manifest`). |
| **Keys** <br> [AudioKeys](/reference/models/audio/audio-keys) | Ключи воспроизведения аудиозаписи (JSON-ключ `keys`). |
| **Genre** <br> `int` | Числовой идентификатор жанра (JSON-ключ `genre`). |
| **GenreId** <br> `int` | Числовой идентификатор жанра (JSON-ключ `genre_id`). |
| **GenreStr** <br> `string` | Текстовое название жанра аудиозаписи (JSON-ключ `genre_str`). |
| **OwnerId** <br> `int` | Идентификатор пользователя или сообщества — владельца аудиозаписи (JSON-ключ `owner_id`). |
| **Oid** <br> `int?` | Устаревший псевдоним `OwnerId`, возвращаемый OpenVK (JSON-ключ `oid`). |
| **LyricsId** <br> `int?` | Идентификатор текста песни, если он доступен (JSON-ключ `lyrics_id`). |
| **LegacyLyricsId** <br> `int?` | Устаревший псевдоним `LyricsId`, возвращаемый OpenVK (JSON-ключ `lyricsID`). |
| **Added** <br> `bool` | Добавлена ли аудиозапись в коллекцию текущего пользователя (JSON-ключ `added`). |
| **Editable** <br> `bool` | Может ли текущий пользователь редактировать аудиозапись (JSON-ключ `editable`). |
| **Searchable** <br> `bool` | Доступна ли аудиозапись в глобальном поиске (JSON-ключ `searchable`). |
| **Explicit** <br> `bool` | Содержит ли аудиозапись ненормативную лексику / контент для взрослых (JSON-ключ `explicit`). |
| **Withdrawn** <br> `bool` | Изъята ли аудиозапись из публичного доступа (JSON-ключ `withdrawn`). |
| **Ready** <br> `bool` | Готова ли аудиозапись к воспроизведению после обработки сервером (JSON-ключ `ready`). |
| **User** <br> [AudioUser](/reference/models/audio/audio-user) | Информация о пользователе, загрузившем аудиозапись (JSON-ключ `user`). |

</div>

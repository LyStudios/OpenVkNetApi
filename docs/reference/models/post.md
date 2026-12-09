<div class="vk-card">

# Объект Post (Запись на стене)

Представляет собой запись на стене пользователя или сообщества, а также элемент новостной ленты в OpenVK API.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор записи (JSON-ключ `id`). |
| **FromId** <br> `int` | Идентификатор автора записи (JSON-ключ `from_id`). |
| **OwnerId** <br> `int` | Идентификатор владельца стены, на которой размещена запись (JSON-ключ `owner_id`). |
| **ToId** <br> `int?` | Устаревший псевдоним `OwnerId`, возвращаемый методами стены в OpenVK (JSON-ключ `to_id`). |
| **Date** <br> `long` | Время публикации записи в формате Unix time (JSON-ключ `date`). |
| **PostType** <br> `string` | Тип записи (JSON-ключ `post_type`, например, `post`, `copy`, `reply`). |
| **Text** <br> `string` | Текст публикации (JSON-ключ `text`). |
| **CopyHistory** <br> `List<Post>` | История репостов — список исходных записей ([Post](/reference/models/post)), если запись является репостом (JSON-ключ `copy_history`). |
| **CanEdit** <br> `bool?` | Может ли текущий пользователь редактировать запись (JSON-ключ `can_edit`). |
| **CanDelete** <br> `bool?` | Может ли текущий пользователь удалить запись (JSON-ключ `can_delete`). |
| **CanPin** <br> `bool?` | Может ли текущий пользователь закрепить запись (JSON-ключ `can_pin`). |
| **CanArchive** <br> `bool?` | Может ли текущий пользователь архивировать запись (JSON-ключ `can_archive`). |
| **IsArchived** <br> `bool?` | Находится ли запись в архиве (JSON-ключ `is_archived`). |
| **IsPinned** <br> `bool?` | Закреплена ли запись вверху стены (JSON-ключ `is_pinned`). |
| **IsExplicit** <br> `bool?` | Содержит ли запись откровенный / взрослый контент NSFW (JSON-ключ `is_explicit`). |
| **Attachments** <br> `List<Attachment>` | Список вложений к записи ([Attachment](/reference/models/attachments/attachment): фото, видео, аудио, документы и др., JSON-ключ `attachments`). |
| **PostSource** <br> [PostSource](/reference/models/post-source) | Информация об источнике публикации записи (JSON-ключ `post_source`). |
| **Comments** <br> [CommentsInfo](/reference/models/comments-info) | Информация о комментариях к записи (JSON-ключ `comments`). |
| **Likes** <br> [LikesInfo](/reference/models/likes-info) | Информация об отметках «Мне нравится» (JSON-ключ `likes`). |
| **Reposts** <br> [RepostsInfo](/reference/models/reposts-info) | Информация о репостах записи (JSON-ключ `reposts`). |
| **Views** <br> [PostViews](/reference/models/post-views) | Информация о просмотрах записи, если доступна (JSON-ключ `views`). |
| **Copyright** <br> `string` | Ссылка или отображаемое название источника, извлечённые из `CopyrightInfo` (JSON-ключ `copyright`) для обратной совместимости. |
| **CopyrightInfo** <br> [PostCopyright](/reference/models/post-copyright) | Структурированный объект источника публикации, возвращаемый OpenVK (JSON-ключ `copyright`). |
| **SignerId** <br> `int?` | Идентификатор автора, подписавшего запись от имени сообщества (JSON-ключ `signer_id`). |
| **FinalPost** <br> `int?` | Флаг последней записи в серии (JSON-ключ `final_post`). |
| **Geo** <br> [Geo](/reference/models/geo) | Информация о местоположении, прикреплённая к записи (JSON-ключ `geo`). |
| **Type** <br> `string` | Тип элемента новостной ленты (JSON-ключ `type`, обычно `post`). |
| **SourceId** <br> `int?` | Идентификатор источника новости — пользователя или сообщества (JSON-ключ `source_id`). |
| **PostId** <br> `int?` | Альтернативный или устаревший идентификатор записи (JSON-ключ `post_id`). |
| **Photos** <br> `Collection<Photo>` | Коллекция фотографий ([Collection](/reference/models/collection) объектов [Photo](/reference/models/photos/photo)), возвращаемая для фото-элементов ленты (`newsfeed.get` с `filters=photo`, JSON-ключ `photos`). |
| **CopyOwnerId** <br> `int?` | Устаревший идентификатор владельца исходной записи для репостов (JSON-ключ `copy_owner_id`). |
| **CopyPostId** <br> `int?` | Устаревший идентификатор исходной записи для репостов (JSON-ключ `copy_post_id`). |
| **CopyText** <br> `string` | Устаревший текст исходной записи для репостов (JSON-ключ `copy_text`). |
| **CopyDate** <br> `long?` | Устаревшее время публикации исходной записи в формате Unix time для репостов (JSON-ключ `copy_date`). |
| **AuthorName** <br> `string` | Отображаемое имя автора, возвращаемое для записей внутри вложений `wall` (JSON-ключ `author_name`). |
| **AuthorAvatar** <br> `string` | URL аватара автора, возвращаемый для записей внутри вложений `wall` (JSON-ключ `author_avatar`). |
| **Layout** <br> `JObject` | Метаданные сетки расположения вложений, возвращаемые для записей внутри вложений `wall` (JSON-ключ `layout`). |

</div>

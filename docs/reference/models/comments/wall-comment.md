<div class="vk-card">

# Объект WallComment (Комментарий к записи на стене)

Представляет комментарий к записи на стене. Расширяет базовую модель [Comment](/reference/models/comments/comment).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **CanEdit** <br> `bool` | Указывает, может ли текущий пользователь редактировать данный комментарий (`can_edit`). |
| **CanDelete** <br> `bool` | Указывает, может ли текущий пользователь удалить данный комментарий (`can_delete`). |
| **PostId** <br> `int` | Идентификатор записи на стене, к которой относится комментарий (`post_id`). |
| **OwnerId** <br> `int` | Идентификатор владельца стены, на которой размещена запись (`owner_id`). |
| **Thread** <br> [`CommentThread`](/reference/models/comments/comment-thread) | Информация о ветке вложенных ответов на комментарий (`thread`). |
| **Likes** <br> [`LikesInfo`](/reference/models/likes-info) | Информация об отметках «Мне нравится» на комментарии (`likes`). |
| **IsFromPostAuthor** <br> `bool?` | Указывает, оставлен ли комментарий автором записи (`is_from_post_author`). |
| **ReplyToCid** <br> `int?` | Устаревший псевдоним свойства `ReplyToComment` из [Comment](/reference/models/comments/comment), возвращаемый для комментариев на стене (`reply_to_cid`). |
| **ReplyToUid** <br> `int?` | Идентификатор пользователя, на чей комментарий дан ответ (`reply_to_uid`). |

</div>

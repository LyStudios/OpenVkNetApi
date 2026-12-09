<div class="vk-card">

# Объект Comment (Базовая модель комментария)

Базовая модель комментария в OpenVK. Специфичные модели комментариев — [WallComment](/reference/models/comments/wall-comment), [BoardComment](/reference/models/comments/board-comment) и [NoteComment](/reference/models/comments/note-comment) — наследуют её свойства.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор комментария (`id`). |
| **FromId** <br> `int` | Идентификатор пользователя или сообщества, оставившего комментарий (`from_id`). |
| **Date** <br> `long` | Дата публикации комментария в формате Unix-времени (`date`). |
| **Text** <br> `string` | Текст комментария (`text`). |
| **Attachments** <br> `List<Attachment>` | Список вложений [Attachment](/reference/models/attachments/attachment), прикреплённых к комментарию (`attachments`). |
| **ParentsStack** <br> `List<int>` | Стек идентификаторов родительских комментариев для вложенных ответов (`parents_stack`). |
| **ReplyToComment** <br> `int?` | Идентификатор родительского комментария, на который дан ответ (`reply_to_comment`). |
| **LikesCount** <br> `int?` | Количество отметок «Мне нравится» на верхнем уровне объекта, возвращаемое вместе с `UserLikes` и `CanLike` в комментариях обсуждений и фотографий при включённом `need_likes` (`count`). |
| **UserLikes** <br> `bool?` | Указывает, поставил ли текущий пользователь отметку «Мне нравится» данному комментарию (`user_likes`). |
| **CanLike** <br> `bool?` | Указывает, может ли текущий пользователь поставить отметку «Мне нравится» данному комментарию (`can_like`). |

</div>

<div class="vk-card">

# Объект NotificationFeedback (Событие уведомления)

Представляет подробную информацию о событии, вызвавшем уведомление (комментарий, отметка «Мне нравится», запись на стене или профиль инициатора).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Идентификатор целевого объекта события (`id`). |
| **FromId** <br> `int` | Идентификатор пользователя, совершившего действие (`from_id`). |
| **OwnerId** <br> `int?` | Идентификатор владельца записи или комментария (`owner_id`). |
| **ToId** <br> `int?` | Идентификатор владельца целевой стены для уведомлений о записях на стене и упоминаниях (`to_id`). |
| **Text** <br> `string` | Текст, связанный с событием (например, текст комментария или записи) (`text`). |
| **Date** <br> `long` | Дата и время события в формате Unix time (`date`). |
| **Count** <br> `int?` | Количество участников для агрегированных уведомлений (например, `like_post`) (`count`). |
| **Items** <br> `List<NotificationFeedbackItem>` | Список элементов с идентификаторами участников ([NotificationFeedbackItem](/reference/models/notifications/notification-feedback-item)) для агрегированных уведомлений (`items`). |
| **Attachments** <br> `List<Attachment>` | Список вложений ([Attachment](/reference/models/attachments/attachment)) в уведомлениях о записях (`attachments`). |
| **CopyOwnerId** <br> `int?` | Идентификатор владельца оригинальной записи в уведомлениях о репостах (`copy_owner_id`). |
| **CopyPostId** <br> `int?` | Идентификатор оригинальной записи в уведомлениях о репостах (`copy_post_id`). |
| **FirstName** <br> `string` | Имя пользователя, если поле `feedback` представляет профиль инициатора (например, `comment_post`) (`first_name`). |
| **LastName** <br> `string` | Фамилия пользователя, если поле `feedback` представляет профиль инициатора (`last_name`). |
| **Deactivated** <br> `string` | Статус деактивации профиля (`"deleted"`, `"banned"` или `null` для активных пользователей) (`deactivated`). |
| **IsClosed** <br> `bool?` | Признак закрытого профиля инициатора (`is_closed`). |

</div>

<div class="vk-card">

# Объект Notification (Уведомление)

Представляет собой отдельное уведомление в системе OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Date** <br> `long` | Дата и время создания уведомления в формате Unix time (`date`). |
| **Feedback** <br> [`NotificationFeedback`](/reference/models/notifications/notification-feedback) | Информация о событии, вызвавшем уведомление (комментарий, отметка «Мне нравится», профиль инициатора и др.) (`feedback`). |
| **Id** <br> `long` | Уникальный идентификатор уведомления (`id`). |
| **Type** <br> `string` | Тип уведомления (например, `"comment"`, `"like"`, `"friend_accepted"`) (`type`). |
| **Parent** <br> [`NotificationParent`](/reference/models/notifications/notification-parent) | Информация о родительском объекте уведомления (запись, фотография, видео, заметка, обсуждение, сообщество, пользователь и др.) (`parent`). |
| **Reply** <br> `JToken` | Необязательный объект ответа, прикреплённый к уведомлению (`reply`). |

</div>

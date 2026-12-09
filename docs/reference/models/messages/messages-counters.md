<div class="vk-card">

# Объект MessagesCounters (Счетчики сообщений)

Представляет сводные счетчики непрочитанных сообщений, запросов, звонков, архивных чатов и папок, возвращаемые методом `messages.getCounters` и в составе [MessagesDiff](/reference/models/messages/messages-diff).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Messages** <br> `int` | Общее количество непрочитанных сообщений (`messages`). |
| **MessagesUnreadUnmuted** <br> `int` | Количество непрочитанных сообщений в чатах со включенными уведомлениями (`messages_unread_unmuted`). |
| **MessageRequests** <br> `int` | Количество входящих запросов на переписку (`message_requests`). |
| **Important** <br> `int` | Количество непрочитанных важных сообщений (`important`). |
| **Unanswered** <br> `int` | Количество неотвеченных бесед (`unanswered`). |
| **Calls** <br> `int` | Количество пропущенных или непросмотренных звонков (`calls`). |
| **Folders** <br> `List<FolderCounter>` | Список счетчиков по отдельным папкам [FolderCounter](/reference/models/messages/folder-counter) (`messages_folders`). |
| **BusinessNotify** <br> `int` | Количество непрочитанных бизнес-уведомлений (`business_notify`). |
| **BusinessNotifyAll** <br> `int` | Общее количество бизнес-уведомлений (`business_notify_all`). |
| **MessagesArchive** <br> `int` | Общее количество архивных бесед (`messages_archive`). |
| **MessagesArchiveUnread** <br> `int` | Количество непрочитанных архивных бесед (`messages_archive_unread`). |
| **MessagesArchiveUnreadUnmuted** <br> `int` | Количество непрочитанных архивных бесед со включенными уведомлениями (`messages_archive_unread_unmuted`). |
| **MessagesArchiveMentionsCount** <br> `int` | Количество непрочитанных упоминаний в архивных беседах (`messages_archive_mentions_count`). |

</div>

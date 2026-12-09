<div class="vk-card">

# Объект Conversation (Беседа / Диалог)

Представляет собой диалог с пользователем, групповую беседу или чат сообщества, возвращаемый методами `messages.*` OpenVK API.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Peer** <br> [ConversationPeer](/reference/models/messages/conversation-peer) | Информация о собеседнике (пользователе, сообществе или групповой беседе, `peer`). |
| **LastMessageId** <br> `long?` | Идентификатор последнего сообщения в беседе (`last_message_id`). |
| **InRead** <br> `long?` | Идентификатор последнего входящего сообщения, прочитанного текущим пользователем (`in_read`). |
| **OutRead** <br> `long?` | Идентификатор последнего исходящего сообщения, прочитанного собеседником (`out_read`). |
| **SortId** <br> [SortId](/reference/models/messages/sort-id) | Составной идентификатор сортировки бесед (`sort_id`). |
| **LastConversationMessageId** <br> `long?` | Идентификатор последнего сообщения в рамках конкретной беседы (`last_conversation_message_id`). |
| **InReadConversationMessageId** <br> `long?` | Идентификатор последнего прочитанного входящего сообщения в рамках беседы (`in_read_cmid`). |
| **OutReadConversationMessageId** <br> `long?` | Идентификатор последнего прочитанного исходящего сообщения в рамках беседы (`out_read_cmid`). |
| **IsMarkedUnread** <br> `bool` | Помечена ли беседа текущим пользователем вручную как непрочитанная (`is_marked_unread`). |
| **Important** <br> `bool` | Помечена ли беседа как важная (`important`). |
| **CanWrite** <br> [ConversationCanWrite](/reference/models/messages/conversation-can-write) | Информация о возможности текущего пользователя отправлять сообщения в беседу (`can_write`). |
| **Unanswered** <br> `bool` | Помечена ли беседа как неотвеченная (`unanswered`). |
| **PushSettings** <br> [ConversationPushSettings](/reference/models/messages/conversation-push-settings) | Индивидуальные настройки push-уведомлений для беседы (`push_settings`). |
| **ChatSettings** <br> [ChatSettings](/reference/models/messages/chat-settings) | Настройки групповой беседы (`chat_settings`). |
| **UnreadCount** <br> `int?` | Количество непрочитанных сообщений в беседе (`unread_count`). |
| **PinnedMessage** <br> [Message](/reference/models/messages/message) | Закрепленное сообщение в личном диалоге или диалоге с сообществом (`pinned_message`; для групповых бесед см. `ChatSettings.PinnedMessage`). |

</div>

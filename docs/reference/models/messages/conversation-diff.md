<div class="vk-card">

# Объект ConversationDiff (Дельта состояния беседы)

Представляет изменения состояния отдельной беседы внутри объекта [ConversationDiffInfo](/reference/models/messages/conversation-diff-info), возвращаемого методом `messages.getDiff`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **PeerId** <br> `long` | Идентификатор беседы (`peer_id`). |
| **InReadCmid** <br> `long` | Идентификатор последнего прочитанного входящего сообщения в рамках беседы (`in_read_cmid`). |
| **OutReadCmid** <br> `long` | Идентификатор последнего прочитанного исходящего сообщения в рамках беседы (`out_read_cmid`). |
| **UnreadCount** <br> `int` | Количество непрочитанных сообщений (`unread_count`). |
| **SortMajorId** <br> `long` | Старший идентификатор сортировки (`sort_major_id`). |
| **SortMinorId** <br> `long` | Младший идентификатор сортировки (`sort_minor_id`). |
| **NewMsgs** <br> [ConversationDiffNewMessages](/reference/models/messages/conversation-diff-new-messages) | Идентификаторы новых сообщений, появившихся в беседе (`new_msgs`). |

</div>

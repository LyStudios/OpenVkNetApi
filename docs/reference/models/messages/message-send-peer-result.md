<div class="vk-card">

# Объект MessageSendPeerResult (Результат отправки сообщения получателю)

Представляет результат отправки сообщения одному получателю при массовой рассылке методом `messages.send` (с параметром `peer_ids`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **PeerId** <br> `long` | Идентификатор получателя (`peer_id`). |
| **MessageId** <br> `long?` | Идентификатор отправленного сообщения (`message_id`), если доставка прошла успешно. |
| **ConversationMessageId** <br> `long?` | Идентификатор сообщения в рамках беседы (`conversation_message_id`), если доступен. |
| **Error** <br> [MessageSendPeerError](/reference/models/messages/message-send-peer-error) | Объект ошибки для данного получателя (`error`), если отправка не удалась. |

</div>

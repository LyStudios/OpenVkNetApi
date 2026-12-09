<div class="vk-card">

# Объект ConversationDiffInfo (Изменение беседы в Diff)

Содержит сведения об изменении одной беседы в ответе [MessagesDiff](/reference/models/messages/messages-diff) метода `messages.getDiff`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Conversation** <br> [Conversation](/reference/models/messages/conversation) | Актуальные метаданные беседы (`conversation`). |
| **Messages** <br> `List<Message>` | Список последних сообщений [Message](/reference/models/messages/message) в данной беседе (`message`). |
| **ConversationDiff** <br> [ConversationDiff](/reference/models/messages/conversation-diff) | Дельта состояния беседы (`conversation_diff`), возвращаемая методом `messages.getDiff`. |

</div>

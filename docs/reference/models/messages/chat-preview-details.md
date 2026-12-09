<div class="vk-card">

# Объект ChatPreviewDetails (Детали предпросмотра беседы)

Возвращается методом `messages.getChatPreview` и содержит данные предпросмотра беседы вместе со связанными профилями, сообществами и объектами диалогов.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Preview** <br> [ChatPreview](/reference/models/messages/chat-preview) | Основные метаданные беседы для предпросмотра (`preview`). |
| **Profiles** <br> `List<User>` | Расширенные профили пользователей [User](/reference/models/users/user), заполняемые из поля `profiles` (нормализуются даже если сервер вернул числовые идентификаторы). |
| **Groups** <br> `List<Group>` | Расширенная информация о сообществах [Group](/reference/models/groups/group), если была запрошена (`groups`). |
| **Emails** <br> `List<JToken>` | Записи электронных адресов, связанных с предпросмотром (`emails`), если присутствуют. |
| **Conversations** <br> `List<Conversation>` | Связанные объекты бесед [Conversation](/reference/models/messages/conversation), возвращаемые в современных версиях API (`conversations`). |
| **Chats** <br> `List<Chat>` | Связанные объекты бесед в legacy-формате [Chat](/reference/models/messages/chat) (`chats`). |

</div>

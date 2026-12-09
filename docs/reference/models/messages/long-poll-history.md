<div class="vk-card">

# Объект LongPollHistory (История Long Poll)

Представляет ответ метода `messages.getLongPollHistory`, содержащий список событий истории, новые сообщения и связанные сущности с момента последнего запроса.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **History** <br> `List<object>` | Список сырых событий истории от Long Poll сервера (`history`). Точный тип элементов зависит от кода события. |
| **Messages** <br> `Collection<Message>` | [Коллекция](/reference/models/collection) новых сообщений [Message](/reference/models/messages/message), полученных за данный период (`messages`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей [User](/reference/models/users/user), связанных с полученными событиями (`profiles`). |
| **NewPts** <br> `int` | Устаревшее 32-битное представление `PersistentCursor` (не сериализуется в JSON; при переполнении чтение выбрасывает `OverflowException`). |
| **PersistentCursor** <br> `long` | Полное 64-битное значение `new_pts` для следующего запроса истории Long Poll (`new_pts`). |
| **NewTs** <br> `long?` | Актуальное значение `new_ts` для продолжения прослушивания Long Poll (`new_ts`). |
| **Groups** <br> `List<Group>` | Список профилей сообществ [Group](/reference/models/groups/group), связанных с событиями истории (`groups`). |
| **Conversations** <br> `List<Conversation>` | Список бесед [Conversation](/reference/models/messages/conversation), связанных с возвращенными событиями истории (`conversations`, для API версии 5.80 и выше). |
| **Chats** <br> `List<Chat>` | Список объектов бесед в legacy-формате [Chat](/reference/models/messages/chat), связанных с событиями истории (`chats`). |
| **More** <br> `bool?` | Признак того, что на сервере остались дополнительные события истории для постраничной загрузки (`more`, десериализуется из `bool` или `1`/`0`). |

</div>

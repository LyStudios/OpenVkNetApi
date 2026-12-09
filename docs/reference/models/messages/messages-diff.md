<div class="vk-card">

# Объект MessagesDiff (Инкрементальная синхронизация сообщений)

Представляет результат инкрементальной синхронизации сообщений, возвращаемый методом `messages.getDiff`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **ServerTime** <br> `long` | Текущее серверное время в формате Unix timestamp (`server_time`). |
| **ServerVersion** <br> `int` | Текущая версия протокола синхронизации на сервере (`server_version`). |
| **InvalidateAll** <br> `bool` | Признак того, что локальный кэш сообщений необходимо полностью сбросить и пересинхронизировать (`invalidate_all`). |
| **ConversationsInfo** <br> `List<ConversationDiffInfo>` | Список сведений об изменившихся беседах [ConversationDiffInfo](/reference/models/messages/conversation-diff-info) (`conversations_info`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей [User](/reference/models/users/user), связанных с беседами (`profiles`). |
| **Groups** <br> `List<Group>` | Список сообществ [Group](/reference/models/groups/group), связанных с беседами (`groups`). |
| **Counters** <br> [MessagesCounters](/reference/models/messages/messages-counters) | Общие счетчики сообщений и папок (`counters`). |
| **Folders** <br> `Collection<MessageFolder>` | [Коллекция](/reference/models/collection) пользовательских папок сообщений [MessageFolder](/reference/models/messages/message-folder) (`folders`). |
| **Credentials** <br> [LongPollServerInfo](/reference/models/messages/long-poll-server-info) | Учетные данные Long Poll сервера для получения обновлений в реальном времени (`credentials`). |
| **Contacts** <br> `List<JToken>` | Список записей контактов, возвращаемых методом `messages.getDiff` (`contacts`). |
| **ChangedObjects** <br> [MessagesDiffChangedObjects](/reference/models/messages/messages-diff-changed-objects) | Метаданные измененных и удаленных объектов (`changed_objects`). |

</div>

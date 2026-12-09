<div class="vk-card">

# Объект BroadcastGroup (Сообщество, ведущее аудиотрансляцию)

Представляет собой сообщество, в статус которого транслируется аудиозапись. Наследует свойства `Id` и `StatusAudio` от [BroadcastItem](/reference/models/audio/broadcast-item).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Name** <br> `string` | Название сообщества (JSON-ключ `name`). |
| **ScreenName** <br> `string` | Короткое имя (адрес) сообщества (JSON-ключ `screen_name`). |
| **IsClosed** <br> `bool` | Является ли сообщество закрытым / приватным (JSON-ключ `is_closed`). |
| **Type** <br> `string` | Тип сообщества (JSON-ключ `type`, например, `group`, `page`, `event`). |
| **IsMember** <br> `bool?` | Является ли текущий пользователь участником сообщества (JSON-ключ `is_member`). |
| **IsAdmin** <br> `bool?` | Является ли текущий пользователь администратором сообщества (JSON-ключ `is_admin`). |
| **Deactivated** <br> `string` | Статус деактивации сообщества, если оно удалено или заблокировано (JSON-ключ `deactivated`). |
| **CanAccessClosed** <br> `bool` | Имеет ли текущий пользователь доступ к закрытому сообществу (JSON-ключ `can_access_closed`). |
| **IsMeBlocked** <br> `bool?` | Заблокирован ли текущий пользователь в данном сообществе (JSON-ключ `is_me_blocked`). |
| **IsMessagesBlocked** <br> `bool?` | Заблокированы ли сообщения от сообщества (JSON-ключ `is_messages_blocked`). |
| **CanMessage** <br> `bool?` | Может ли текущий пользователь отправить сообщение сообществу (JSON-ключ `can_message`). |

</div>

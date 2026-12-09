<div class="vk-card">

# Объект LongPollServerInfo (Параметры Long Poll сервера)

Содержит данные для подключения к Long Poll серверу для отслеживания событий в реальном времени (возвращается методами `messages.getLongPollServer` и в поле `Credentials` ответа `messages.getDiff`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Key** <br> `string` | Временный секретный ключ сессии Long Poll (`key`). |
| **Server** <br> `string` | URL-адрес сервера Long Poll (`server`, например `https://example.com/nim72`); автоматически подставляет `ServerLp`, если данные получены из `messages.getDiff`. |
| **ServerLp** <br> `string` | URL-адрес сервера Long Poll, возвращаемый в поле `server_lp` учетных данных `messages.getDiff` (при отсутствии использует `Server`). |
| **LpServerUnavailable** <br> `bool?` | Признак временной недоступности Long Poll сервера (`lp_server_unavailable`, возвращается в `messages.getDiff`). |
| **Ts** <br> `long` | Временная метка / номер последнего события (`ts`) для старта прослушивания (соответствует `new_pts` в истории). |
| **Pts** <br> `long?` | Курсор постоянного хранилища событий для запроса истории Long Poll (`pts`). |
| **UnreadCount** <br> `int?` | Количество непрочитанных диалогов, сообщаемое сервером (`unread_count`). |

</div>

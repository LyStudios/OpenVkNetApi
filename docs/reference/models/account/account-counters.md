<div class="vk-card">

# Объект AccountCounters (Счётчики аккаунта)

Представляет собой количество различных непрочитанных уведомлений, сообщений, заявок и приглашений на аккаунте (возвращается методом `account.getCounters`, а расширенные счётчики — также в `execute.getUserInfo`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Friends** <br> `int?` | Количество новых входящих заявок в друзья (`friends`). |
| **Notifications** <br> `int?` | Количество непрочитанных уведомлений (`notifications`). |
| **Messages** <br> `int?` | Количество непрочитанных личных сообщений (`messages`). |
| **Photos** <br> `int?` | Количество уведомлений или отметок на фотографиях (возвращается в `execute.getUserInfo`; `photos`). |
| **Videos** <br> `int?` | Количество уведомлений или отметок на видеозаписях (возвращается в `execute.getUserInfo`; `videos`). |
| **Groups** <br> `int?` | Количество приглашений в сообщества (возвращается в `execute.getUserInfo`; `groups`). |
| **Sdk** <br> `int?` | Количество уведомлений SDK (возвращается в `execute.getUserInfo`; `sdk`). |
| **AppRequests** <br> `int?` | Количество запросов от приложений (возвращается в `execute.getUserInfo`; `app_requests`). |

</div>

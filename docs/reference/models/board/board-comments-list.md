<div class="vk-card">

# Объект BoardCommentsList (Комментарии обсуждения)

Содержит общее количество и список комментариев темы обсуждения, а также профили пользователей и сообществ — авторов комментариев.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Count** <br> `int` | Общее количество комментариев в теме обсуждения (`count`). |
| **Items** <br> `List<BoardComment>` | Список комментариев [BoardComment](/reference/models/comments/board-comment) темы обсуждения (`items`). |
| **Profiles** <br> `List<User>` | Список профилей пользователей [User](/reference/models/users/user) — авторов комментариев (`profiles`). |
| **Groups** <br> `List<Group>` | Список профилей сообществ [Group](/reference/models/groups/group) — авторов комментариев (`groups`). |

</div>

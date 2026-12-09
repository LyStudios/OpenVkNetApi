<div class="vk-card">

# Объект WallGetComment (Результат получения комментария)

Содержит ответ метода `wall.getComment` со списком комментариев, флагами прав доступа и расширенными профилями пользователей и сообществ.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Items** <br> `List<WallComment>` | Список комментариев [WallComment](/reference/models/comments/wall-comment) (`items`). |
| **CanPost** <br> `bool` | Указывает, может ли текущий пользователь оставлять комментарии к этой записи (`can_post`). |
| **ShowReplyButton** <br> `bool` | Указывает, нужно ли отображать кнопку ответа (`show_reply_button`). |
| **GroupsCanPost** <br> `bool` | Указывает, могут ли сообщества оставлять комментарии (`groups_can_post`). |
| **Profiles** <br> `List<ProfileInfo>` | Список профилей пользователей [ProfileInfo](/reference/models/account/profile-info), связанных с комментариями, при запросе с `extended=1` (`profiles`). |
| **Groups** <br> `List<Group>` | Список профилей сообществ [Group](/reference/models/groups/group), связанных с комментариями, при запросе с `extended=1` (`groups`). |

</div>

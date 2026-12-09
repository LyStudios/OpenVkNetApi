<div class="vk-card">

# Объект WallGetComments (Результат получения списка комментариев)

Содержит ответ метода `wall.getComments` со списком комментариев к записи на стене, счётчиками, правами доступа и расширенными профилями.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Count** <br> `int` | Общее количество комментариев к записи (`count`). |
| **Items** <br> `List<WallComment>` | Список комментариев [WallComment](/reference/models/comments/wall-comment) (`items`). |
| **CurrentLevelCount** <br> `int` | Количество комментариев на текущем уровне вложенности (`current_level_count`). |
| **CanPost** <br> `bool` | Указывает, может ли текущий пользователь оставлять комментарии к этой записи (`can_post`). |
| **ShowReplyButton** <br> `bool` | Указывает, нужно ли отображать кнопку ответа (`show_reply_button`). |
| **GroupsCanPost** <br> `bool` | Указывает, могут ли сообщества оставлять комментарии (`groups_can_post`). |
| **Profiles** <br> `List<ProfileInfo>` | Список профилей пользователей [ProfileInfo](/reference/models/account/profile-info), связанных с комментариями, при запросе с `extended=1` (`profiles`). |
| **Groups** <br> `List<Group>` | Список профилей сообществ [Group](/reference/models/groups/group), связанных с комментариями, при запросе с `extended=1` (`groups`). |

</div>

<div class="vk-card">

# Объект ExecuteNewsfeedData (Данные новостной ленты)

Описывает блок новостной ленты в составе ответа метода `execute.getUserInfo`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **FeedType** <br> `string` | Тип ленты (например, `"top"`) (`feed_type`). |
| **RefreshTimeoutRecent** <br> `int` | Таймаут обновления свежих новостей в миллисекундах (`refresh_timeout_recent`). |
| **RefreshTimeoutTop** <br> `int` | Таймаут обновления топовых новостей в миллисекундах (`refresh_timeout_top`). |
| **RefreshTimeoutRecommended** <br> `int` | Таймаут обновления рекомендованных новостей в миллисекундах (`refresh_timeout_recommended`). |
| **Items** <br> `List<Post>` | Список записей новостной ленты ([Post](/reference/models/post)) (`items`). |
| **Profiles** <br> `List<User>` | Профили пользователей ([User](/reference/models/users/user)), упоминаемых в записях ленты (`profiles`). |
| **Groups** <br> `List<Group>` | Сообщества ([Group](/reference/models/groups/group)), упоминаемые в записях ленты (`groups`). |
| **Lists** <br> `List<JToken>` | Пользовательские списки новостной ленты, возвращаемые в `execute.getUserInfo` (`lists`). |
| **Sections** <br> `List<JToken>` | Включённые разделы новостной ленты, возвращаемые в `execute.getUserInfo` (`sections`). |

</div>

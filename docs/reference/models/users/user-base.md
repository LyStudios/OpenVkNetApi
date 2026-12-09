<div class="vk-card">

# Объект UserBase (Базовая информация о пользователе)

Содержит минимальный набор полей для идентификации пользователя (ID, имя, фамилия и вычисляемое полное имя). Является базовым классом для [UserCommon](/reference/models/users/user-common), [User](/reference/models/users/user) и [ProfileInfo](/reference/models/account/profile-info).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `long` | Уникальный числовой идентификатор пользователя (`id`; также принимает устаревшие поля `uid` и `user_id` при десериализации). |
| **FirstName** <br> `string` | Имя пользователя (`first_name`). |
| **LastName** <br> `string` | Фамилия пользователя (`last_name`). |
| **Name** <br> `string` | Вычисляемое отображаемое имя (`FirstName + " " + LastName` с удалением крайних пробелов; помечено `[JsonIgnore]`). |

</div>

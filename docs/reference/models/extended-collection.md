<div class="vk-card">

# Объект ExtendedCollection (Расширенная коллекция)

Обобщённая коллекция элементов `ExtendedCollection<T>`, содержащая дополнительные списки профилей пользователей и сообществ, а также курсор пагинации. Наследует свойства `Count` и `Items` от [Collection](/reference/models/collection).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Profiles** <br> `List<User>` | Профили пользователей ([User](/reference/models/users/user)), связанных с элементами коллекции (JSON-ключ `profiles`). |
| **Groups** <br> `List<Group>` | Профили сообществ ([Group](/reference/models/groups/group)), связанных с элементами коллекции (JSON-ключ `groups`). |
| **NextFrom** <br> `string` | Курсор / начальная точка для получения следующей страницы результатов, если применимо (JSON-ключ `next_from`). |

</div>

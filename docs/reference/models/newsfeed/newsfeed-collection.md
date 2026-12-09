<div class="vk-card">

# Объект NewsfeedCollection (Коллекция новостной ленты)

Специализированная расширенная коллекция `NewsfeedCollection<T>` для результатов новостной ленты, поддерживающая курсоры пагинации `next_from`, `new_from` и `new_offset`. Наследует свойства `Profiles`, `Groups` и `NextFrom` от [ExtendedCollection](/reference/models/extended-collection), а также `Count` и `Items` от [Collection](/reference/models/collection).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **NewFrom** <br> `string` | Дополнительный курсор пагинации, возвращаемый методами `newsfeed.search` и `newsfeed.getComments` (JSON-ключ `new_from`). |
| **NewOffset** <br> `int?` | Числовое смещение пагинации, возвращаемое методом `newsfeed.search` и устаревшими ответами новостной ленты (JSON-ключ `new_offset`). |

</div>

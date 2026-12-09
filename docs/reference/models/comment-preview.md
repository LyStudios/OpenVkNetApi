<div class="vk-card">

# Объект CommentPreview (Предпросмотр комментария)

Представляет собой компактную запись комментария внутри свойства `List` объекта [CommentsInfo](/reference/models/comments-info), возвращаемого методом `newsfeed.getComments`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Идентификатор комментария (JSON-ключ `id`). |
| **Uid** <br> `int` | Идентификатор автора комментария (JSON-ключ `uid`). |
| **Text** <br> `string` | Текст комментария (JSON-ключ `text`). |
| **Date** <br> `long` | Время публикации комментария в формате Unix time (JSON-ключ `date`). |

</div>

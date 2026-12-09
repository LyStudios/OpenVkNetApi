<div class="vk-card">

# Объект BoardTopics (Список тем обсуждений)

Представляет собой коллекцию тем обсуждений в сообществе с дополнительными метаданными. Наследует свойства `ExtendedCollection<BoardTopic>` ([ExtendedCollection](/reference/models/extended-collection) и [Collection](/reference/models/collection)): `Count`, `Items` (`List<BoardTopic>`), `Profiles`, `Groups` и `NextFrom`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **CanAddTopics** <br> `bool?` | Указывает, может ли текущий пользователь создавать новые темы в данном сообществе (`can_add_topics`). |
| **DefaultOrder** <br> `int?` | Порядок сортировки тем по умолчанию, возвращаемый OpenVK (`default_order`). |
| **Topics** <br> `List<BoardTopic>` | Устаревший псевдоним поля `items` со списком тем [BoardTopic](/reference/models/board/board-topic), возвращаемый методом `board.getTopics` (`topics`). |

</div>

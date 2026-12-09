<div class="vk-card">

# Объект PostSource (Способ размещения записи)

Содержит информацию о том, каким способом и с какой платформы была опубликована запись на стене ([Post](/reference/models/post)).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Type** <br> `string` | Тип источника публикации (JSON-ключ `type`, например, `vk`, `widget`, `api`, `rss`, `sms`). |
| **Platform** <br> `string` | Платформа, с которой была отправлена запись (JSON-ключ `platform`, например, `android`, `iphone`, `wphone`). |
| **Data** <br> `string` | Дополнительное описание действия или контекста (JSON-ключ `data`, например, `profile_photo`, `profile_activity`). |
| **Url** <br> `string` | URL-адрес, связанный с источником (JSON-ключ `url`). |

</div>

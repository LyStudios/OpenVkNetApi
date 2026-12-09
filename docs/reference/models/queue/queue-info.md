<div class="vk-card">

# Объект QueueInfo (Информация об очереди)

Представляет состояние подписки на отдельную очередь событий реального времени.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **QueueId** <br> `string` | Строковый идентификатор очереди (`queue_id`). |
| **Id** <br> `string` | Альтернативный идентификатор очереди (`id`). |
| **BaseUrl** <br> `string` | Базовый URL брокера очередей (`base_url`). |
| **Name** <br> `string` | Название очереди (`name`). |
| **Key** <br> `string` | Секретный ключ доступа к очереди (`key`). |
| **Ts** <br> `string` | Строковая временная метка для опроса очереди (`ts`). |
| **Timestamp** <br> `long` | Числовая временная метка (`timestamp`). |
| **Wait** <br> `int` | Таймаут ожидания событий в секундах (`wait`). |
| **Events** <br> `List<QueueEvent>` | Начальный список ожидающих событий ([QueueEvent](/reference/models/queue/queue-event)) (`events`). |

</div>

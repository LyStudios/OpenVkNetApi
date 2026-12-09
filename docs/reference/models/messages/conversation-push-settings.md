<div class="vk-card">

# Объект ConversationPushSettings (Настройки Push диалога)

Определяет индивидуальные параметры push-уведомлений для конкретного диалога или беседы.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **DisabledUntil** <br> `long` | Время в формате Unix timestamp, до которого уведомления отключены (`disabled_until`; `-1` — отключены навсегда). |
| **DisabledForever** <br> `bool` | Отключены ли уведомления бессрочно (`disabled_forever`). |
| **NoSound** <br> `bool` | Отключен ли звук уведомлений (`no_sound`). |
| **Sound** <br> `bool?` | Включен ли звук уведомлений (`sound`, десериализуется из `bool` или `1`/`0`). |

</div>

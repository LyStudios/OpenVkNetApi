<div class="vk-card">

# Объект StickerAttachment (Вложение: стикер)

Представляет собой вложение типа `sticker` в сообщении, записи или комментарии. Наследует свойство `Type` (по умолчанию `"sticker"`) от [Attachment](/reference/models/attachments/attachment).

Также предоставляет вспомогательные методы `GetImageUrl(int preferredSize = 256)` и `GetResolvedImageUrl(string instanceBaseUrl = null, int preferredSize = 256)` для получения URL изображения стикера подходящего размера.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Sticker** <br> [Sticker](/reference/models/stickers/sticker) | Прикреплённый объект стикера (десериализуется из JSON-ключа `sticker`). |
| **StickerId** <br> `int` | Вычисляемый идентификатор стикера (`Sticker?.EffectiveId ?? 0`, только для чтения). |

</div>

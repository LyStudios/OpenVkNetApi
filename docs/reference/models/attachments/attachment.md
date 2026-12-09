<div class="vk-card">

# Объект Attachment (Базовое вложение)

Абстрактный базовый класс для всех типов вложений в записях на стене, комментариях и сообщениях OpenVK.

Полиморфная сериализация и десериализация выполняется конвертером `AttachmentJsonConverter` по значению поля `type`. В зависимости от типа создаётся один из конкретных наследников:
- [PhotoAttachment](/reference/models/attachments/photo-attachment) (`photo`)
- [VideoAttachment](/reference/models/attachments/video-attachment) (`video`)
- [AudioAttachment](/reference/models/attachments/audio-attachment) (`audio`)
- [DocumentAttachment](/reference/models/attachments/document-attachment) (`doc`)
- [PollAttachment](/reference/models/attachments/poll-attachment) (`poll`)
- [NoteAttachment](/reference/models/attachments/note-attachment) (`note`)
- [StickerAttachment](/reference/models/attachments/sticker-attachment) (`sticker`)
- [WallAttachment](/reference/models/attachments/wall-attachment) (`wall`)
- [GiftAttachment](/reference/models/attachments/gift-attachment) (`gift`)
- [UnknownAttachment](/reference/models/attachments/unknown-attachment) (прочие неподдерживаемые типы)

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Type** <br> `string` | Строковый тип вложения (JSON-ключ `type`, например, `photo`, `audio`, `video`, `doc`, `poll`, `note`, `sticker`, `wall`, `gift`). |

</div>

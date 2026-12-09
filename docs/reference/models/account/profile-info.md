<div class="vk-card">

# Объект ProfileInfo (Информация профиля)

Содержит подробную информацию о профиле авторизованного пользователя, возвращаемую методом `account.getProfileInfo` (а также используемую для профилей в ответах методов стены). Наследует свойства [UserCommon](/reference/models/users/user-common) и [UserBase](/reference/models/users/user-base).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **IsServiceAccount** <br> `bool?` | Указывает, является ли аккаунт сервисным/техническим (`is_service_account`). |
| **IsVerified** <br> `bool?` | Указывает, верифицирован ли профиль (`is_verified`). |
| **Verified** <br> `bool?` | Указывает, верифицирован ли профиль (заполняется при возврате в списках профилей стены; `verified`). |
| **VerificationStatus** <br> `string` | Строковый статус или сообщение верификации профиля (`verification_status`). |
| **CanCreateStickers** <br> `bool?` | Указывает, может ли текущий пользователь создавать пользовательские наборы стикеров (`can_create_stickers`). |
| **MaidenName** <br> `string` | Девичья фамилия пользователя (`maiden_name`). |
| **HomeTown** <br> `string` | Родной город пользователя (`home_town`). |
| **Country** <br> [`Country`](/reference/models/users/country) | Объект страны пользователя (`country`). |
| **City** <br> [`City`](/reference/models/users/city) | Объект города пользователя (`city`). |
| **Phone** <br> `string` | Номер телефона пользователя (`phone`). |
| **Relation** <br> `int?` | Числовой код семейного положения пользователя (`relation`). |
| **RelationPartner** <br> [`User`](/reference/models/users/user) | Профиль партнёра по семейному положению, если указан (`relation_partner`). |
| **NameRequest** <br> [`AccountNameRequest`](/reference/models/account/account-name-request) | Текущая заявка на смену имени/фамилии, если имеется (`name_request`). |
| **IsClosed** <br> `bool?` | Указывает, закрыт ли профиль (заполняется при возврате в списках профилей стены; `is_closed`). |
| **CanAccessClosed** <br> `bool?` | Указывает, может ли текущий пользователь просматривать закрытый профиль (`can_access_closed`). |
| **Deactivated** <br> `string` | Причина деактивации аккаунта (например, `"deleted"`, `"banned"`) или `null` для активных аккаунтов (`deactivated`). Использует `DeactivatedConverter`: `false` преобразуется в `null`, `true` — в `"deactivated"`, а строка сохраняется как есть. |
| **Online** <br> `bool?` | Указывает, находится ли пользователь в сети в данный момент (`online`). |
| **OnlineMobile** <br> `int?` | Признак того, что пользователь находится в сети с мобильного устройства (`online_mobile`). |
| **PhotoBase** <br> `string` | Базовый URL фотографии профиля, возвращаемый OpenVK (`photo_base`). |
| **AudioStatus** <br> [`Audio.Audio`](/reference/models/audio/audio) | Аудиозапись, установленная в статус пользователя (`audio_status`). |

</div>

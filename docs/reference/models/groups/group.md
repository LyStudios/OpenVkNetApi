<div class="vk-card">

# Объект Group (Сообщество)

Представляет собой полный профиль сообщества (группы, публичной страницы или мероприятия) в OpenVK. Наследует свойства [GroupBase](/reference/models/groups/group-base) (`Id`, `Name`, `ScreenName`, `IsClosed`, `CanAccessClosed`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Type** <br> `string` | Тип сообщества (например, `"group"` — группа, `"page"` — публичная страница, `"event"` — мероприятие; `type`). |
| **IsMember** <br> `bool?` | Указывает, является ли текущий пользователь участником сообщества (`is_member`). |
| **IsAdmin** <br> `bool?` | Указывает, является ли текущий пользователь администратором сообщества (`is_admin`). |
| **Deactivated** <br> `string` | Причина деактивации сообщества (например, `"deleted"`, `"banned"`) или `null` для активных сообществ (`deactivated`). Использует `DeactivatedConverter`: значение `false` от OpenVK преобразуется в `null`, `true` — в `"deactivated"`, а строковое значение сохраняется без изменений. |
| **IsMeBlocked** <br> `bool?` | Указывает, заблокирован ли текущий пользователь в данном сообществе (`is_me_blocked`). |
| **IsMessagesBlocked** <br> `bool?` | Указывает, заблокированы ли сообщения от этого сообщества (`is_messages_blocked`). |
| **CanMessage** <br> `bool?` | Указывает, может ли текущий пользователь отправлять сообщения в сообщество (`can_message`). |
| **MemberStatus** <br> `int?` | Статус участия текущего пользователя в сообществе при запросе данного поля (`member_status`). |
| **Verified** <br> `bool?` | Указывает, подтверждено ли сообщество галочкой верификации (`verified`). |
| **HasPhoto** <br> `bool?` | Указывает, установлена ли у сообщества главная фотография (`has_photo`). |
| **Photo50** <br> `string` | URL квадратной фотографии сообщества размером 50x50 пикселей (`photo_50`). |
| **Photo100** <br> `string` | URL квадратной фотографии сообщества размером 100x100 пикселей (`photo_100`). |
| **Photo200** <br> `string` | URL квадратной фотографии сообщества размером 200x200 пикселей (`photo_200`). |
| **MembersCount** <br> `int?` | Количество участников сообщества (`members_count`). |
| **Site** <br> `string` | Адрес веб-сайта сообщества (`site`). |
| **Description** <br> `string` | Текст описания сообщества (`description`). |
| **Contacts** <br> `List<Contact>` | Список контактных лиц [Contact](/reference/models/groups/contact) сообщества (`contacts`). |
| **CanPost** <br> `bool?` | Указывает, может ли текущий пользователь публиковать записи на стене сообщества (`can_post`). |
| **RealId** <br> `int?` | Реальный отрицательный идентификатор сообщества (`real_id`). |
| **Background** <br> `List<string>` | Список URL фоновых изображений сообщества (особенность OpenVK; `background`). |
| **CanSuggest** <br> `bool?` | Указывает, может ли пользователь предлагать записи в сообществе (`can_suggest`). |
| **StartDate** <br> `long?` | Дата начала мероприятия в формате Unix-времени (`start_date`). |
| **SuggestedCount** <br> `int?` | Количество предложенных записей в сообществе (`suggested_count`). |
| **UserId** <br> `long?` | Идентификатор владельца (создателя) сообщества (`user_id`). |
| **Photo200Orig** <br> `string` | URL оригинальной фотографии сообщества шириной 200 пикселей (`photo_200_orig`). |
| **Photo400Orig** <br> `string` | URL оригинальной фотографии сообщества шириной 400 пикселей (`photo_400_orig`). |
| **PhotoMax** <br> `string` | URL фотографии сообщества максимального размера (`photo_max`). |
| **Photo** <br> `string` | Устаревший псевдоним поля `Photo50`, возвращаемый OpenVK (`photo`). |
| **PhotoMedium** <br> `string` | Устаревший псевдоним поля `Photo100`, возвращаемый OpenVK (`photo_medium`). |
| **PhotoBig** <br> `string` | Устаревший псевдоним поля `Photo200`, возвращаемый OpenVK (`photo_big`). |
| **PhotoId** <br> `string` | Идентификатор главной фотографии сообщества (`photo_id`). |
| **PhotoPid** <br> `string` | Идентификатор фотографии с ключом доступа, возвращаемый OpenVK (`photo_pid`). |
| **WikiPage** <br> `string` | Название главной вики-страницы сообщества (`wiki_page`). |
| **Status** <br> `string` | Текстовый статус сообщества (`status`). |
| **City** <br> `int?` | Числовой идентификатор города, связанного с сообществом (`city`). |
| **Country** <br> `int?` | Числовой идентификатор страны, связанной с сообществом (`country`). |
| **Counters** <br> [`GroupCounters`](/reference/models/groups/group-counters) | Счётчики разделов сообщества при запросе с `fields=counters` (`counters`). |
| **FinishDate** <br> `long?` | Дата окончания мероприятия в формате Unix-времени (или `0`; `finish_date`). |

</div>

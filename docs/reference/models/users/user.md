<div class="vk-card">

# Объект User (Пользователь)

Представляет собой полный профиль пользователя в OpenVK. Наследует все свойства [UserCommon](/reference/models/users/user-common) и [UserBase](/reference/models/users/user-base) (включая `Id`, `FirstName`, `LastName`, `Name`, `Nickname`, `ScreenName`, `Sex`, `Bdate`, `Status`, падежные формы имени и базовые URL фотографий профиля).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **IsClosed** <br> `bool?` | Указывает, закрыт ли профиль пользователя настройками приватности (`is_closed`). |
| **CanAccessClosed** <br> `bool?` | Указывает, может ли текущий пользователь просматривать закрытый профиль (`can_access_closed`). |
| **Deactivated** <br> `string` | Причина деактивации аккаунта (например, `"deleted"`, `"banned"`) или `null` для активных пользователей (`deactivated`). Использует `DeactivatedConverter`: значение `false` от OpenVK преобразуется в `null`, `true` — в `"deactivated"`, а строковое значение сохраняется без изменений. |
| **BanReason** <br> `string` | Причина блокировки аккаунта, если `Deactivated` имеет значение `"banned"` (`ban_reason`). |
| **Online** <br> `bool?` | Указывает, находится ли пользователь в сети в данный момент (`online`). |
| **OnlineMobile** <br> `int?` | Признак того, что пользователь находится в сети с мобильного устройства (`1`, если да; `online_mobile`). |
| **Verified** <br> `bool?` | Указывает, подтверждён ли профиль галочкой верификации (`verified`). |
| **HasPhoto** <br> `bool?` | Указывает, установлена ли у пользователя фотография профиля (`has_photo`). |
| **City** <br> [`City`](/reference/models/users/city) | Город, указанный в профиле пользователя (`city`). |
| **Country** <br> [`Country`](/reference/models/users/country) | Страна, указанная в профиле пользователя (`country`). |
| **About** <br> `string` | Содержимое раздела «О себе» в профиле пользователя (`about`). |
| **Interests** <br> `string` | Интересы пользователя (`interests`). |
| **Music** <br> `string` | Любимая музыка пользователя (`music`). |
| **Movies** <br> `string` | Любимые фильмы пользователя (`movies`). |
| **Tv** <br> `string` | Любимые телешоу пользователя (`tv`). |
| **Books** <br> `string` | Любимые книги пользователя (`books`). |
| **Quotes** <br> `string` | Любимые цитаты пользователя (`quotes`). |
| **Games** <br> `string` | Любимые игры пользователя (`games`). |
| **Telegram** <br> `string` | Имя пользователя (username) в Telegram (`telegram`). |
| **Email** <br> `string` | Адрес электронной почты пользователя (`email`). |
| **Rating** <br> `int?` | Рейтинг пользователя (`rating`). |
| **FriendStatus** <br> `int?` | Статус дружбы с текущим пользователем (`friend_status`). |
| **LastSeen** <br> [`LastSeen`](/reference/models/users/last-seen) | Информация о времени последнего посещения и платформе (`last_seen`). |
| **Counters** <br> [`Counters`](/reference/models/users/counters) | Счётчики различных объектов профиля пользователя (`counters`). |
| **Photo200Orig** <br> `string` | URL оригинальной фотографии профиля шириной 200 пикселей (`photo_200_orig`). |
| **Photo400Orig** <br> `string` | URL оригинальной фотографии профиля шириной 400 пикселей (`photo_400_orig`). |
| **PhotoMax** <br> `string` | URL квадратной фотографии профиля максимального размера (`photo_max`). |
| **PhotoMaxOrig** <br> `string` | URL оригинальной фотографии профиля максимального размера (`photo_max_orig`). |
| **Background** <br> `List<string>` | Список URL фоновых изображений профиля пользователя в OpenVK (`background`). |
| **CustomFields** <br> `List<CustomField>` | Список дополнительных настраиваемых полей [CustomField](/reference/models/users/custom-field) в профиле пользователя (`custom_fields`). |
| **Guid** <br> `string` | Глобальный уникальный идентификатор (GUID) пользователя (`guid`). |
| **RegDate** <br> `long?` | Дата регистрации пользователя в формате Unix-времени (`reg_date`). |
| **IsDead** <br> `bool?` | Указывает, деактивирован или удалён ли аккаунт пользователя (`is_dead`). |
| **Blacklisted** <br> `bool?` | Указывает, находится ли текущий пользователь в чёрном списке у данного пользователя (`blacklisted`). |
| **BlacklistedByMe** <br> `bool?` | Указывает, добавлен ли данный пользователь в чёрный список текущим пользователем (`blacklisted_by_me`). |
| **RealId** <br> `long?` | Положительный числовой идентификатор пользователя в OpenVK (`real_id`). |
| **Follower** <br> `bool?` | Указывает, является ли пользователь подписчиком текущего пользователя (`follower`). |
| **PhotoId** <br> `string` | Идентификатор главной фотографии профиля (`photo_id`). |
| **PhotoPid** <br> `string` | Идентификатор фотографии с ключом доступа, возвращаемый OpenVK при запросе `photo_id` (`photo_pid`). |
| **PhotoBase** <br> `string` | Базовый URL фотографии профиля, возвращаемый OpenVK (`photo_base`). |
| **Relation** <br> `int?` | Числовой код семейного положения пользователя (`relation`). |
| **RelationPartnerId** <br> `long?` | Идентификатор партнёра по семейному положению, если указан (`relation_partner_id`). |
| **RelationPartnerFirstName** <br> `string` | Имя партнёра по семейному положению, если указано (`relation_partner_first_name`). |
| **RelationPartnerLastName** <br> `string` | Фамилия партнёра по семейному положению, если указана (`relation_partner_last_name`). |
| **MobilePhone** <br> `string` | Номер мобильного телефона пользователя при запросе поля `contacts` (`mobile_phone`). |
| **HomePhone** <br> `string` | Номер домашнего телефона пользователя при запросе поля `contacts` (`home_phone`). |
| **UniversityName** <br> `string` | Название университета при запросе поля `education` (`university_name`). |
| **Graduation** <br> `string` | Год окончания учебного заведения (строкой) при запросе поля `education` (`graduation`). |
| **HomeTown** <br> `string` | Родной город пользователя при запросе поля `home_town` (`home_town`). |
| **CanWritePrivateMessage** <br> `bool?` | Указывает, может ли текущий пользователь отправить личное сообщение данному пользователю (`can_write_private_message`). |
| **CanInvite** <br> `bool?` | Указывает, может ли текущий пользователь приглашать данного пользователя (`can_invite`). |
| **CanPost** <br> `bool?` | Указывает, может ли текущий пользователь оставлять записи на стене данного пользователя (`can_post`). |
| **CanSeeAllPosts** <br> `bool?` | Указывает, может ли текущий пользователь видеть чужие записи на стене данного пользователя (`can_see_all_posts`). |
| **CanSeeAudio** <br> `bool?` | Указывает, может ли текущий пользователь просматривать аудиозаписи данного пользователя (`can_see_audio`). |
| **CanSendFriendRequest** <br> `bool?` | Указывает, может ли текущий пользователь отправить заявку в друзья данному пользователю (`can_send_friend_request`). |
| **IsFriend** <br> `bool?` | Указывает, является ли данный пользователь другом текущего пользователя (`is_friend`). |
| **Phone** <br> `string` | Номер телефона, возвращаемый в профилях метода `auth.getExchangeTokensInfo` (`phone`). |
| **IsBanned** <br> `bool?` | Указывает, заблокирован ли аккаунт (возвращается в `auth.getExchangeTokensInfo`; `is_banned`). |
| **IsBannedForever** <br> `bool?` | Указывает, заблокирован ли аккаунт навсегда (возвращается в `auth.getExchangeTokensInfo`; `is_banned_forever`). |
| **IsCelebrity** <br> `bool?` | Указывает, помечен ли аккаунт как страница знаменитости (возвращается в `auth.getExchangeTokensInfo`; `is_celebrity`). |
| **IsDeactivated** <br> `bool?` | Указывает, деактивирован ли аккаунт (возвращается в `auth.getExchangeTokensInfo`; `is_deactivated`). |
| **IsVerified** <br> `bool?` | Указывает, верифицирован ли аккаунт (возвращается в `auth.getExchangeTokensInfo`; `is_verified`). |
| **AccountSecurityLevel** <br> `int?` | Уровень безопасности аккаунта (возвращается в `auth.getExchangeTokensInfo`; `account_security_level`). |
| **AgeGroup** <br> `int?` | Индикатор возрастной группы аккаунта (возвращается в `auth.getExchangeTokensInfo`; `age_group`). |
| **Model** <br> `string` | Строковый тип модели сущности (например, `"user"`; `model`). |

</div>

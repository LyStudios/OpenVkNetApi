<div class="vk-card">

# Объект UserCommon (Общая информация о пользователе)

Представляет собой общую информацию о профиле пользователя, включая базовые аватары и склонения имени по падежам. Наследует свойства [UserBase](/reference/models/users/user-base) (`Id`, `FirstName`, `LastName`, `Name`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Nickname** <br> `string` | Никнейм (отчество) пользователя (`nickname`). |
| **ScreenName** <br> `string` | Короткое имя (буквенный псевдоним) страницы (например, `id1` или `username`; `screen_name`). |
| **Sex** <br> `int?` | Пол пользователя (`1` — женский, `2` — мужской, `0` — не указан; `sex`). |
| **Bdate** <br> `string` | Дата рождения (например, в формате `D.M.YYYY` или `D.M`; `bdate`). |
| **BdateVisibility** <br> `int?` | Настройка видимости даты рождения в профиле (`bdate_visibility`). |
| **Status** <br> `string` | Текстовый статус профиля (`status`). |
| **Photo200** <br> `string` | URL квадратной фотографии профиля размером 200x200 пикселей (`photo_200`). |
| **Photo50** <br> `string` | URL квадратной фотографии профиля размером 50x50 пикселей (`photo_50`). |
| **Photo100** <br> `string` | URL квадратной фотографии профиля размером 100x100 пикселей (`photo_100`). |
| **Photo** <br> `string` | URL основной фотографии профиля (`photo`). |
| **PhotoRec** <br> `string` | Устаревший псевдоним поля `Photo50`, возвращаемый OpenVK (`photo_rec`). |
| **PhotoMedium** <br> `string` | Устаревший псевдоним поля `Photo100`, возвращаемый OpenVK (`photo_medium`). |
| **PhotoMediumRec** <br> `string` | URL фотографии профиля среднего размера (`photo_medium_rec`). |
| **PhotoBig** <br> `string` | Устаревший псевдоним поля `Photo200`, возвращаемый OpenVK (`photo_big`). |
| **FirstNameNom** <br> `string` | Имя пользователя в именительном падеже (`first_name_nom`). |
| **LastNameNom** <br> `string` | Фамилия пользователя в именительном падеже (`last_name_nom`). |
| **FirstNameGen** <br> `string` | Имя пользователя в родительном падеже (`first_name_gen`). |
| **LastNameGen** <br> `string` | Фамилия пользователя в родительном падеже (`last_name_gen`). |
| **FirstNameDat** <br> `string` | Имя пользователя в дательном падеже (`first_name_dat`). |
| **LastNameDat** <br> `string` | Фамилия пользователя в дательном падеже (`last_name_dat`). |
| **FirstNameAcc** <br> `string` | Имя пользователя в винительном падеже (`first_name_acc`). |
| **LastNameAcc** <br> `string` | Фамилия пользователя в винительном падеже (`last_name_acc`). |
| **FirstNameIns** <br> `string` | Имя пользователя в творительном падеже (`first_name_ins`). |
| **LastNameIns** <br> `string` | Фамилия пользователя в творительном падеже (`last_name_ins`). |
| **FirstNameAbl** <br> `string` | Имя пользователя в предложном падеже (`first_name_abl`). |
| **LastNameAbl** <br> `string` | Фамилия пользователя в предложном падеже (`last_name_abl`). |
| **StatusAudio** <br> [`Audio.Audio`](/reference/models/audio/audio) | Аудиозапись, транслируемая в статус профиля (`status_audio`). |

</div>

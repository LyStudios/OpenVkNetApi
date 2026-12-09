<div class="vk-card">

# Объект AccountInfo (Настройки аккаунта)

Содержит сведения о настройках и параметрах аккаунта текущего пользователя, возвращаемые методом `account.getInfo` (и расширенно в `execute.getUserInfo`).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **TwoFaRequired** <br> `int` | Указывает, требуется ли двухфакторная аутентификация для аккаунта (`2fa_required`). |
| **Country** <br> `string` | Код страны пользователя (`country`). |
| **EuUser** <br> `bool` | Указывает, находится ли пользователь на территории Европейского союза (`eu_user`). |
| **HttpsRequired** <br> `int` | Указывает, требуется ли использование HTTPS для запросов к API (`https_required`). |
| **Intro** <br> `int` | Флаг прохождения вводного обучения / знакомства с интерфейсом (`intro`). |
| **CommunityComments** <br> `bool` | Флаг поддержки комментариев от имени сообществ (`community_comments`). |
| **IsLiveStreamingEnabled** <br> `bool` | Указывает, включена ли функция прямых трансляций (`is_live_streaming_enabled`). |
| **IsNewLiveStreamingEnabled** <br> `bool` | Указывает, включены ли новые возможности прямых трансляций (`is_new_live_streaming_enabled`). |
| **Lang** <br> `int` | Числовой идентификатор языка интерфейса пользователя (`lang`). |
| **NoWallReplies** <br> `int` | Флаг отключения комментариев к записям на стене пользователя (`no_wall_replies`). |
| **OwnPostsDefault** <br> `int` | Флаг отображения по умолчанию только собственных записей на стене (`own_posts_default`). |
| **MusicAvailable** <br> `bool?` | Указывает, доступен ли раздел музыки для данного аккаунта на инстансе OpenVK (`music_available`). |
| **Phone** <br> `string` | Строка с номером телефона, возвращаемая методом `account.getInfo` (`phone`). |
| **LinkRedirects** <br> `string` | Строковые данные параметров перенаправления ссылок, возвращаемые `account.getInfo` (`link_redirects`). |
| **SupportUrl** <br> `string` | URL службы поддержки (возвращается в `execute.getUserInfo`; `support_url`). |
| **MoneyP2pParams** <br> `JObject` | Параметры P2P-денежных переводов (возвращается в `execute.getUserInfo`; `money_p2p_params`). |
| **AudioAds** <br> `JObject` | Параметры и лимиты аудиорекламы (возвращается в `execute.getUserInfo`; `audio_ads`). |
| **ProfilerSettings** <br> `JObject` | Настройки клиентского профилировщика (возвращается в `execute.getUserInfo`; `profiler_settings`). |

</div>

<div class="vk-card">

# Объект ExecuteUserInfo (Агрегированные данные пользователя)

Описывает агрегированный ответ метода `execute.getUserInfo`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Profile** <br> [`User`](/reference/models/users/user) | Полная информация о профиле текущего пользователя (`profile`). |
| **Info** <br> [`AccountInfo`](/reference/models/account/account-info) | Общая информация и настройки аккаунта (`info`). |
| **Counters** <br> [`AccountCounters`](/reference/models/account/account-counters) | Счётчики пользователя (друзья, сообщения, уведомления и др.) (`counters`). |
| **Newsfeed** <br> [`ExecuteNewsfeedData`](/reference/models/execute/execute-newsfeed-data) | Начальные данные и таймауты новостной ленты (`newsfeed`). |
| **Time** <br> `long` | Текущее время сервера в формате Unix time (`time`). |
| **AllowBuyVotes** <br> `int` | Признак того, разрешена ли покупка голосов (`allow_buy_votes`). |
| **ShowHtmlGames** <br> `int` | Признак отображения HTML-игр (`show_html_games`). |
| **DefaultAudioPlayer** <br> `string` | Строковый идентификатор аудиоплеера по умолчанию (`defaultAudioPlayer`). |
| **AdsStoplist** <br> `List<JToken>` | Записи стоп-листа рекламы (`ads_stoplist`). |
| **AdsStopList** <br> `List<JToken>` | Записи стоп-листа рекламы в варианте мобильной процедуры (`ads_stop_list`). |
| **HasNewItems** <br> `int?` | Признак наличия новых записей в ленте (`has_new_items`). |
| **UseVigo** <br> `bool?` | Включена ли телеметрия Vigo (`use_vigo`). |
| **VigoConnectTimeout** <br> `int?` | Таймаут подключения Vigo в миллисекундах (`vigo_connect_timeout`). |
| **VigoReadTimeout** <br> `int?` | Таймаут чтения Vigo в миллисекундах (`vigo_read_timeout`). |

</div>

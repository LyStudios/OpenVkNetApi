<div class="vk-card">

# Объект MessageFolder (Папка сообщений)

Представляет пользовательскую папку диалогов и бесед в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор папки (`id`). |
| **Type** <br> `string` | Тип папки (`type`, например `"custom"`, `"all"`). |
| **Name** <br> `string` | Название папки (`name`). |
| **IncludedPeerIds** <br> `List<long>` | Список идентификаторов диалогов (`peer_id`), включенных в папку (`included_peer_ids`). |
| **IncludedLists** <br> `List<long>` | Список идентификаторов списков, включенных в папку (`included_lists`). |
| **Flags** <br> `int` | Битовые флаги атрибутов папки (`flags`). |
| **RandomId** <br> `long?` | Случайный идентификатор, связанный с папкой (`random_id`). |

</div>

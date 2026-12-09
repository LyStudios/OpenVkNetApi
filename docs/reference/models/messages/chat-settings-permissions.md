<div class="vk-card">

# Объект ChatSettingsPermissions (Ролевые разрешения беседы)

Описывает настроенные ролевые права доступа для групповой беседы (обычно принимают значения `"all"`, `"admin"` или `"owner"`). Используется в [ChatSettings](/reference/models/messages/chat-settings) и [Chat](/reference/models/messages/chat).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Invite** <br> `string` | Кто может приглашать новых участников (`invite`). |
| **ChangeInfo** <br> `string` | Кто может изменять название и фотографию беседы (`change_info`). |
| **ChangePin** <br> `string` | Кто может закреплять или откреплять сообщения (`change_pin`). |
| **UseMassMentions** <br> `string` | Кто может отправлять массовые упоминания (`use_mass_mentions`). |
| **SeeInviteLink** <br> `string` | Кто может просматривать ссылку-приглашение беседы (`see_invite_link`). |
| **ChangeInviteLink** <br> `string` | Кто может сбрасывать ссылку-приглашение беседы (`change_invite_link`). |
| **Call** <br> `string` | Кто может инициировать групповые звонки (`call`). |
| **ChangeAdmins** <br> `string` | Кто может назначать и снимать администраторов беседы (`change_admins`). |

</div>

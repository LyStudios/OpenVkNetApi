<div class="vk-card">

# Объект ChatSettingsAcl (Права доступа в беседе)

Представляет фактические флаги прав доступа текущего пользователя в групповой беседе (используется в [ChatSettings](/reference/models/messages/chat-settings) и [Chat](/reference/models/messages/chat)). Значения десериализуются из `bool` или `1`/`0`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **CanInvite** <br> `bool` | Может ли пользователь приглашать новых участников в беседу (`can_invite`). |
| **CanChangeInfo** <br> `bool` | Может ли пользователь изменять название и аватар беседы (`can_change_info`). |
| **CanChangePin** <br> `bool` | Может ли пользователь закреплять и откреплять сообщения (`can_change_pin`). |
| **CanPromoteUsers** <br> `bool` | Может ли пользователь назначать и снимать администраторов беседы (`can_promote_users`). |
| **CanSeeInviteLink** <br> `bool` | Может ли пользователь просматривать ссылку-приглашение в беседу (`can_see_invite_link`). |
| **CanChangeInviteLink** <br> `bool` | Может ли пользователь перевыпускать (сбрасывать) ссылку-приглашение (`can_change_invite_link`). |
| **CanModerate** <br> `bool` | Может ли пользователь модерировать сообщения и участников беседы (`can_moderate`). |
| **CanCopyChat** <br> `bool` | Может ли пользователь копировать беседу (`can_copy_chat`). |
| **CanCall** <br> `bool` | Может ли пользователь запускать звонки в беседе (`can_call`). |
| **CanUseMassMentions** <br> `bool` | Может ли пользователь использовать массовые упоминания в беседе (`can_use_mass_mentions`). |

</div>

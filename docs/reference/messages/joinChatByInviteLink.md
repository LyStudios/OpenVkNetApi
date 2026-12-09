<div class="vk-card">

# messages.joinChatByInviteLink

Позволяет текущему пользователю вступить в беседу по ссылке-приглашению.

# Вызов метода

```csharp
long chatId = await api.Messages.JoinChatByInviteLinkAsync(
    link: "https://openvk.su/messages?act=join_chat&chat=..."
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `link` | `string` | явное значение | Действующая ссылка-приглашение в беседу. |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `act` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает идентификатор беседы `chatId`, к которой присоединился пользователь.

</div>

<div class="vk-card">

# messages.getInviteLink

Создает или возвращает действующую ссылку-приглашение в групповую беседу.

# Вызов метода

```csharp
string link = await api.Messages.GetInviteLinkAsync(
    peerId: 2000000001,
    reset: false
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | `0`, явное значение | Идентификатор назначения (`2000000000 + chat_id`). |
| `chatId` | `long` | `0`, явное значение | — |
| `reset` | `bool` | `false`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `canSeeHistory` | `int?` | явное значение | — |
| `forTopic` | `int?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает строку с URL приглашения в беседу.

</div>

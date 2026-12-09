<div class="vk-card">

# messages.removeChatModerator

Снимает полномочия модератора с участника групповой беседы.

# Вызов метода

```csharp
int result = await api.Messages.RemoveChatModeratorAsync(
    chatId: 1,
    userId: 2
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `long` | явное значение | Идентификатор пользователя, с которого снимаются права модератора. |
| `peerId` | `long` | `0` | — |
| `chatId` | `long` | `0` | Идентификатор беседы. |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного снятия полномочий.

</div>

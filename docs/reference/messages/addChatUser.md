<div class="vk-card">

# messages.addChatUser

Добавляет пользователя в групповую беседу.

# Вызов метода

```csharp
int result = await api.Messages.AddChatUserAsync(
    chatId: 1,
    userId: 2
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | Идентификатор беседы. |
| `userId` | `long` | явное значение | Идентификатор добавляемого пользователя. |
| `peerId` | `long` | `0` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного добавления пользователя.

</div>

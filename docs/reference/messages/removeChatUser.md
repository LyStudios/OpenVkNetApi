<div class="vk-card">

# messages.removeChatUser

Исключает пользователя из групповой беседы или позволяет покинуть беседу текущему пользователю.

# Вызов метода

```csharp
int result = await api.Messages.RemoveChatUserAsync(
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
| `userId` | `long` | явное значение | Идентификатор исключаемого пользователя (если указан свой ID — пользователь покидает беседу). |
| `peerId` | `long` | `0` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного исключения или выхода.

</div>

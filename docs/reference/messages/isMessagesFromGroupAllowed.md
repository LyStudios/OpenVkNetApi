<div class="vk-card">

# messages.isMessagesFromGroupAllowed

Проверяет, разрешена ли отправка сообщений от сообщества текущему пользователю.

# Вызов метода

```csharp
bool isAllowed = await api.Messages.IsMessagesFromGroupAllowedAsync(
    groupId: 1,
    userId: 2
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `long` | явное значение | Идентификатор сообщества. |
| `userId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `true`, если сообщения от сообщества разрешены, иначе `false`.

</div>

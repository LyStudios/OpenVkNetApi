<div class="vk-card">

# messages.denyMessagesFromGroup

Запрещает отправку сообщений от сообщества текущему пользователю.

# Вызов метода

```csharp
int result = await api.Messages.DenyMessagesFromGroupAsync(
    groupId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `long` | явное значение | Идентификатор сообщества. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного запрета.

</div>

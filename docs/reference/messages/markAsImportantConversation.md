<div class="vk-card">

# messages.markAsImportantConversation

Помечает или снимает отметку важности со всего диалога/беседы.

# Вызов метода

```csharp
int result = await api.Messages.MarkAsImportantConversationAsync(
    peerId: 2000000001,
    important: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога или беседы. |
| `important` | `bool` | `true` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного выполнения.

</div>

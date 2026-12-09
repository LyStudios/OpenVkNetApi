<div class="vk-card">

# messages.deleteConversation

Удаляет всю переписку в диалоге или беседе.

# Вызов метода

```csharp
int lastDeletedId = await api.Messages.DeleteConversationAsync(
    peerId: 2000000001
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога/беседы, переписку в которой необходимо удалить. |
| `userId` | `long` | `0` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `int` — идентификатор последнего удаленного сообщения (`last_deleted_id`).

</div>

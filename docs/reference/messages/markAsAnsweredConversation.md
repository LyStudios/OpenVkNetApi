<div class="vk-card">

# messages.markAsAnsweredConversation

Помечает диалог как отвеченный или требующий ответа (неотвеченный).

# Вызов метода

```csharp
int result = await api.Messages.MarkAsAnsweredConversationAsync(
    peerId: 2000000001,
    answered: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога. |
| `answered` | `bool` | `true` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного выполнения.

</div>

<div class="vk-card">

# messages.joinChatByTopic

Позволяет вступить в беседу, привязанную к топику / теме обсуждения.

# Вызов метода

```csharp
long chatId = await api.Messages.JoinChatByTopicAsync(
    groupId: 1,
    topicId: 42
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `long` | явное значение | — |
| `topicId` | `long` | явное значение | Идентификатор темы обсуждения. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает идентификатор беседы `chatId`.

</div>

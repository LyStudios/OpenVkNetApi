<div class="vk-card">

# messages.getImportantMessages

Возвращает список сообщений, помеченных пользователем как важные.

# Вызов метода

```csharp
var important = await api.Messages.GetImportantMessagesAsync(
    count: 20,
    offset: 0
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `count` | `int` | `20`, явное значение | — |
| `offset` | `int` | `0`, явное значение | — |
| `startMessageId` | `long` | `0`, явное значение | — |
| `previewLength` | `int` | `0`, явное значение | — |
| `extended` | `bool` | `false`, явное значение | — |
| `fields` | `UserFields` | `UserFields.None`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `groupId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `Collection<Message>`, содержащий количество и список важных сообщений.

</div>

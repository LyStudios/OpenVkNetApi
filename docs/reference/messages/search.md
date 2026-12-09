<div class="vk-card">

# messages.search

Осуществляет полнотекстовый поиск по сообщениям текущего пользователя.

# Вызов метода

```csharp
var results = await api.Messages.SearchAsync(
    query: "важный проект",
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `query` | `string` | явное значение | — |
| `peerId` | `long` | `0`, явное значение | — |
| `date` | `long?` | `null`, явное значение | Дата, не позднее которой должны быть найдены сообщения. |
| `previewLength` | `int` | `0`, явное значение | — |
| `offset` | `int` | `0`, явное значение | — |
| `count` | `int` | `20`, явное значение | — |
| `extended` | `bool` | `false`, явное значение | — |
| `fields` | `UserFields` | `UserFields.None`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `domain` | `string` | явное значение | — |
| `userId` | `long?` | явное значение | — |
| `chatId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `Collection<Message>`, содержащий количество совпадений и список сообщений.

</div>

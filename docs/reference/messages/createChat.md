<div class="vk-card">

# messages.createChat

Создает новую групповую беседу (чат) с указанными пользователями.

# Вызов метода

```csharp
long chatId = await api.Messages.CreateChatAsync(
    userIds: new long[] { 1, 2, 3 },
    title: "Беседа разработчиков"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `title` | `string` | явное значение | Название создаваемой беседы. |
| `userIds` | `IEnumerable<long>` | `null` | Идентификаторы пользователей, которых необходимо включить в беседу. |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает целочисленный идентификатор созданного чата (`chat_id`, от `1` до `1000000000`).

</div>

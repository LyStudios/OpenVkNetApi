<div class="vk-card">

# messages.getChat

Возвращает расширенную информацию о групповой беседе (чатe).

# Вызов метода

```csharp
var chat = await api.Messages.GetChatAsync(
    chatId: 1,
    fields: OpenVkNetApi.Models.Enums.UserFields.Photo50
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | Идентификатор беседы (`chat_id`). |
| `extended` | `bool` | `false`, явное значение | — |
| `fields` | `UserFields` | `UserFields.None`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `nameCase` | `string` | явное значение | Падеж для склонения имени и фамилии участников. |
| `chatIds` | `IEnumerable<long>` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает объект `Chat`, содержащий идентификатор беседы, название, создателя, список участников и настройки.

</div>

<div class="vk-card">

# messages.searchConversations

Ищет беседы и диалоги по названию или имени собеседника.

# Вызов метода

```csharp
var conversations = await api.Messages.SearchConversationsAsync(
    query: "разработчики",
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `query` | `string` | явное значение | — |
| `count` | `int` | `20` | — |
| `extended` | `bool` | `false` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `ExtendedCollection<Conversation>`, содержащий список найденных диалогов, а также профили и сообщества при `extended = true`.

</div>

OpenVK может вернуть `items` как объекты с вложенным `conversation`. Библиотека извлекает эти беседы в `Items`. Если `profiles` или `groups` содержит только числовые ссылки, в модели присутствуют соответствующие ID. Остальные поля профиля в таком ответе не заполнены. Для получения полного серверного ответа, включая соседние поля элементов, используйте `CallRawAsync`.

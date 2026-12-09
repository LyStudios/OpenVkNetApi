<div class="vk-card">

# messages.getChatPreview

Возвращает информацию о беседе перед вступлением по ссылке-приглашению.

# Вызов метода

```csharp
var preview = await api.Messages.GetChatPreviewAsync(
    link: "https://openvk.su/messages?act=join_chat&chat=..."
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `link` | `string` | явное значение | Ссылка-приглашение в беседу. |
| `fields` | `UserFields` | `UserFields.None`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `act` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `ChatPreviewDetails`, содержащий превью беседы `Preview` (`ChatPreview`), список профилей участников `Profiles` и сообществ `Groups`.

</div>

<div class="vk-card">

# messages.editChat

Изменяет название групповой беседы.

# Вызов метода

```csharp
int result = await api.Messages.EditChatAsync(
    chatId: 1,
    title: "Новое название беседы"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `chatId` | `long` | явное значение | Идентификатор беседы. |
| `title` | `string` | явное значение | Новое название беседы. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного изменения названия.

</div>

<div class="vk-card">

# messages.report

Отправляет жалобу на сообщение (спам, оскорбления и т.д.).

# Вызов метода

```csharp
int result = await api.Messages.ReportAsync(
    peerId: 2000000001,
    messageId: 1234,
    type: "spam"
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | — |
| `messageId` | `long` | явное значение | Идентификатор сообщения, на которое отправляется жалоба. |
| `type` | `string` | `"spam"` | — |
| `comment` | `string` | `""` | — |
| `groupId` | `long?` | `null` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешной отправки жалобы.

</div>

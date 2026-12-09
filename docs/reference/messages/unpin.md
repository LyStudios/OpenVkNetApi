<div class="vk-card">

# messages.unpin

Открепляет ранее закрепленное сообщение в беседе.

# Вызов метода

```csharp
int result = await api.Messages.UnpinAsync(
    peerId: 2000000001
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор назначения (диалога или чата). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `domain` | `string` | явное значение | — |
| `userId` | `long?` | явное значение | — |
| `groupId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного открепления сообщения.

</div>

<div class="vk-card">

# messages.restore

Восстанавливает ранее удаленное личное сообщение.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. В OpenVK для восстановления сообщения требуется указать целевой диалог (`peerId`, `userId` или `domain`), и восстановление возможно только пока сообщение не удалено окончательно из базы данных.</span>
</div>

# Вызов метода

```csharp
int result = await api.Messages.RestoreAsync(
    messageId: 12,
    peerId: 3,
    groupId: null,
    domain: null,
    userId: null
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `messageId` | `long` | явное значение | Идентификатор восстанавливаемого сообщения. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `peerId` | `long?` | явное значение | — |
| `groupId` | `long?` | явное значение | — |
| `domain` | `string` | явное значение | — |
| `userId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного восстановления.

</div>

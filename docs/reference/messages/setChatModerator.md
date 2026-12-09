<div class="vk-card">

# messages.setChatModerator

Назначает участника модератором групповой беседы.

<div class="vk-warning">
  <span>💡 Для выполнения операции текущий пользователь должен быть создателем или администратором беседы.</span>
</div>

# Вызов метода

```csharp
int result = await api.Messages.SetChatModeratorAsync(
    chatId: 1,
    userId: 2
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `long` | явное значение | Идентификатор пользователя, назначаемого модератором. |
| `peerId` | `long` | `0` | — |
| `chatId` | `long` | `0` | Идентификатор беседы. |
| `groupId` | `long` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного назначения.

</div>

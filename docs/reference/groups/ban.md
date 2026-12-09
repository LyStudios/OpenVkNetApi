<div class="vk-card">

# groups.ban

Добавляет пользователя в черный список сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуются права администратора или редактора в сообществе.</span>
</div>

# Вызов метода

```csharp
bool ok = await api.Groups.BanAsync(
    groupId: 1,
    ownerId: 10,
    endDate: 0,
    reason: 0,
    comment: "Спам",
    commentVisible: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `int` | явное значение | Идентификатор сообщества. |
| `ownerId` | `int` | явное значение | Идентификатор блокируемого пользователя. |
| `reason` | `int` | `0` | Причина блокировки (0 — другое, 1 — спам, 2 — оскорбление и т.д.). |
| `endDate` | `long` | `0` | — |
| `comment` | `string` | `""` | Текст комментария к блокировке. |
| `commentVisible` | `bool` | `true` | Отображать ли комментарий пользователю. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `bool` (`true` при успешном добавлении в бан-лист).

</div>

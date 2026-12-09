<div class="vk-card">

# groups.getBanned

Возвращает список заблокированных пользователей в сообществе.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуются права администратора или редактора в сообществе.</span>
</div>

# Вызов метода

```csharp
var banned = await api.Groups.GetBannedAsync(
    groupId: 1,
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `int` | явное значение | Идентификатор сообщества. |
| `offset` | `int` | `0` | Смещение. |
| `count` | `int` | `20` | — |
| `fields` | `UserFields` | `UserFields.None` | Поля профилей пользователей. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExtendedCollection&lt;User&gt;](/reference/models/extended-collection) со списком заблокированных пользователей.

</div>

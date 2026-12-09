<div class="vk-card">

# friends.deleteList

Удаляет кастомный список друзей.

## Вызов метода

```csharp
int result = await api.Friends.DeleteListAsync(listId: 1);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `listId` | `int` | явное значение | — |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного удаления.

</div>

<div class="vk-card">

# friends.editList

Создает или редактирует существующий список друзей.

## Вызов метода

```csharp
int result = await api.Friends.EditListAsync(listId: 1, name: "Лучшие друзья", userIds: "10,20");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `listId` | `int` | явное значение | — |
| `name` | `string` | `""` | Название списка друзей. |
| `userIds` | `string` | `""` | Полный список ID пользователей через запятую. |
| `addUserIds` | `string` | `""` | Список ID пользователей для добавления через запятую. |
| `deleteUserIds` | `string` | `""` | Список ID пользователей для удаления через запятую. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного сохранения.

</div>

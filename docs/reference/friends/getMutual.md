<div class="vk-card">

# friends.getMutual

Возвращает список общих друзей между пользователями.

# Вызов метода

```csharp
var mutual = await api.Friends.GetMutualAsync(
    targetUid: 2
);
```

Также доступна перегрузка для получения общих друзей по нескольким пользователям:

```csharp
var mutualList = await api.Friends.GetMutualAsync(
    targetUids: new[] { 2, 3, 4 }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `targetUid` | `int` | явное значение | ID целевого пользователя. |
| `sourceUid` | `int` | `0` | — |
| `order` | `string` | `""` | Порядок сортировки. |
| `count` | `int?` | `null` | — |
| `offset` | `int` | `0` | Смещение. |
| `needCommonCount` | `bool` | `false` | — |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |
| `targetUids` | `IEnumerable<int>` | явное значение | Коллекция ID пользователей. |

</div>

<div class="vk-card">

# Результат

При запросе для одного пользователя возвращает `MutualFriends` с идентификаторами общих друзей. При запросе коллекции пользователей возвращает `List<MutualFriends>`.

</div>

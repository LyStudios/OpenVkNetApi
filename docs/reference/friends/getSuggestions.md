<div class="vk-card">

# friends.getSuggestions

Возвращает список рекомендуемых друзей для текущего пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var suggestions = await api.Friends.GetSuggestionsAsync(
    filter: "mutual",
    count: 20
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `filter` | `string` | `"mutual"` | Тип рекомендаций (например, `"mutual"`). |
| `fields` | `UserFields` | `UserFields.None` | Поля профилей пользователей. |
| `offset` | `int` | `0` | Смещение для пагинации. |
| `count` | `int` | `100` | — |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [ExtendedCollection&lt;User&gt;](/reference/models/extended-collection) со списком рекомендованных пользователей.

</div>

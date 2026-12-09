<div class="vk-card">

# search.getHints

Возвращает поисковые подсказки для быстрого автодополнения (пользователи, сообщества, приложения и др.).

# Вызов метода

```csharp
var hints = await api.Search.GetHintsAsync();
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `List<SearchHint>`, где каждый объект [SearchHint](/reference/models/search/search-hint) представляет подсказку с типом, описанием и профилем.

</div>

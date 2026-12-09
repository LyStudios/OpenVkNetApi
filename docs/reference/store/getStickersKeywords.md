<div class="vk-card">

# store.getStickersKeywords

Возвращает словарь ключевых слов и эмодзи для мгновенных подсказок стикеров при вводе текста в чате.

# Вызов метода

```csharp
var keywords = await api.Store.GetStickersKeywordsAsync(
    aliases: true,
    allProducts: true,
    needStickers: true
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `aliases` | `bool` | `true`, явное значение | Подключать ли синонимы слов. |
| `allProducts` | `bool` | `false`, явное значение | Использовать ли ключевые слова для всех доступных наборов. |
| `needStickers` | `bool` | `true`, явное значение | Прикреплять ли объекты стикеров к результату. |
| `count` | `int` | `0`, явное значение | Максимальное количество результатов. |
| `userId` | `int` | `0`, явное значение | Идентификатор пользователя. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `stickersHash` | `string` | явное значение | — |
| `productsHash` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает объект [StickersKeywords](/reference/models/stickers/stickers-keywords) с группами ключевых слов и привязанными стикерами.

</div>

В нативном ответе `dictionary` — массив групп со словами, пользовательскими и продвигаемыми стикерами. Используйте `KeywordGroups` для метаданных или `Dictionary` для поиска ID по слову. Ответ также может содержать `BaseUrl`, `StickersHash` и `ProductsHash`.

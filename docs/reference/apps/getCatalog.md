<div class="vk-card">

# apps.getMiniAppsCatalog

Возвращает каталог доступных мини-приложений OpenVK.

# Вызов метода

```csharp
var catalog = await api.Apps.GetMiniAppsCatalogAsync(limit: 30);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `limit` | `int` | `0` | — |
| `startFrom` | `string` | `""` | — |
| `ref` | `string` | `""` | — |
| `sectionId` | `int` | `0` | — |
| `fields` | `UserFields` | `UserFields.None` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [MiniAppsCatalog](/reference/models/apps/mini-apps-catalog), содержащий общее количество `Count` и список приложений `Items`.

</div>

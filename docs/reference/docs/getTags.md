<div class="vk-card">

# docs.getTags

Возвращает список тегов документов пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var tagsList = await api.Docs.GetTagsAsync(ownerId: 1, type: 0);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ownerId` | `int?` | `null` | Идентификатор владельца документов (если не передан, используется ID текущего пользователя). |
| `type` | `int?` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает список строк `List<string>`, содержащий все найденные теги документов.

</div>

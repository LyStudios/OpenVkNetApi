<div class="vk-card">

# docs.getById

Возвращает информацию о документах по их уникальным идентификаторам.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var docsList = await api.Docs.GetByIdAsync(docs: "1_456239012,2_456239013", returnTags: true);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `docs` | `string` | явное значение | Идентификаторы документов в формате `owner_id_doc_id`, разделенные запятыми (например, `1_456,2_789`). |
| `returnTags` | `bool` | `false` | Возвращать ли теги документов. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает список `List<Doc>`, содержащий объекты [Doc](/reference/models/docs/doc).

</div>

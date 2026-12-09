<div class="vk-card">

# notes.getById

Возвращает заметку по её идентификатору.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
var note = await api.Notes.GetByIdAsync(noteId: 12, ownerId: 1);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `noteId` | `int` | явное значение | Идентификатор заметки. |
| `ownerId` | `int` | явное значение | Идентификатор владельца заметки. |
| `needWiki` | `bool` | `false` | Возвращать ли текст заметки в разметке wiki. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [Note](/reference/models/notes/note).

</div>

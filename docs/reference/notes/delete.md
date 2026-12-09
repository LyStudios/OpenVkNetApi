<div class="vk-card">

# notes.delete

Удаляет заметку, созданную текущим пользователем.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
int result = await api.Notes.DeleteAsync(noteId: 12);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `noteId` | `int` | явное значение | Идентификатор удаляемой заметки. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного удаления.

</div>

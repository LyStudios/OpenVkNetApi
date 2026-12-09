<div class="vk-card">

# notes.get

Возвращает список заметок, созданных пользователем.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Notes;

var parameters = new NotesGetParams
{
    Count = 10,
    Offset = 0
};

var collection = await api.Notes.GetAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NotesGetParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `int` | `user_id` | `0` | — |
| `NoteIds` | `string` | `note_ids` | `""` | Список идентификаторов заметок пользователя через запятую. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества заметок. |
| `Count` | `int` | `count` | `10` | Количество заметок, которое необходимо получить. |
| `Sort` | `int` | `sort` | `0` | Сортировка результатов. |

[Исходник `NotesGetParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Notes/NotesGetParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Note>`, содержащую общее количество заметок и список объектов [Note](/reference/models/notes/note).

</div>

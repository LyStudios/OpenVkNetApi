<div class="vk-card">

# notes.getComments

Возвращает список комментариев к заметке.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Notes;

var parameters = new NotesGetCommentsParams
{
    NoteId = 12,
    Count = 10,
    Offset = 0
};

var collection = await api.Notes.GetCommentsAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NotesGetCommentsParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `NoteId` | `int` | `note_id` | `0` | Идентификатор заметки. |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `Sort` | `int` | `sort` | `1` | Сортировка результатов. |
| `Offset` | `int` | `offset` | `0` | Смещение для выборки определенного подмножества комментариев. |
| `Count` | `int` | `count` | `100` | Количество комментариев, которое необходимо получить. |

[Исходник `NotesGetCommentsParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Notes/NotesGetCommentsParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<NoteComment>`, содержащую общее количество комментариев и список объектов [NoteComment](/reference/models/comments/note-comment).

</div>

<div class="vk-card">

# notes.createComment

Создает новый комментарий к заметке.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Notes;

var parameters = new NotesCreateCommentParams
{
    NoteId = 12,
    Message = "Отличная заметка!"
};

int commentId = await api.Notes.CreateCommentAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NotesCreateCommentParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `NoteId` | `int` | `note_id` | `0` | Идентификатор заметки. |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `Message` | `string` | `message` | `null` | Текст комментария. |
| `Attachments` | `string` | `attachments` | `""` | — |

[Исходник `NotesCreateCommentParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Notes/NotesCreateCommentParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает уникальный идентификатор созданного комментария (`int`).

</div>

<div class="vk-card">

# notes.edit

Редактирует существующую заметку.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к заметкам.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Notes;

var parameters = new NotesEditParams
{
    NoteId = 12,
    Title = "Новый заголовок",
    Text = "Обновленный текст заметки"
};

int result = await api.Notes.EditAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `NotesEditParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `NoteId` | `int` | `note_id` | `0` | Идентификатор заметки. |
| `Title` | `string` | `title` | `""` | Новый заголовок заметки. |
| `Text` | `string` | `text` | `""` | Новый текст заметки. |
| `Privacy` | `bool` | `privacy` | `false` | — |
| `CommentPrivacy` | `bool` | `comment_privacy` | `false` | — |
| `PrivacyView` | `string` | `privacy_view` | `""` | — |
| `PrivacyComment` | `string` | `privacy_comment` | `""` | — |

[Исходник `NotesEditParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Notes/NotesEditParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного выполнения.

</div>

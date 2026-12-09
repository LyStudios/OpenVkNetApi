<div class="vk-card">

# docs.edit

Редактирует название и теги документа.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Редактировать документ могут только его владельцы.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Docs;

var parameters = new DocsEditParams
{
    OwnerId = 1,
    DocId = 456239012,
    Title = "Новое название документа",
    Tags = "книга, программирование"
};

int result = await api.Docs.EditAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `DocsEditParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца документа. |
| `DocId` | `int` | `doc_id` | `0` | Идентификатор документа. |
| `Title` | `string` | `title` | `""` | Новый заголовок (название) документа. |
| `Tags` | `string` | `tags` | `""` | Новые теги для документа, разделенные запятыми. |
| `FolderId` | `int?` | `folder_id` | `0` | — |
| `OwnerHidden` | `bool?` | `owner_hidden` | `null` | — |

[Исходник `DocsEditParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Docs/DocsEditParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного выполнения.

</div>

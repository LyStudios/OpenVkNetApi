<div class="vk-card">

# docs.save

Сохраняет документ после его успешной загрузки на сервер.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Метод вызывается после выполнения POST-запроса с файлом на URL сервера загрузки.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Docs;

var parameters = new DocsSaveParams
{
    File = "uploaded_file_string",
    Title = "Документ.pdf",
    Tags = "документы, пдф"
};

int savedDocId = await api.Docs.SaveAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `DocsSaveParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `File` | `string` | `file` | `null` | Строка, полученная в результате загрузки файла на сервер. |
| `Title` | `string` | `title` | `null` | Название (заголовок) документа. |
| `Tags` | `string` | `tags` | `null` | Теги для поиска документа, разделенные запятыми. |
| `ReturnTags` | `bool?` | `return_tags` | `false` | — |

[Исходник `DocsSaveParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Docs/DocsSaveParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает уникальный идентификатор сохраненного документа (`int`).

</div>

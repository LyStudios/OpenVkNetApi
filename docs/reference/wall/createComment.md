<div class="vk-card">

# wall.createComment

Создает новый комментарий к записи на стене.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Wall;

var parameters = new WallCreateCommentParams
{
    OwnerId = 1,
    PostId = 123,
    Message = "Отличная запись!"
};

var commentResult = await api.Wall.CreateCommentAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `WallCreateCommentParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `int` | `owner_id` | `0` | — |
| `PostId` | `int` | `post_id` | `0` | Идентификатор записи на стене. |
| `Message` | `string` | `message` | `""` | Текст комментария. |
| `FromGroup` | `bool` | `from_group` | `false` | — |
| `Attachments` | `string` | `attachments` | `""` | Список вложений в формате `typeowner_id_media_id`. |
| `ReplyToComment` | `int?` | `reply_to_comment` | `null` | Идентификатор комментария, на который создается ответ. |
| `StickerId` | `int?` | `sticker_id` | `null` | Идентификатор стикера. |

[Исходник `WallCreateCommentParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Wall/WallCreateCommentParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallCreateComment`, содержащий идентификатор созданного комментария в поле `CommentId`.

</div>

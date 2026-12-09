<div class="vk-card">

# wall.repost

Создает копию (репост) объекта (записи, фотографии, видео и др.) на стене пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Wall;

var parameters = new WallRepostParams
{
    Object = "wall1_100",
    Message = "Рекомендую к прочтению!"
};

var result = await api.Wall.RepostAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `WallRepostParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `Object` | `string` | `object` | `null` | Идентификатор репостимого объекта в формате `typeowner_id_media_id` (например, `wall1_100`). |
| `Message` | `string` | `message` | `""` | Сопроводительный текст к репосту (комментарий пользователя). |
| `Attachments` | `string` | `attachments` | `""` | — |
| `GroupId` | `int` | `group_id` | `0` | — |
| `AsGroup` | `bool` | `as_group` | `false` | — |
| `Signed` | `bool` | `signed` | `false` | — |

[Исходник `WallRepostParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Wall/WallRepostParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallRepost`, содержащий количество репостов (`RepostsCount`), количество лайков (`LikesCount`) и идентификатор созданного репоста (`PostId`).

</div>

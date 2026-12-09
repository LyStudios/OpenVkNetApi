<div class="vk-card">

# wall.post

Публикует новую запись на стене пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Wall;

var parameters = new WallPostParams
{
    Message = "Привет, OpenVK!",
    OwnerId = "12"
};

var result = await api.Wall.PostAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `WallPostParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `OwnerId` | `string` | `owner_id` | `null` | — |
| `Message` | `string` | `message` | `""` | Текст публикации. |
| `Copyright` | `string` | `copyright` | `""` | — |
| `FromGroup` | `bool` | `from_group` | `false` | Публиковать ли запись от имени сообщества (при публикации на стене группы). |
| `Signed` | `bool` | `signed` | `false` | Подписывать ли автора публикации (при публикации от имени сообщества). |
| `Attachments` | `string` | `attachments` | `""` | Список вложений в формате `typeowner_id_media_id`. |
| `PostId` | `int` | `post_id` | `0` | — |
| `Lat` | `float?` | `lat` | `null` | — |
| `Long` | `float?` | `long` | `null` | — |
| `PlaceName` | `string` | `place_name` | `""` | — |
| `Explicit` | `bool` | `explicit` | `false` | — |
| `Services` | `string` | `services` | `null` | Список сервисов для экспорта. |
| `FriendsOnly` | `bool?` | `friends_only` | `null` | — |
| `PublishDate` | `long?` | `publish_date` | `null` | Время отложенной публикации записи в формате Unix-time. |
| `PlaceId` | `long?` | `place_id` | `null` | — |

[Исходник `WallPostParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Wall/WallPostParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallPostId`, содержащий уникальный числовой идентификатор созданной записи в поле `PostId`.

</div>

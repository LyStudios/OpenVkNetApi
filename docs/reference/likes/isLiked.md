<div class="vk-card">

# likes.isLiked

Проверяет, поставил ли текущий или указанный пользователь отметку «Мне нравится» объекту.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Likes;

var parameters = new LikesIsLikedParams
{
    Type = "post",
    OwnerId = 1,
    ItemId = 12
};

var info = await api.Likes.IsLikedAsync(parameters);
Console.WriteLine($"Поставил лайк: {info.Liked}");
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `LikesIsLikedParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserId` | `int` | `user_id` | `0` | — |
| `Type` | `string` | `type` | `null` | Тип объекта (например, `post`, `comment`, `photo`). |
| `OwnerId` | `int` | `owner_id` | `0` | Идентификатор владельца объекта. |
| `ItemId` | `int` | `item_id` | `0` | Уникальный идентификатор объекта. |

[Исходник `LikesIsLikedParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Likes/LikesIsLikedParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [LikesIsLiked](/reference/models/likes/likes-is-liked), содержащий информацию о наличии лайка (`Liked` — логический флаг) и возможности поставить лайк (`Copied`).

</div>

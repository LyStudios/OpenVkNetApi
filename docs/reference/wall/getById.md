<div class="vk-card">

# wall.getById

Возвращает список записей со стен по их идентификаторам.

<div class="vk-warning">
  <span>💡 Этот метод является открытым и не требует авторизации пользователя.</span>
</div>


## Вызов метода

```csharp
using OpenVkNetApi.Models.Enums;

var postsData = await api.Wall.GetByIdAsync(
    posts: "1_45,2_99",
    extended: true,
    fields: UserFields.Photo50 | UserFields.Domain
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `posts` | `string` | явное значение | Идентификаторы записей через запятую в формате `owner_id_post_id`. |
| `extended` | `bool` | `false` | Возвращать ли дополнительную информацию о профилях и сообществах. |
| `fields` | `UserFields` | `UserFields.None` | Дополнительные поля профилей пользователей, если `extended` равен `true`. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `WallGetById`, содержащий список полученных записей [Post](/reference/models/wall/post) в поле `Items`.

</div>

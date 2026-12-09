<div class="vk-card">

# groups.edit

Редактирует основную информацию и настройки сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами администратора или создателя в редактируемом сообществе.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Groups;

var parameters = new GroupsEditParams
{
    GroupId = 12,
    Title = "Новое название сообщества",
    Description = "Обновленное описание сообщества"
};

int result = await api.Groups.EditAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GroupsEditParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `GroupId` | `int` | `group_id` | `0` | Идентификатор сообщества. |
| `Title` | `string` | `title` | `null` | Заголовок (название) сообщества. |
| `Description` | `string` | `description` | `null` | Описание сообщества. |
| `ScreenName` | `string` | `screen_name` | `null` | — |
| `Website` | `string` | `website` | `null` | Адрес официального сайта сообщества. |
| `Wall` | `int` | `wall` | `-1` | — |
| `Topics` | `bool?` | `topics` | `null` | — |
| `Adminlist` | `bool?` | `adminlist` | `null` | — |
| `TopicsAboveWall` | `bool?` | `topicsAboveWall` | `null` | — |
| `HideFromGlobalFeed` | `bool?` | `hideFromGlobalFeed` | `null` | — |
| `Audio` | `bool?` | `audio` | `null` | — |

[Исходник `GroupsEditParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Groups/GroupsEditParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного изменения настроек.

</div>

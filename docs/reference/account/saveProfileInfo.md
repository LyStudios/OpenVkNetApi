<div class="vk-card">

# account.saveProfileInfo

Редактирует информацию текущего профиля пользователя.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Account;

var parameters = new SaveProfileInfoParams
{
    FirstName = "Иван",
    LastName = "Иванов",
    Status = "Тестирую API"
};

var result = await api.Account.SaveProfileInfoAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `SaveProfileInfoParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `FirstName` | `string` | `first_name` | `""` | Имя пользователя. |
| `LastName` | `string` | `last_name` | `""` | Фамилия пользователя. |
| `ScreenName` | `string` | `screen_name` | `""` | — |
| `Sex` | `int` | `sex` | `-1` | — |
| `Relation` | `int` | `relation` | `-1` | — |
| `Birthdate` | `string` | `bdate` | `""` | — |
| `BirthdateVisibility` | `int` | `bdate_visibility` | `-1` | — |
| `HomeTown` | `string` | `home_town` | `""` | — |
| `Status` | `string` | `status` | `""` | Статус пользователя (подпись под именем). |
| `Telegram` | `string` | `telegram` | `null` | — |

[Исходник `SaveProfileInfoParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Account/SaveProfileInfoParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [AccountSaveProfile](/reference/models/account/account-save-profile), содержащий статус сохранения (`Changed` — логическое значение) и детальную информацию о полях.

</div>

<div class="vk-card">

# Авторизация

Для работы с большинством методов API (например, для чтения личных сообщений, управления аудиозаписями или отправки постов) требуется авторизоваться на сервере и получить access token.

В **OpenVkNetApi** поддерживается два основных способа авторизации:
1. Авторизация по логину и паролю.
2. Использование уже существующего access token.

</div>

<div class="vk-card">

# 1. Авторизация по логину и паролю

Этот метод выполняет POST-запрос на авторизацию и автоматически сохраняет полученный токен внутри экземпляра клиента.

```csharp
using System;
using System.Threading.Tasks;
using OpenVkNetApi;

class Program
{
    static async Task Main(string[] args)
    {
        var api = new OpenVkApi("https://openvk.example");

        try
        {
            // Авторизуемся по логину (или email) и паролю
            var authInfo = await api.AuthorizeAsync("ваш_логин", "ваш_пароль");
            
            Console.WriteLine("Успешный вход!");
            Console.WriteLine($"ID пользователя: {authInfo.UserId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка авторизации: {ex.Message}");
        }
    }
}
```

</div>

<div class="vk-card">

# 2. Использование существующего токена

Если у вас уже сохранен токен авторизации (например, из базы данных или настроек приложения), вы можете установить его через метод `SetAccessToken`:

```csharp
using OpenVkNetApi;

var api = new OpenVkApi("https://openvk.example");
api.SetAccessToken("ваш_сохраненный_токен");

// Теперь можно сразу делать защищенные запросы
var myProfile = await api.Account.GetAsync();
```

</div>

<div class="vk-card">

# 3. Двухфакторная аутентификация (2FA) и валидация

Если на аккаунте включена двухфакторная аутентификация, передайте код подтверждения из приложения аутентификатора:

```csharp
var authInfo = await api.AuthorizeAsync("ваш_логин", "ваш_пароль", twoFactorCode: "123456");
```

Также вы можете предварительно проверить аккаунт через метод [`api.Auth.ValidateAccountAsync`](/reference/auth/validateAccount):

```csharp
var validation = await api.Auth.ValidateAccountAsync("ваш_логин");
Console.WriteLine($"Требуемый сценарий: {validation.FlowName}");
```

</div>

## Ошибки входа и параметры клиента

При ошибке входа `AuthorizeAsync` выбрасывает `OpenVkNetApi.Utils.OvkApiException`. Если `OAuthError` равен `need_validation`, используйте `ValidationType` и `ValidationSid`, когда сервер их прислал. После получения кода повторите вход с `twoFactorCode`.

`AuthorizeWithOptionsAsync` принимает `TokenLoginOptions`. В нём можно передать `ClientId`, `ClientName`, `TwoFactorCode` и разрешить повторное использование токена через `AcceptsStale`. Доступность зависит от конфигурации сервера.

По умолчанию токен передаётся параметром `access_token`. Для инстансов с поддержкой заголовка `Authorization: Bearer` можно установить `api.UseBearerAuthentication = true`. `SetBaseUrl` сбрасывает сохранённый токен при смене адреса и останавливает Long Poll. После смены адреса авторизуйтесь на новом инстансе.

# Пакетные вызовы, VKScript, RSS и JSON

Примеры предполагают, что `api` — настроенный экземпляр `OpenVkApi`.

## Пакетные вызовы

`Batch.CallAsync` принимает список `BatchRequest`. Результат каждого вызова содержит его `Id` и либо `Response`, либо `Error`. Ошибка одного запроса не превращает весь пакет в исключение. Ошибка самого запроса `batch.call` обрабатывается обычным способом.

```csharp
using System.Collections.Generic;
using OpenVkNetApi.Models.Batch;

var responses = await api.Batch.CallAsync(new[]
{
    new BatchRequest
    {
        Id = "profile",
        Method = "users.get",
        Parameters = new Dictionary<string, string> { ["user_ids"] = "1" }
    }
});

foreach (var response in responses)
    Console.WriteLine(response.Error?.ErrorMessage ?? response.Response?.ToString());
```

## VKScript

`ExecuteWithErrorsAsync` возвращает значение `Response` вместе с `Errors`. В массиве результата возможны значения `false` на месте неудавшихся вложенных вызовов. У каждого элемента `Errors` есть имя метода, код и сообщение.

```csharp
var result = await api.Execute.ExecuteWithErrorsAsync("return API.users.get({\"user_ids\": \"1\"});");
foreach (var error in result.Errors)
    Console.WriteLine(error.Method + " " + error.ErrorMessage);
```

Именованные серверные процедуры можно вызвать через `Execute.ProcedureAsync<T>`. Доступность процедуры может зависеть от `client_id`, платформы и версии.

## RSS и пользовательские списки

`Newsfeed.GetGlobalRssAsync` и `GetRecommendedRssAsync` возвращают RSS как строку. Методы `GetGlobalAsync` и `GetRecommendedAsync` возвращают коллекции JSON.

```csharp
var rss = await api.Newsfeed.GetGlobalRssAsync();
```

В проверенной реализации OpenVK `newsfeed.getLists` возвращает пустую коллекцию, а `saveList`, `deleteList` и `toggleListSubscription` отвечают `1` без изменения данных. Аналогичные заглушки встречаются в других разделах.

## Напрямую через JSON

`CallRawAsync` принимает имя маршрута и параметры с серверными именами. Он возвращает полный JSON-объект со всеми полями ответа. Ошибки верхнего уровня по-прежнему выбрасываются как `OvkApiException`. По умолчанию параметры передаются в теле POST. Для метода, требующего GET, укажите `useGet: true`.

```csharp
using System.Collections.Generic;

var envelope = await api.CallRawAsync("users.get", new Dictionary<string, string>
{
    ["user_ids"] = "1",
    ["fields"] = "photo_100"
});
var users = envelope["response"];
```

Типизированные методы и `CallRawAsync` используют версию API `5.9999`. Для чтения старого формата передайте версию через `CallRawVersionAsync`. Тип и поля `response` зависят от версии OpenVK. Транспорт выполняет один API-запрос за вызов. При сетевой ошибке на записи сервер мог уже принять операцию.

```csharp
var legacyEnvelope = await api.CallRawVersionAsync("users.get", "5.0",
    new System.Collections.Generic.Dictionary<string, string> { ["user_ids"] = "1" },
    useGet: true);
```

## Загрузка фото

Методы загрузки фото получают адрес, отправляют файл и сохраняют результат через API. Для нескольких файлов используйте [загрузку фото в альбом](/reference/photos/uploadAlbumPhotos). Право записи зависит от альбома, сообщества или беседы. Для методов загрузки переданные потоки освобождаются при отправке.

## Дополнительные поля

Используйте `UserFields` для профилей пользователей и `GroupFields` для сообществ. Поля можно объединять оператором `|`. Значение `None` оставляет выбор полей по умолчанию серверу. Метод, возвращающий сообщества и пользователей одновременно, может поддерживать отдельные параметры. Например, у `Ovk.AboutInstanceAsync` это `adminFields` и `groupFields`.

```csharp
using OpenVkNetApi.Models.Enums;
using OpenVkNetApi.Models.RequestParameters.Users;

var users = await api.Users.GetAsync(new UsersGetParams
{
    UserIds = "1",
    Fields = UserFields.Photo100 | UserFields.Online
});

var messages = await api.Messages.GetByIdWithFieldsAsync("123",
    UserFields.Photo100 | UserFields.Online);
```

Метод `GetByIdWithFieldsAsync` включает расширенный ответ и сохраняет профили в `Profiles`. Для истории Long Poll используйте `MessagesGetLongPollHistoryParams.UserFields`. При необходимости передать имя поля, отсутствующее в enum, укажите строку в `Fields` там, где она доступна, или передайте серверный параметр в `CallRawAsync`. Для Long Poll явно заданная строка имеет приоритет над `UserFields`.

Некоторые параметры с именем `fields` имеют собственный смысл. `MessagesGetDiffParams.Fields` — числовой параметр OpenVK. У `notifications.getIgnoredSources` сервер объявляет строковый параметр без обработки, поэтому он остаётся строковым.

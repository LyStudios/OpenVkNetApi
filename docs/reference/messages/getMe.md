# messages.getMe

Возвращает идентификатор, под которым текущий пользователь или сообщество работает в OpenVK-IM. Требуются авторизация и включённый IM Broker.

```csharp
var identityId = await api.Messages.GetMeIdAsync();
```

| Параметр C# | Тип C# | Значение по умолчанию |
| --- | --- | --- |
| `groupId` | `long` | `0` для текущего пользователя |
| `ct` | `CancellationToken` | `default` |

OpenVK-IM возвращает числовой ID в поле `response`. `GetMeIdAsync` возвращает `long`. Существующий `GetMeAsync` сохраняет тип `JObject` и представляет числовой ответ как объект с полем `id`.

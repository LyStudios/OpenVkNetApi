<div class="vk-card">

# messages.getLastActivity

Возвращает информацию о последней активности пользователя (онлайн/оффлайн статус и время последнего визита).

# Вызов метода

```csharp
var activity = await api.Messages.GetLastActivityAsync(
    userId: 1
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `long` | явное значение | Идентификатор пользователя. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `UserLastActivity`, содержащий флаг `Online` (`1` — в сети, `0` — оффлайн) и Unix timestamp `Time`.

</div>

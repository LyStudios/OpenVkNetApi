<div class="vk-card">

# stats.trackEvents

Отправляет событие аналитики или статистики использования приложения на сервер.

# Вызов метода

```csharp
bool ok = await api.Stats.TrackEventsAsync(events: "[]");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `events` | `string` | `""` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `bool` (`true` в случае успешной отправки события).

</div>

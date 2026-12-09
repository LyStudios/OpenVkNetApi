<div class="vk-card">

# queue.subscribe

Подписывает клиента на очередь событий реального времени.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var subscription = await api.Queue.SubscribeAsync(
    queueIds: new[] { "queue_id" }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `queueId` | `string` | `""` | — |
| `queueIds` | `IEnumerable<string>` | `null` | Список названий очередей для подписки. |
| `ts` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает [QueueSubscribeResult](/reference/models/queue/queue-subscribe-result), содержащий ключ доступа и параметры подключения к очереди.

</div>

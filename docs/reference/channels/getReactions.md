<div class="vk-card">

# channels.getReactionsMapping

Возвращает конфигурацию и карту реакций, доступных для канала или публикации.

# Вызов метода

```csharp
var reactions = await api.Channels.GetReactionsMappingAsync();
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект [ChannelReactionsMapping](/reference/models/channels/channel-reactions-mapping) со списком доступных реакций и их свойствами.

</div>

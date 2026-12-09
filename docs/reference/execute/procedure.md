<div class="vk-card">

# execute.procedure

Выполняет сохраненную серверную процедуру OpenVK (хранимый скрипт из каталога `VKAPI/Procedures`, например `getNewsfeedSmart` или `getProfiles`).

## Вызов метода

```csharp
using Newtonsoft.Json.Linq;

var result = await api.Execute.ProcedureAsync<JToken>("getNewsfeedSmart", new { count = 20 });
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `procedureName` | `string` | явное значение | — |
| `parameters` | `object` | `null` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает результат выполнения процедуры, десериализованный в тип `T`.

</div>

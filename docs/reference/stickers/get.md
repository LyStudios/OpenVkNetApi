<div class="vk-card">

# stickers.get

Возвращает список доступных наборов стикеров или информацию о конкретных наборах.

# Вызов метода

```csharp
var packs = await api.Stickers.GetAsync(
    count: 50
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `int` | `0` | — |
| `count` | `int` | `50` | — |
| `offset` | `int` | `0` | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `Collection<StickerPack>`, содержащий количество элементов и список наборов стикеров `StickerPack`.

</div>

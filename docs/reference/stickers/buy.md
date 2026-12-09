<div class="vk-card">

# stickers.buy

Позволяет приобрести набор стикеров за голоса или бесплатно.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. На балансе пользователя должно быть достаточно голосов, если набор платный.</span>
</div>

# Вызов метода

```csharp
var result = await api.Stickers.BuyAsync(stickerpackId: 5);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `stickerpackId` | `int` | явное значение | Идентификатор приобретаемого набора стикеров. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает объект `StickerBuyResult`, содержащий статус покупки `Success` и сообщение `Message`.

</div>

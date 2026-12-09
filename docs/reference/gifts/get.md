<div class="vk-card">

# gifts.get

Возвращает список полученных пользователем подарков.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
var giftsCollection = await api.Gifts.GetAsync(userId: 1, count: 10, offset: 0);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `userId` | `int` | `0` | Идентификатор пользователя, список подарков которого нужно получить. Если передать `0`, возвращаются подарки текущего пользователя. |
| `count` | `int` | `10` | Количество возвращаемых подарков. |
| `offset` | `int` | `0` | Смещение для выборки определенного подмножества подарков. |
| `cancellationToken` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<UserGift>`, содержащую список объектов [UserGift](/reference/models/gifts/user-gift).

</div>

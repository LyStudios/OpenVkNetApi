<div class="vk-card">

# gifts.send

Отправляет подарок одному или нескольким пользователям.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя. Отправка платных подарков списывает голоса с баланса аккаунта.</span>
</div>

# Вызов метода

```csharp
using OpenVkNetApi.Models.RequestParameters.Gifts;

var parameters = new GiftsSendParams
{
    UserIds = 1,
    GiftId = 45,
    Message = "С днём рождения!",
    Privacy = false // Подарок увидят все
};

var sendResult = await api.Gifts.SendAsync(parameters);
```

</div>

<div class="vk-card">

# Параметры

Принимает объект `GiftsSendParams` со следующими свойствами:

| Свойство C# | Тип C# | Параметр OpenVK | Начальное значение в клиенте | Описание |
| --- | --- | --- | --- | --- |
| `UserIds` | `int` | `user_ids` | `0` | ID получателя подарка. |
| `GiftId` | `int` | `gift_id` | `0` | Уникальный идентификатор подарка из каталога. |
| `Message` | `string` | `message` | `""` | Текст сообщения, прикрепляемого к подарку. |
| `Privacy` | `bool` | `privacy` | `false` | — |

[Исходник `GiftsSendParams`](https://github.com/LyStudios/OpenVkNetApi/blob/master/Models/RequestParameters/Gifts/GiftsSendParams.cs)

</div>

<div class="vk-card">

# Результат

Возвращает объект [GiftsSend](/reference/models/gifts/gifts-send), содержащий информацию об успешности перевода и списке транзакций.

</div>

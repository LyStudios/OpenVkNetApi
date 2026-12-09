<div class="vk-card">

# pay.verifyOrder

Верифицирует платежный заказ.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
bool isValid = await api.Pay.VerifyOrderAsync(appId: 1, amount: 150.0f, signature: "sha256_hash_here");
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `appId` | `int` | явное значение | Идентификатор приложения. |
| `amount` | `float` | явное значение | Сумма платежа. |
| `signature` | `string` | явное значение | Подпись платежного запроса для верификации. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает `true`, если заказ успешно прошел проверку подлинности, иначе `false`.

</div>

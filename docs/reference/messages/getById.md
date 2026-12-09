<div class="vk-card">

# messages.getById

Возвращает сообщения по их уникальным идентификаторам.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя с правами доступа к сообщениям.</span>
</div>

# Вызов метода

```csharp
var messagesCollection = await api.Messages.GetByIdAsync(messageIds: "12,13", previewLength: 0, extended: true);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `messageIds` | `string`, `IEnumerable<long>` | явное значение | Список идентификаторов сообщений, разделенных запятыми. |
| `previewLength` | `int` | `0`, явное значение | Количество символов, которое необходимо вернуть из текста сообщения (0 — вернуть весь текст). |
| `extended` | `bool` | `false`, явное значение | Возвращать ли расширенную информацию (например, профили авторов). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `fields` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает коллекцию `Collection<Message>`, содержащую список объектов [Message](/reference/models/messages/message).

</div>

Для получения расширенного ответа с профилями используйте `GetByIdWithFieldsAsync` с `UserFields`. Существующий `GetByIdAsync` возвращает `Collection<Message>`.

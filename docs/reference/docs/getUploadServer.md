<div class="vk-card">

# docs.getUploadServer

Возвращает адрес сервера для загрузки документа в коллекцию пользователя или сообщества.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
int uploadServerId = await api.Docs.GetUploadServerAsync(groupId: null);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `int?` | `null` | Идентификатор сообщества (если документ загружается в сообщество). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает идентификатор сервера для загрузки файла (`int`).

</div>

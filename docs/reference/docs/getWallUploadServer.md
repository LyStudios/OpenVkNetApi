<div class="vk-card">

# docs.getWallUploadServer

Возвращает адрес сервера для загрузки документа, который планируется прикрепить к записи на стене.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

# Вызов метода

```csharp
int uploadServerId = await api.Docs.GetWallUploadServerAsync(groupId: null);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `groupId` | `int?` | `null` | Идентификатор сообщества (если документ загружается на стену сообщества). |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает идентификатор сервера для загрузки файла (`int`).

</div>

<div class="vk-card">

# photos.getById

Возвращает информацию о фотографиях по их идентификаторам.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
var photosList = await api.Photos.GetByIdAsync(
    photos: "1_100,1_101",
    extended: true,
    photoSizes: false
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `photos` | `string` | явное значение | Идентификаторы фотографий, разделенные запятыми, в формате `owner_id_photo_id`. |
| `extended` | `bool` | `false` | Возвращать ли дополнительную информацию (лайки, теги и др.). |
| `photoSizes` | `bool` | `false` | Возвращать ли доступные размеры для фотографий. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |

</div>

<div class="vk-card">

# Результат

Возвращает список `List<Photo>`, содержащий объекты фотографий [Photo](/reference/models/photos/photo).

</div>

# Загрузка нескольких фото в альбом

`Photos.UploadAlbumPhotosAsync` получает адрес загрузки через `photos.getUploadServer`, отправляет от одного до пяти файлов и сохраняет их через `photos.save`. Требуется авторизация и право записи в выбранный альбом.

```csharp
using System;
using System.IO;

using (var first = File.OpenRead("first.png"))
using (var second = File.OpenRead("second.png"))
{
    var photos = await api.Photos.UploadAlbumPhotosAsync(new[]
    {
        Tuple.Create<Stream, string>(first, "first.png"),
        Tuple.Create<Stream, string>(second, "second.png")
    }, albumId: 1);

    Console.WriteLine(photos.Items.Count);
}
```

Метод возвращает `Collection<Photo>` с фото, которые сервер сохранил. Для загрузки передаются multipart-поля `photo1`–`photo5`. Обёртка освобождает переданные потоки после отправки. Для больших подборок разбейте файлы на отдельные вызовы.

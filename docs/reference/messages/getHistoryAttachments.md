<div class="vk-card">

# messages.getHistoryAttachments

Возвращает материалы диалога (вложения: фотографии, видео, документы, аудио и ссылки).

# Вызов метода

```csharp
var attachments = await api.Messages.GetHistoryAttachmentsAsync(
    peerId: 2000000001,
    mediaType: "photo",
    count: 30
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `peerId` | `long` | явное значение | Идентификатор диалога/беседы. |
| `mediaType` | `string` | `"photo"`, явное значение | — |
| `startFrom` | `string` | `""`, явное значение | Курсор пагинации для получения следующей страницы результатов. |
| `count` | `int` | `30`, явное значение | — |
| `photoSizes` | `bool` | `false`, явное значение | — |
| `fields` | `UserFields` | `UserFields.None`, явное значение | — |
| `groupId` | `long` | `0`, явное значение | — |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `extended` | `int?` | явное значение | — |
| `preserveOrder` | `int?` | явное значение | — |
| `maxForwardsLevel` | `int?` | явное значение | — |
| `userId` | `long?` | явное значение | — |
| `chatId` | `long?` | явное значение | — |
| `domain` | `string` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `ExtendedCollection<HistoryAttachmentItem>`, содержащий список элементов `Items`, профили `Profiles`, группы `Groups` и маркер следующей страницы `NextFrom`.

</div>

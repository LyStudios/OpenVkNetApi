<div class="vk-card">

# Объект Doc (Документ)

Представляет собой загруженный файл (документ) в OpenVK.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Id** <br> `int` | Уникальный идентификатор документа (JSON-ключ `id`). |
| **Did** <br> `int?` | Устаревший псевдоним `Id`, возвращаемый OpenVK (JSON-ключ `did`). |
| **OwnerId** <br> `int` | Идентификатор владельца документа; в OpenVK может содержать виртуальный ID, см. `TrueOwnerId` (JSON-ключ `owner_id`). |
| **TrueOwnerId** <br> `int?` | Реальный идентификатор владельца документа в OpenVK или `0`, если скрыт (JSON-ключ `true_owner_id`). |
| **Title** <br> `string` | Название документа (JSON-ключ `title`). |
| **Size** <br> `long` | Размер файла в байтах (JSON-ключ `size`). |
| **Extension** <br> `string` | Расширение файла, например `txt`, `zip`, `pdf` (JSON-ключ `ext`). |
| **Url** <br> `string` | Прямая ссылка для скачивания документа (JSON-ключ `url`). |
| **Date** <br> `long` | Время загрузки документа в формате Unix time (JSON-ключ `date`). |
| **Type** <br> `int` | Числовой тип документа — текст, архив, изображение и т.д. (JSON-ключ `type`). |
| **IsHidden** <br> `int` | Флаг скрытости документа (JSON-ключ `is_hidden`). |
| **IsLicensed** <br> `int` | Флаг лицензированного документа (JSON-ключ `is_licensed`). |
| **IsUnsafe** <br> `int` | Флаг небезопасного документа (JSON-ключ `is_unsafe`). |
| **FolderId** <br> `int` | Идентификатор папки документа (JSON-ключ `folder_id`). |
| **AccessKey** <br> `string` | Ключ доступа для приватных документов (JSON-ключ `access_key`). |
| **Preview** <br> [DocPreview](/reference/models/docs/doc-preview) | Данные предпросмотра документа — изображения или видео (JSON-ключ `preview`). |
| **Tags** <br> `List<string>` | Список тегов, присвоенных документу (JSON-ключ `tags`). |
| **CanManage** <br> `bool?` | Может ли текущий пользователь управлять документом или удалить его (JSON-ключ `can_manage`). |
| **PrivateUrl** <br> `string` | Приватная прямая ссылка для доступа к документу в OpenVK (JSON-ключ `private_url`). |

</div>

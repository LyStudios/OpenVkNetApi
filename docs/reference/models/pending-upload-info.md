<div class="vk-card">

# Объект PendingUploadInfo (Информация о незавершённой загрузке)

Описывает незавершённую (несохранённую) загрузку файла, возвращаемую OpenVK в списке `PendingUploads` объекта [ApiError](/reference/models/api-error) при превышении квоты загрузок (HTTP 507).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **UploadId** <br> `string` | Идентификатор незавершённой загрузки (JSON-ключ `upload_id`). |
| **Filename** <br> `string` | Исходное имя загруженного файла (JSON-ключ `filename`). |
| **Size** <br> `long` | Размер загруженного файла в байтах (JSON-ключ `size`). |
| **AgeHours** <br> `double` | Время существования незавершённой загрузки в часах (JSON-ключ `age_hours`). |
| **UploadedAt** <br> `string` | Строка с датой и временем загрузки (JSON-ключ `uploaded_at`). |

</div>

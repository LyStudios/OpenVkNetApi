<div class="vk-card">

# Объект ExecuteCallError (Ошибка вызова в VKScript)

Представляет ошибку отдельного API-вызова внутри сценария VKScript (`execute`). Наследуется от [ApiError](/reference/models/api-error).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Method** <br> `string` | Имя метода API, вызов которого завершился ошибкой внутри VKScript (`method`). |

Помимо собственного поля `Method`, класс наследует все поля модели [ApiError](/reference/models/api-error): `ErrorCode` (`int`), `ErrorMessage` (`string`), `Error` (`string`), `ErrorDescription` (`string`), `ValidationType` (`string`), `ValidationSid` (`string`), `PhoneMask` (`string`), `RedirectUri` (`string`), `ValidationResend` (`string`), `PendingUploads` (`List<PendingUploadInfo>`) и `RequestParams` (`List<RequestParam>`).

</div>

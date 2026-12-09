<div class="vk-card">

# Объект ApiError (Ошибка API)

Представляет собой модель ошибки, возвращаемую сервером OpenVK в случае неуспешного запроса к API или ошибки авторизации (OAuth / 2FA).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **ErrorCode** <br> `int` | Числовой код ошибки API (JSON-ключ `error_code`). |
| **ErrorMessage** <br> `string` | Сообщение с описанием причины возникновения ошибки (JSON-ключ `error_msg`). |
| **Error** <br> `string` | Строковый код ошибки авторизации / OAuth / 2FA (JSON-ключ `error`, например, `need_validation`, `invalid_grant`). |
| **ErrorDescription** <br> `string` | Текстовое описание ошибки авторизации или 2FA (JSON-ключ `error_description`). |
| **ValidationType** <br> `string` | Механизм проверки (валидации), запрашиваемый сервером авторизации (JSON-ключ `validation_type`). |
| **ValidationSid** <br> `string` | Идентификатор сессии валидации, возвращаемый сервером авторизации (JSON-ключ `validation_sid`). |
| **PhoneMask** <br> `string` | Маскированный номер телефона, возвращаемый при двухфакторной проверке (JSON-ключ `phone_mask`). |
| **RedirectUri** <br> `string` | URL перенаправления, возвращаемый при двухфакторной проверке (JSON-ключ `redirect_uri`). |
| **ValidationResend** <br> `string` | Канал повторной отправки кода подтверждения при двухфакторной проверке (JSON-ключ `validation_resend`). |
| **PendingUploads** <br> `List<PendingUploadInfo>` | Список незавершённых загрузок ([PendingUploadInfo](/reference/models/pending-upload-info)), возвращаемый при превышении квоты загрузок (HTTP 507, JSON-ключ `pending_uploads`). |
| **RequestParams** <br> `List<RequestParam>` | Список параметров запроса ([RequestParam](/reference/models/request-param)), которые привели к ошибке (JSON-ключ `request_params`). |

</div>

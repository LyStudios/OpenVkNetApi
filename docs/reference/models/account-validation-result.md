<div class="vk-card">

# Объект AccountValidationResult (Результат проверки учётной записи)

Модель ответа на запрос проверки учётной записи [`auth.validateAccount`](/reference/auth/validateAccount).

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **FlowName** <br> `string` | Название требуемого сценария аутентификации (JSON-ключ `flow_name`, например, `need_password`). |
| **FlowNames** <br> `List<string>` | Список поддерживаемых сценариев аутентификации (JSON-ключ `flow_names`, например, `["password"]`). |
| **NextStep** <br> [AccountValidationNextStep](/reference/models/account-validation-next-step) | Следующий шаг аутентификации, возвращаемый, если учётная запись существует (JSON-ключ `next_step`). |
| **Sid** <br> `string` | Идентификатор сессии валидации (JSON-ключ `sid`). |
| **IsEmail** <br> `bool?` | Указывает, распознан ли переданный логин как адрес электронной почты (JSON-ключ `is_email`). |
| **IsPhone** <br> `bool?` | Указывает, распознан ли переданный логин как номер телефона (JSON-ключ `is_phone`). |
| **Login** <br> `string` | Строка логина, проверенная сервером (JSON-ключ `login`). |

</div>

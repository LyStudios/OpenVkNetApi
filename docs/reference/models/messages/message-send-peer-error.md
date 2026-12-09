<div class="vk-card">

# Объект MessageSendPeerError (Ошибка отправки сообщения получателю)

Представляет ошибку, возвращенную для конкретного получателя в объекте [MessageSendPeerResult](/reference/models/messages/message-send-peer-result) при вызове `messages.send`.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Code** <br> `int` | Код ошибки (`code`; при отсутствии также автоматически заполняется из `error_code`). |
| **Description** <br> `string` | Текстовое описание ошибки от сервера (`description`; при отсутствии также автоматически заполняется из `error_msg`). |
| **RequestParams** <br> `List<RequestParam>` | Необязательный список параметров запроса [RequestParam](/reference/models/request-param), возвращаемый в обертках ошибок OpenVK-IM (`request_params`). |

</div>

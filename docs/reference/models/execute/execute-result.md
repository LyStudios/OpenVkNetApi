<div class="vk-card">

# Объект ExecuteResult (Результат выполнения VKScript)

Представляет результат выполнения сценария VKScript методом `execute` вместе со списком ошибок вложенных вызовов API.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Response** <br> `JToken` | Значение, возвращённое сценарием VKScript (`response`). |
| **Errors** <br> `List<ExecuteCallError>` | Список ошибок ([ExecuteCallError](/reference/models/execute/execute-call-error)), возникших при вызовах API внутри сценария (`execute_errors`). |
| **Fo** <br> `JToken` | Необязательный объект `fo`, возвращаемый обработчиком `execute` в OpenVK при наличии (`fo`). |

</div>

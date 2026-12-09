<div class="vk-card">

# Объект MessagesDiffChangedObjects (Измененные объекты в Diff)

Представляет блок `changed_objects` в ответе [MessagesDiff](/reference/models/messages/messages-diff) метода `messages.getDiff`, содержащий измененные, удаленные сущности и обновления контактов.

</div>

<div class="vk-card">

# Поля объекта

| Поле / Тип | Описание |
| :--- | :--- |
| **Items** <br> `List<JToken>` | Список измененных объектов (`items`). |
| **DeleteItems** <br> `List<JToken>` | Список удаленных объектов (`delete_items`). |
| **DropContacts** <br> `List<JToken>` | Список идентификаторов удаленных контактов (`drop_contacts`). |
| **ContactsLastUpdate** <br> `long` | Временная метка последнего обновления списка контактов (`contacts_last_update`). |

</div>

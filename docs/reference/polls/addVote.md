<div class="vk-card">

# polls.addVote

Отдает голос текущего пользователя за выбранные варианты ответа в опросе.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
int result = await api.Polls.AddVoteAsync(
    pollId: 45,
    answerIds: new[] { 101, 102 }
);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `pollId` | `int` | явное значение | Идентификатор опроса. |
| `answerIds` | `IEnumerable<int>` | явное значение | Идентификаторы выбранных вариантов ответа. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `ownerId` | `long?` | явное значение | — |
| `answerId` | `int` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного сохранения голоса, иначе `0`.

</div>

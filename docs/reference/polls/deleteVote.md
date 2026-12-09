<div class="vk-card">

# polls.deleteVote

Снимает голос текущего пользователя с опроса.

<div class="vk-warning">
  <span>💡 Для вызова этого метода требуется авторизация пользователя.</span>
</div>

## Вызов метода

```csharp
int result = await api.Polls.DeleteVoteAsync(pollId: 45);
```

</div>

<div class="vk-card">

# Параметры

| Параметр C# | Тип C# | Значение по умолчанию в клиенте | Описание |
| --- | --- | --- | --- |
| `pollId` | `int` | явное значение | Идентификатор опроса, с которого нужно снять голос. |
| `ct` | `CancellationToken` | `default` | Отмена операции. |
| `ownerId` | `long?` | явное значение | — |
| `answerId` | `long?` | явное значение | — |

</div>

<div class="vk-card">

# Результат

Возвращает `1` в случае успешного удаления голоса, иначе `0`.

</div>

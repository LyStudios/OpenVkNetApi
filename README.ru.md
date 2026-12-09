# OpenVkNetApi

[Read in English](README.md)

[![Documentation](https://img.shields.io/badge/docs-website-brightgreen.svg?style=flat-square)](https://lystudios.github.io/OpenVkNetApi/)
[![NuGet Version](https://img.shields.io/nuget/v/OpenVkNetApi.svg?style=flat-square)](https://www.nuget.org/packages/OpenVkNetApi/)
[![Target Framework](https://img.shields.io/badge/.NET%20Standard-1.1-blue.svg?style=flat-square)](https://learn.microsoft.com/en-us/dotnet/standard/net-standard)
[![License](https://img.shields.io/github/license/LyStudios/OpenVkNetApi.svg?style=flat-square)](LICENSE)

Полностью асинхронная C#/.NET библиотека для работы с **OpenVK API**. Спроектирована для высокой производительности и удобства использования, нацелена на `.NET Standard 1.1` для максимальной совместимости между различными платформами (включая .NET Framework, .NET Core, Xamarin и Unity).

> 💡 **Ищете документацию по API?** Посетите [веб-сайт документации](https://lystudios.github.io/OpenVkNetApi/).

---

## Возможности

- Нативная версия OpenVK API `5.9999` и типизированные методы для пользователей, сообществ, сообщений и медиа.
- Вход по паролю, обработка запроса 2FA, существующий токен и опциональная Bearer-аутентификация.
- Long Poll для событий сообщений, набора текста, бесед и счётчиков непрочитанного.
- Цель `netstandard1.1` и Newtonsoft.Json 10.0.3 для совместимости с Windows Phone 8.1. Для зависимости сохраняется предупреждение `NU1903`. Библиотека ограничивает глубину разбора JSON.

[Справочник по маршрутам](docs/reference/api-coverage.md)

---

## Установка

Установите пакет через консоль NuGet Package Manager:

```bash
dotnet add package OpenVkNetApi
```

Или найдите `OpenVkNetApi` через графический менеджер пакетов NuGet в Visual Studio.

---

## Быстрый старт

### 1. Инициализация клиента и авторизация

```csharp
using OpenVkNetApi;

// Инициализация API клиента для нужного инстанса OpenVK
var api = new OpenVkApi("https://openvk.example");

// Авторизация по логину и паролю
var authInfo = await api.AuthorizeAsync("your_username", "your_password");

Console.WriteLine($"ID пользователя: {authInfo.UserId}");
```

### 2. Простой вызов API (Отправка сообщения)

```csharp
using OpenVkNetApi.Models.RequestParameters.Messages;

var messageParams = new MessagesSendParams
{
    PeerId = 12345, // ID пользователя или диалога
    Message = "Привет от OpenVkNetApi!"
};

var sentIds = await api.Messages.SendAsync(messageParams);
Console.WriteLine($"Сообщение отправлено! ID: {sentIds[0]}");
```

### 3. Использование сервиса Long Poll

Слушайте входящие сообщения и события печати текста в реальном времени:

```csharp
using System;
using System.Threading;
using OpenVkNetApi.Services;

// Инициализация сервиса (использует оптимизированный HttpClient для фонового опроса)
var longPoll = api.LongPoll;

// Подписка на события
longPoll.OnMessageNew += (sender, e) =>
{
    Console.WriteLine($"Новое сообщение от {e.Message.FromId}: {e.Message.Text}");
};

longPoll.OnUserTyping += (sender, e) =>
{
    Console.WriteLine($"Пользователь {e.UserId} пишет сообщение...");
};

longPoll.OnError += (sender, e) =>
{
    Console.WriteLine($"Ошибка Long Poll: {e.ErrorMessage}");
};

// Запуск прослушивания (Асинхронный цикл)
var cts = new CancellationTokenSource();
Console.WriteLine("Слушаем события... Нажмите Ctrl+C для выхода.");
Console.CancelKeyPress += (sender, args) =>
{
    args.Cancel = true;
    cts.Cancel();
};

using (longPoll)
using (cts)
{
    await longPoll.StartAsync(cts.Token);
}
```

---

## Лицензия

Этот проект распространяется под лицензией MIT — подробности см. в файле [LICENSE](LICENSE).

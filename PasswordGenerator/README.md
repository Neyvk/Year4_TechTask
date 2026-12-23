# PasswordGenerator

Консольная программа на C# / .NET 10 для генерации случайных паролей длиной от 4 до 128 символов.

![.NET 10](https://img.shields.io/badge/.NET-10-blue) ![C# 14](https://img.shields.io/badge/C%23-14-purple) [![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

## Возможности

- принимает длину пароля от 4 до 128;
- использует буквы верхнего и нижнего регистра, цифры и специальные символы;
- применяет `RandomNumberGenerator` из `System.Security.Cryptography`;
- обрабатывает нечисловой ввод и значения вне диапазона без аварийного завершения.

## Системные требования

- Windows, Linux или macOS;
- .NET 10 SDK для запуска из исходников;
- клавиатура и терминал.

## Установка и запуск

Из исходного кода:

```bash
dotnet run --project PasswordGenerator.csproj
```

Готовый файл после сборки:

```bash
dotnet build -c Release
bin/Release/net10.0/PasswordGenerator.exe
```

Кроссплатформенный запуск готовой сборки:

```bash
dotnet bin/Release/net10.0/PasswordGenerator.dll
```

## Использование

Введите целое число от 4 до 128 после запроса `Длина (4-128):` и нажмите Enter. Скопируйте пароль после `Пароль:`. При ошибке прочитайте сообщение и запустите программу повторно.

Пример:

```text
Генератор паролей
Длина (4-128): 16
Пароль: Im7^oEQ]&ep)V?RL
```

## Структура проекта

```text
PasswordGenerator/
├── Program.cs
├── PasswordGenerator.csproj
├── PasswordGenerator.sln
├── LICENSE
└── docs/
    ├── README.md
    ├── ТЗ_генератор_паролей.docx
    ├── Руководство_пользователя.docx
    ├── diagrams.md
    ├── diagrams/
    │   ├── class-diagram.drawio
    │   ├── class-diagram.png
    │   ├── sequence-diagram.drawio
    │   └── sequence-diagram.png
    └── images/
```

## Документация

| Документ | Ссылка |
|---|---|
| Техническое задание | [ТЗ](docs/ТЗ_генератор_паролей.docx) |
| Руководство пользователя | [Руководство](docs/Руководство_пользователя.docx) |
| Диаграммы | [Mermaid-диаграммы](docs/diagrams.md) |
| Исходники и PNG диаграмм | [docs/diagrams](docs/diagrams/) |
| Полная страница документации | [docs/README.md](docs/README.md) |

## Лицензия

[MIT License](LICENSE)

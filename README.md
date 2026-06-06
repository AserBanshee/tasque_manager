# 📋 Task Manager — WPF Application

Простой, красивый менеджер задач на WPF / .NET 8.

## 🚀 Требования

| | |
|---|---|
| .NET SDK | **8.0+** (Windows) |
| ОС | Windows 10 / 11 |
| IDE | Visual Studio 2022 / Rider / VS Code |

## 📦 Запуск

### Через .NET CLI
```bash
cd TaskManager
dotnet run
```

### Через Visual Studio 2022
1. Открыть `TaskManager.sln`
2. Нажать `F5` или кнопку **Run**

### Публикация (exe без установки)
```bash
cd TaskManager
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```
Готовый `TaskManager.exe` появится в папке `bin\Release\net8.0-windows\win-x64\publish\`.

## 🗂 Структура проекта

```
TaskManager/
├── TaskManager.sln
└── TaskManager/
    ├── App.xaml / App.xaml.cs
    ├── Models/
    │   └── TaskItem.cs          # Модель задачи (INotifyPropertyChanged)
    ├── ViewModels/
    │   └── MainViewModel.cs     # ViewModel (MVVM): команды, коллекция, счётчики
    ├── Converters/
    │   └── Converters.cs        # Bool → Strikethrough / Opacity
    └── Views/
        ├── MainWindow.xaml      # UI-разметка
        └── MainWindow.xaml.cs   # Code-behind (Enter key)
```

## ✨ Функционал

| Возможность | Описание |
|---|---|
| ➕ Добавление | Поле ввода + кнопка **или** клавиша `Enter` |
| ✅ Выполнение | CheckBox — текст зачёркивается, задача «тускнеет» |
| 🗑 Удаление | Кнопка появляется при наведении мыши на задачу |
| 📊 Статистика | Панель «Всего / Активных / Выполнено» обновляется в реальном времени |
| 📭 Пустой список | Дружелюбная заглушка, когда задач нет |

## 🏗 Архитектура

Проект следует паттерну **MVVM**:

- **Model** (`TaskItem`) — данные задачи + `INotifyPropertyChanged`
- **ViewModel** (`MainViewModel`) — бизнес-логика, `ObservableCollection`, `RelayCommand`
- **View** (`MainWindow.xaml`) — чистый XAML без логики (только Enter-хоткей в code-behind)
- **Converters** — `BoolToStrikethroughConverter`, `BoolToOpacityConverter`

Привязка данных через `{Binding}`, обновление UI автоматическое.

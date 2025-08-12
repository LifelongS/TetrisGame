# TetrisGame (WPF-приложение)

## Описание:
Проект реализует игру "Тетрис" с использованием Windows Presentation Foundation (WPF) на языке C#.
Используется архитектура с разделением на слои:
- Domain (модели и логика игры)
- Application (игровой движок)
- Presentation (интерфейс WPF, MVVM)

## Как запустить:
1. Убедитесь, что установлена **Visual Studio 2019** или **Visual Studio 2022**
2. Убедитесь, что установлена поддержка **.NET Framework 4.7.2**
   - Установить можно через "Visual Studio Installer" → "Individual components" → ".NET Framework 4.7.2 targeting pack"
3. Откройте файл `TetrisGame.sln` (решение проекта)
4. Убедитесь, что стартовый проект — `TetrisGame.Presentation`
5. Нажмите `F5` или выберите `Debug → Start Debugging`

## Версия платформы:
- Target Framework: **.NET Framework 4.7.2**
- Версия среды выполнения CLR: **v4.0.30319.42000**

## Структура проекта:
- `TetrisGame.Domain/` — игровая логика, модели
- `TetrisGame.Application/` — обработка геймплея
- `TetrisGame.Presentation/` — UI (XAML, MVVM)
- `TetrisGame.sln` — файл решения для Visual Studio

## Автор:
<LifelongS>

## Примечание:
Проект рассчитан на запуск в Visual Studio и не предназначен для публикации как standalone-приложение.

# Отчёт по проекту «Угадай число»

Тема: демонстрация практического применения SOLID в консольной игре.

### Что реализовано:

- игра генерирует случайное число;
- пользователь угадывает с подсказками "больше/меньше";
- диапазон чисел и число попыток задаются через `appsettings.json`;
- проект разделён на слои `Domain` / `Application` / `Infrastructure`;
- `Program.cs` используется как корень композиции.

### Что сделано по каждому принципу

#### S — SRP, Принцип единственной ответственности

Разделены роли классов:

- `Application/GameEngine.cs` — только сравнение догадки с загаданным числом;
- `Application/GameSession.cs` — только сценарий игры (цикл попыток, ветвление, реакции);
- `Infrastructure/Config/JsonGameSettingsProvider.cs` — только загрузка настроек;
- `Infrastructure/Console/ConsoleInputReader.cs` — только чтение ввода;
- `Infrastructure/Console/ConsoleOutputWriter.cs` — только вывод;
- `Infrastructure/Random/RandomNumberGenerator.cs` — только генерация числа.

#### O — OCP, Принцип открытости/закрытости

Расширяемость сделана через интерфейсы:

- `INumberGenerator`, `IInputReader`, `IOutputWriter`, `IGameSettingsProvider`, `IGameEngine`, `IGameSession`.

Чтобы добавить новый способ ввода/вывода или источник настроек, 
достаточно добавить новую реализацию интерфейса. 
Основной сценарий в `GameSession` не требуется переписывать.

#### L — LSP, Принцип подстановки Лисков

`GameSession` работает с абстракциями и не зависит от конкретных реализаций.  
Любая корректная реализация интерфейсов (`IInputReader`, `IOutputWriter`, `INumberGenerator`, `IGameEngine`, `IGameSettingsProvider`) может быть подставлена
без изменения логики сценария и без поломки контракта.

#### I — ISP, Принцип разделения интерфейса

Сделаны узкие интерфейсы с минимальными обязанностями:

- `IInputReader` — только `ReadLine`;
- `IOutputWriter` — только `WriteLine`;
- `INumberGenerator` — только `Next`;
- `IGameEngine` — только `EvaluateGuess`;
- `IGameSettingsProvider` — только `Load`;
- `IGameSession` — только `Run`.

Классы не вынуждены реализовывать лишние методы.

#### D — DIP, Принцип инверсии зависимостей

Высокоуровневый модуль `GameSession` зависит от интерфейсов, а не от конкретных классов.
Конкретные зависимости собираются в `Program.cs` и передаются через конструктор
(ручная DI-композиция).


## Затраченное время: 
Весь вечер + день 


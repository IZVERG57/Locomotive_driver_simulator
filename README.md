# UNRAILED

## English

### Description
UNRAILED is a first-person exploration and puzzle game developed in Unity. The player takes on the role of a train operator (or mechanic) who must prepare a train for departure. The objective is to navigate the environment, gather necessary tools and items, and interact with various train components to ensure everything is in working order.

### Installation
1. **Clone the repository**:
   ```bash
   git clone <repository-url>
   ```
2. **Open Unity Hub**: Ensure you have Unity Hub installed.
3. **Add Project**: Click "Add" and select the root folder of the cloned repository.
4. **Open Project**: Open the project using Unity Editor version **2022.3.4f1** (or a compatible version).

### Controls
- **W, A, S, D**: Move character.
- **Space**: Jump.
- **Mouse**: Look around.
- **E**: Pick up item (Weapon, Water, Oil, etc.).
- **Q**: Drop currently held item.
- **F**: Interact with objects (Engines, Valves, Doors, Buttons).
- **R**: Climb ladder (when near one).

### Gameplay
The goal is to perform 4 main maintenance tasks to get the train moving.
1. **Find Items**: Locate items like "weapon", "water", "oil", and "god" scattered around the level.
2. **Interact with Components**: Use the correct items on specific components (e.g., Engine, Equipment).
3. **Fix the Train**: Interact with valves and other machinery.
4. **Launch**: Once all systems are ready (progress counter reaches 4), interact with the main control to start the train.

### Technical Details
- **Engine Version**: Unity 2022.3.4f1
- **Architecture**:
  - **Scripts** (`Assets/Scripts/`):
    - `PlayerController.cs`: Handles character movement (Rigidbody-based) and jumping.
    - `Inventory.cs`: Manages picking up and dropping items using Raycasting.
    - `move.cs`: Tracks game progress (`main` counter) and handles the train launch sequence.
    - `teleportation.cs`: Implements an infinite loop mechanic for the moving train.
  - **Scenes**: The game flow is managed through scenes like `dl` (gameplay), `Info`, and `123`.

---

## Русский

### Описание
UNRAILED — это игра-головоломка от первого лица, разработанная на Unity. Игрок выступает в роли машиниста (или механика) поезда, которому необходимо подготовить состав к отправлению. Цель состоит в том, чтобы исследовать окружение, собирать необходимые инструменты и предметы, а также взаимодействовать с различными узлами поезда, чтобы привести все системы в рабочее состояние.

### Установка
1. **Клонируйте репозиторий**:
   ```bash
   git clone <repository-url>
   ```
2. **Откройте Unity Hub**: Убедитесь, что у вас установлен Unity Hub.
3. **Добавьте проект**: Нажмите "Add" (Добавить) и выберите корневую папку клонированного репозитория.
4. **Откройте проект**: Запустите проект, используя версию Unity Editor **2022.3.4f1** (или совместимую).

### Управление
- **W, A, S, D**: Перемещение персонажа.
- **Space (Пробел)**: Прыжок.
- **Мышь**: Обзор.
- **E**: Подобрать предмет (Оружие, Вода, Масло и т.д.).
- **Q**: Выбросить текущий предмет.
- **F**: Взаимодействие с объектами (Двигатели, Вентили, Двери, Кнопки).
- **R**: Взбираться по лестнице (находясь рядом с ней).

### Игровой процесс
Цель игры — выполнить 4 основные задачи по обслуживанию, чтобы поезд тронулся.
1. **Поиск предметов**: Найдите предметы, такие как "weapon" (оружие), "water" (вода), "oil" (масло) и "god", разбросанные по уровню.
2. **Взаимодействие с компонентами**: Используйте правильные предметы на определенных узлах (например, Двигатель, Оборудование).
3. **Ремонт поезда**: Взаимодействуйте с вентилями и другими механизмами.
4. **Запуск**: Как только все системы будут готовы (счетчик прогресса достигнет 4), взаимодействуйте с главным пультом управления, чтобы запустить поезд.

### Технические детали
- **Версия движка**: Unity 2022.3.4f1
- **Архитектура**:
  - **Скрипты** (`Assets/Scripts/`):
    - `PlayerController.cs`: Отвечает за передвижение персонажа (на основе Rigidbody) и прыжки.
    - `Inventory.cs`: Управляет подбором и сбросом предметов с использованием Raycasting.
    - `move.cs`: Отслеживает прогресс игры (счетчик `main`) и запускает последовательность движения поезда.
    - `teleportation.cs`: Реализует механику бесконечного цикла для движущегося поезда.
  - **Сцены**: Игровой поток управляется через сцены, такие как `dl` (геймплей), `Info` и `123`.

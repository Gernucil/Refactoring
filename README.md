# Refactoring

Refactoring lab based on SandWars: the same gameplay systems rebuilt with a
cleaner architecture — EventBus, object pooling, ScriptableObject data,
Jobs/Burst movement, GPU skinning and path building.

> **Это портфолио-срез кода.** Сцен и ассетов нет, проект не собирается из
> клона; цель репозитория — показать архитектуру и рефакторинг, а не билд.

## Что внутри

- **События:** `EventBus`, `IEvent`, `EventsList`
- **Пулы:** `ObjectPool<T>`
- **Движение врагов:** `Enemy_Manager` → `Enemy_BuildGrid` → `Enemy_MoveJob` → `Enemy_ApplyMove`
- **Построение пути:** `Path_BuildGridGround`
- **GPU-скиннинг:** `GPUSkinnedRenderer`, `BoneIndices`
- **Игрок:** `Player_Move`, `Player_Dash`, `Player_Interaction`
- **Данные:** `Enemy_Data`, `Ore_Stats`

## Идея

SandWars писался итеративно; здесь те же механики пересобраны с упором на
читаемость и слабую связность: события вместо прямых ссылок, пулы вместо
`Instantiate/Destroy`, данные отдельно от поведения.

## Стек

Unity 6 (6000.0.68f1), C#, Unity Jobs / Burst / Collections, Git.

## Лицензия

MIT — см. [LICENSE](LICENSE).

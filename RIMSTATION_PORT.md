# Порт RimStation (C:\GitHub\rim-station-14)

Источник: ветка `origin/claude/optimistic-feynman-ut602v`. По указанию пользователя перенесено всё **до коммита 3a932839eb включительно** (b042a973d6 … 3a932839eb). Всё, что позже (Castaway, AnCo, газы, структуры с C#, рассказчик, климат, качество, письма), не переносилось.

## Перенесено
- `Resources/Prototypes/_RimStation/` (предметы, оружие, мобы, структуры, рецепты, объявления, теги).
- `Resources/Textures/_RimStation/`, `Resources/Audio/_RimStation/` (аудио ~338 МБ).
- Локаль `en-US/_RimStation/rimstation.ftl` и копия в `ru-RU/_RimStation/` (текст уже русский).
- C# в этой части ветки нет.

## Не перенесено (решения)
- `Maps/` (RimPools.yml, gameMap Rimwold) и `Resources/Maps/_RimStation/RimAtlas.yml`: карты не переносим, SH использует другую систему станций и должностей.
- `GamePreset/Rim_Presets.yml` (пресет Rimshift): зависит от игровых правил, папка GameRules в SH отключена, `BaseGameRule` не загружается.
- Правки общих файлов: тайлы (desert/grass/winter) — в SH почва намеренно «undiggable»; инструменты — у `Shovel` в SH уже есть качество Digging.

## Правки при переносе
- `tags.yml`: убраны `Digging` (tool, уже есть в `_NF`) и `SpeedLoaderRifle` (уже есть).
- `Recipes/Lathes/Recipes.yml`: убран рецепт `SolarAssemblyFlatpack` (есть в SH).
- `SalvageRadar.yml`: id `ExplorersLootRadar` → `RimSalvageRadar` (занят в `_NF`).
- `soil.yml` (граф): `HydroponicsSoil` → `hydroponicsSoil` (так в SH).

## Проверки
- Статически: пути текстур/звуков существуют, id для parent/result/prototype найдены, дублей id нет.
- YAML-линтер и тесты не запускались: сборка `Content.IntegrationTests` падает на чужом `_Horizon/ShipyardPurchaseRestrictionTest.cs` (RA0002, доступ `JobTrackingComponent.Job`), не связано с этим портом.

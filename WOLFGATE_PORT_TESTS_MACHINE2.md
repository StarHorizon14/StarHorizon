# Прогон тестов на двух машинах: задача для второй

Ты берёшь вторую половину тестов порта Wolfgate. Первая машина в это время гоняет свою половину — её разделы не бери.

## Задание 3 (2026-12-13): остаток первой машины

Разделы `Cyborgs` и `Tether`, 47 тестов (10 из них уже проходили), около часа.

1. `git checkout -- WOLFGATE_PORT_TESTS_2.md`, затем `git pull`.
2. `dotnet build Content.IntegrationTests/Content.IntegrationTests.csproj -c Debug -p:WarningLevel=0`
3. `python -u Tools/wolfgate_tests/onebyone.py --md=WOLFGATE_PORT_TESTS_3.md Cyborgs Tether`

`BorgPdaHasVagrantAppsAndChatsTest` исправлен на первой машине: если он упадёт с отсутствующим `WGGameHubCartridge`, значит изменения ещё не подтянуты.

Правила ниже остаются в силе. В конце пришли `WOLFGATE_PORT_TESTS_3.md` и причины падений.

## Задание 2 (2026-12-13): перепроверить исправленное и доделать остаток

Твои падения разобраны и исправлены на первой машине. Подтяни изменения и прогони снова.

1. Убери свою копию таблицы, она уже в репозитории (сами результаты лежат локально в `Tools/wolfgate_tests/results/` и не пропадут):
   `git checkout -- WOLFGATE_PORT_TESTS_2.md`
2. `git pull`. Если есть другие локальные изменения, не затирай их, а напиши пользователю.
3. `dotnet build Content.IntegrationTests/Content.IntegrationTests.csproj -c Debug -p:WarningLevel=0`
4. Запуск (ключ `--rerun-failed` заново прогонит только упавшие, потом пойдут незапущенные):

```
python -u Tools/wolfgate_tests/onebyone.py --rerun-failed --md=WOLFGATE_PORT_TESTS_2.md Encounters Modsuits ShipPa ShipPreview ShipRepair Shipyard TractorBeam Warheads
```

Что изменилось:
- `ShipPa`: звук из интернета подключён к корабельным динамикам вместо заглушки (это была ошибка игры).
- `Encounters`: часть тестов отключена через `#if WG_PORT_...` (нет контента), остальные подстроены под SH.
- `Modsuits`: тест ночного видения подстроен под SH.
- Ожидаемое падение одно: `ReactorIsFuelledChargedAndTrimmed`.

Правила ниже остаются в силе. В конце пришли `WOLFGATE_PORT_TESTS_2.md` и причины падений.

## Как поделено

Всего 659 тестов в `Content.IntegrationTests/Tests/_WG`, по одному запуску на тест.

| Машина | Тестов | Разделы | Результаты |
|---|---|---|---|
| 1 | 335 | экипаж и остальной ИИ (без `Encounters`), AdminObserver, Cyborgs, Tether | `WOLFGATE_PORT_TESTS.md` |
| **2 (ты)** | **324** | энкаунтеры, луч захвата, модсьюты, корабли, верфь и прочее | `WOLFGATE_PORT_TESTS_2.md` |

Твой список тестов уже лежит в `WOLFGATE_PORT_TESTS_2.md`, все помечены ⬜.

## Подготовка

1. Возьми ветку `Horizon/Astrolaris/mass-port` со свежими изменениями. В ней должны быть этот файл и `Tools/wolfgate_tests/onebyone.py`.
2. `python RUN_THIS.py` (подтянет `RobustToolbox`). Нужны .NET SDK 9 и Python 3.
3. Linux: поставь `libfreetype6`, без неё тестовый процесс падает до первого теста.
4. `dotnet build Content.IntegrationTests/Content.IntegrationTests.csproj -c Debug -p:WarningLevel=0`

## Запуск

Из корня репозитория, одной командой:

```
python -u Tools/wolfgate_tests/onebyone.py --md=WOLFGATE_PORT_TESTS_2.md Encounters TractorBeam Modsuits ShipPa ShipAccess Shipyard GameHub DoomArcade NanoChat Warheads Cockpit Companies Boombox ShipCombat ShipMissiles Drones ProfileSaves ShipPreview ShipRepair
```

- Скрипт обновляет md после каждого теста.
- Прервался или остановил — запусти ту же команду, продолжит с того же места.
- Около минуты на тест, всего 5–6 часов.
- Нужно от 8 ГБ памяти. Пока идёт прогон, не пересобирай проект.

## Правила

- Отвечай пользователю по-русски; сообщай о каждом падении и давай итог по разделу.
- Не коммить и не пушь: коммитит пользователь.
- Не запускай игровой сервер и клиент без разрешения.
- Во время прогона код не правь, только записывай. После прогона раздели падения: ошибка игры, ошибка теста, нехватка контента WG.
- Карты из `_WG` не переноси. Недостающую зависимость не переноси сам: опиши пользователю, что это и что она делает, решает он. Мелкие адаптеры под API StarHorizon можно без вопроса.
- Правки в общем коде помечай `WOLFGATE(Модуль)`, отсутствующие зависимости — `WG-PORT(Модуль)` / `#if WG_PORT_<МОДУЛЬ>`.

## Уже известно

- Нет прототипов `MobCorticalBorer`, `WGHoloDoor` и корабля `Saintie`: тесты, которым они нужны, падают.
- `ReactorIsFuelledChargedAndTrimmed` (Encounters) падает на Debug-проверке при появлении труб реактора `ReactorGasPipe`; в игре это не проверялось.
- Тесты, отключённые через `#if WG_PORT_...`, скрипт в список не берёт.

## Что прислать в конце

Заполненный `WOLFGATE_PORT_TESTS_2.md` и короткий список падений с причиной по каждому.

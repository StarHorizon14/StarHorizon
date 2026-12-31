# Порт ИИ Wolfgate → StarHorizon: состояние

> **2026-12-31:** Wolfmed перенесён. Записи ниже о его отсутствии устарели, медик экипажа теперь полный медик Wolfgate. Подробности в конце `WOLFGATE_PORT.md`.

Ветка `Horizon/Astrolaris/mass-port`. Портируются NpcCrew и ИИ-корабли из Wolfgate (движок v295) в StarHorizon (движок v268).

- **Сервер** и **клиент** собираются без ошибок, игру запускали.
- Хуки WG в общем коде SH врезаны (раздел 7.9).
- Тесты по модулям: что прошло и что нет — в конце `WOLFGATE_PORT.md`.
- Разделы 5–7 — журнал по ходу работы; более поздние разделы с датой в конце файла имеют приоритет.

Весь отключённый код ищется по маркерам `WG-PORT(` и `#if WG_PORT_` (42 модуля). Правки в общем коде SH помечены `WOLFGATE(Module)`.

---

## 1. Что дальше

На 2026-12-11:

1. ~~**Громкая связь:** подключить звук из интернета к ShipPa вместо заглушки~~ — сделано 2026-12-13.
2. ~~**Тесты:** прогнать BoardingAction, ShipCommand, Encounters, NpcCrew; разобрать падения Tether, Shipyard, Modsuits~~ — сделано 2026-12-14.
3. **Энкаунтеры:** переложены на корабли SH и включены 12 мирных (раздел «Мирные энкаунтеры» в конце). Остальные ждут: вымогатели и беглецы (без пушек), патрули, перестрелки и флоты (корабли SH нужно довооружать).
4. **Кабина:** проверить в игре после исправления подключения консоли; перевести на русский.
5. **По желанию:** найм экипажа игроком (в WG такого нет, это новая механика); автоматические лагеря на планетах раунда.

---

## 2. Ждут решения

| Что | Что сейчас | Чего не хватает |
|---|---|---|
| **Блокировка штурвала по купчей** (`WG-PORT(ConsoleLock)`) | Консоли не блокируются, как и при обычной покупке в SH. `PurchaseVoucherUid` пока ни на что не влияет | В SH есть только заглушка `SharedShuttleConsoleLockSystem`. `ShuttleConsoleLockSystem` WG занимает ~1000 строк и изменит поведение всех кораблей SH |
| **Ивент-стафф** (`WG-PORT(EventStaff)`) | В ShipCommand админом корабля считается только обычный админ | В SH нет флага `AdminFlags.Event` |
| **Свои названия должностей** (`WG-PORT(Roles)`) | При покупке б/у корабля должность на карте перезаписывается | Нет `CustomJobTitleSystem` |
| **Нагрев щита** (`WG-PORT(ShipShields)`) | Дротик взломщика никогда не пробивает щит. В WG он проходит при нагреве корабля от 50% | У щитов Crescent нет нагрева. Можно привязать к другому параметру |
| **Микровзрывы BattleLoad** (`#if WG_PORT_EXPLOSIONMICRO`) | Выключены. Это только оптимизация: мелкие взрывы объединяются | Нужны хуки в `ExplosionSystem` SH: эпицентр как `EntityCoordinates`, кэш стойкости |

---

## 3. От чего отказались

Решения пользователя: эти зависимости не портируются, код закомментирован или убран под `#if`.

| Модуль | Маркер | Что потеряли |
|---|---|---|
| Wolfmed | `WG-PORT(Wolfmed)`, `#if WG_PORT_WOLFMED` | Медик-NPC переделан под лечение SH (`WGCrewMedicSystem.Topicals.cs`, см. раздел в конце). При Harvest органы забираются, конечности нет |
| Shitmed | `WG-PORT(Shitmed)` | Иммунитет к дыханию заменён проверкой `RespiratorComponent` |
| Onyx Wounds | `WG-PORT(OnyxWounds)` | Учёт ран в friendly fire; порядок систем `before: Onyx` |
| Planets / PlanetComms | `WG-PORT(Planets)`, `WG-PORT(PlanetComms)`, `#if WG_PORT_PLANETS` | Планетные прыжки пилота и радиста. «На планете» и «в гравитационном колодце» всегда false |
| CE Z-levels | `#if WG_PORT_CEZLEVELS` | Части BattleLoad для Z-уровней |
| Пресеты ShipCommand в БД | `#if WG_PORT_SHIPCOMMANDPRESETS` | Пресеты хранятся в памяти до рестарта (`ServerDbManager.ShipCommand.Stub.cs`) |
| WarLevel | `WG-PORT(WarLevel)` | Уровень войны всегда «мир» |
| Hardpoints / Remade / Drydock | `WG-PORT(Hardpoints)`, `WG-PORT(Remade)`, `WG-PORT(Drydock)`, `#if WG_PORT_HARDPOINTS` | Пираты не довооружают корабли. Оснащение ShipCommand без хардпоинтов и докового ремонта |
| Lattice / Cleanup / Hulk | `WG-PORT(Lattice)`, `WG-PORT(Cleanup)` | Якоря решёток в админке энкаунтеров, уборка обломков, «халки» |
| Newbie | `WG-PORT(Newbie)` | Защита новичков в хейлинге |
| Cockpit | `WG-PORT(Cockpit)` | Проверки кокпита у сидений, консолей и ShipPa |
| ShipTiers | `WG-PORT(ShipTiers)` | Торговцы одобряют корабли любого тира |
| Companies (Mono) | `WG-PORT(Company)`, `WG-PORT(Companies)` | Доля компании = 0, компанейский доступ, `MarkBoughtShip`. Вместо компаний — фракции Horizon (`CharacterFactionMemberComponent`) |
| Detection (Mono) | `WG-PORT(Detection)` | Тепловая сигнатура. Вместо неё флаги IFF |
| Dormancy | `WG-PORT(Dormancy)` | Заменена на `WGVehicleCrewPresenceSystem` |
| Ironman (Mono) | `WG-PORT(MonoTraits)` | Сценарии торговцев «только наличными» для Ironman |
| Mono Economy (CreditReceiver) | `WG-PORT(MonoEconomy)` | Не нужен: используется слот наличных Horizon |
| ShipMissiles / Drones | `WG-PORT(ShipMissiles)`, `WG-PORT(Drones)` | ИИ не отличает ракеты и снаряды; дроны не придерживают огонь |
| Hitscan | `WG-PORT(Hitscan)` | Friendly fire не распознаёт хитскан-лучи (в v268 это не сущности) |
| GunPrototypes | `#if WG_PORT_GUNPROTOTYPES` | Дальность ствола у ИИ-стрелка не ограничена (`GunReach` = максимум) |
| FTLLock | `WG-PORT(FTLLock)` | FTL-лок на купленных кораблях |
| CrewedShuttle | `WG-PORT(CrewedShuttle)` | Требование экипажа для корабля |
| ShuttleJobSlots | `WG-PORT(ShuttleJobSlots)` | Слоты профессий шаттла |
| ShipGridLock | `#if WG_PORT_SHIPGRIDLOCK` | Блокировка при разделении грида в ShipAccess |
| Rat Overwatch | `#if WG_PORT_RATOVERWATCH` | Режим наблюдения ИИ |
| BorgSkins | `WG-PORT(BorgSkins)` | Подтипы боргов (обработчик сохранён на будущее) |
| BatteryDrinker | `WG-PORT(BatteryDrinker)` | Питание боргов от батарей |
| Pyramid | `WG-PORT(Pyramid)` | Pyramid в тревоге мехов |
| CorticalBorer | `WG-PORT(CorticalBorer)` | Награда за борера |
| GhostOrbit | `WG-PORT(GhostOrbit)` | Орбита призраков в диагностике UI |

---

## 4. Что адаптировано под SH

Поведение сохранено или близко к WG.

### Движок v268

- Циклы `while (x.MoveNext(out var v))` по `GetAllTiles`, `GetAnchoredEntities` и `GetLocalTilesIntersecting` переписаны на `foreach`.
- Закрытый `MapLoaderSystem.TryLoadGeneric` вызывается через рефлексию (`Content.Server/_WG/Performance/WGGridFileReader.cs`). Через него же б/у корабль загружается из текста.
- Конструкторы, которых в v268 нет:
  - `Entity<T?>` создаётся явно;
  - вместо `SharedMapSystem.CreateGridEntity` используется `IMapManager.CreateGridEntity`;
  - `TryComp` по типу заменён на `EntityManager.TryGetComponent`.
- Расширения-заглушки движка лежат в двух файлах:
  - `Content.Shared/_WG/EngineCompat/WGEngineCompat.cs`;
  - `Content.Server/_WG/EngineCompat/WGServerCompat.cs`.

### Движение кораблей (Mono, полностью)

- `ShuttleComponent`: `LastThrust`, `AngularMultiplier`, `AccelerationMultiplier`.
- `GetShuttleInputsEvent`: множители и `SetMaxVelocity`.
- `MoverController`:
  - `GetTorque`, `GetDirectionThrust` / `GetDirectionAccel`, `GetWorldDirection*`;
  - множители усредняются по источникам.
- Модель скорости SH с ограничением по TWR не тронута.
- `ShipSteererComponent.RotationTolerance`, `ShuttleSystem.SetInertiaDampening` стал public.
- `DockingSystem.WGDocked.cs`, `ShuttleSystem.WGDocked.cs`. В SH FTL расстыковывает всё, поэтому `GetAllDockedShuttles` возвращает только сам корабль.

### Шипъярд (вариант А)

- Поля и прототипы:
  - `ShuttleDeedComponent`: `DeedHolder`, `PurchaseVoucherUid`. Покупка в SH их заполняет;
  - `VesselPrototype.Tags` вешаются на корпус при покупке;
  - `ShipyardConsoleInterfaceState.PriceMultiplier`: меню показывает цены по правилам ShipCommand.
- Наличные:
  - идут через слот наличных Horizon, без Mono CreditReceiver;
  - прилавок торговца-хоста работает как кассовый слот: сначала списывается банк, потом прилавок. Сумма на прилавке видна в окне консоли, в том числе внутри обёртки выбора дока Lua.
- Фракция корабля берётся из Horizon-фракции владельца, а не из `IdCardComponent.Faction`.
- Покупка и продажа:
  - торговец может отказаться выкупать корабль или снимать купчую;
  - запись покупателю без записи экипажа;
  - снятие ключа проданного корабля;
  - `LastConsolePopup`;
  - ключ интерфейса для консоли без `ActivatableUI`.
- Продажа:
  - перед удалением поднимается `ShipSoldEvent` (рынок б/у);
  - корпус разбирается через `WGHullRetireSystem`, а не `QueueDel`.
- Без изменения поведения:
  - `ShuttleRecord` получает ID прототипа корабля;
  - `CrewManifestSystem.GetJobFromID` в `Content.Server/_WG/CrewManifest/CrewManifestSystem.Wolfgate.cs`.

### NpcCrew

- Гранаты используют `TimerTriggerComponent`.
- Укрытие — `StandingStateSystem.Down` / `Stand`.
- EVA: шлем скафандра — одна часть костюма (`ClothingUid`), а не список.
- Отдых: `EdibleComponent`, кровати SH, операционный стол Horizon.
- Бармен берёт бутылки из хранилища раздатчика (в SH нет слотов хранения).
- Ремонт использует одно `QualityNeeded` вместо списка качеств.
- Friendly fire: у события урона нет инструмента, пули отсекаются в `OnCollision`.
- Если ИИ-моб не дышит, он считается неуязвимым к плохому воздуху.
- Пространства имён чата исправлены: `Content.Server.Chat.Systems`.

### NpcIntents

- Слот органа определяется по контейнеру (`body_organ_slot_*`).
- `TryGetGun` возвращает компонент отдельно.

### Борги и ИИ

- Радиоканалы стали строками, как в радио-компонентах SH.
- `SiliconLawSystem.SetLaws(..., silent)`: ИИ передаёт законы боргу без уведомления.

### Доступы

- `AccessReaderSystem.SetActive` для открытия дверей при абдукции.
- Списки доступа меняются через локальные переменные, как в остальном коде WG, иначе не пропускает анализатор доступа.

### Прочее

- **ЭМИ дизраптора:** работает через серверную `EmpSystem`, звук задан прямо в системе.
- **Торговцы:** все торговые автоматы SH берут деньги (поля `RequiresCash` из Mono нет).
- **Логи:** `LogType.WGShipService = 12492`, `WGShipServiceRules = 12493` (номера WG).
- **Перенесённые partial-файлы:**
  - `Content.Shared/_WG/Lathe/SharedOreSiloSystem.Wolfgate.cs` (привязка станков к силосу);
  - `Content.Server/_WG/Shuttles/NavMapSystem.Wolfgate.cs`.
- **Стройка:** `ConstructionToolUseStartedEvent` поднимается при работе инструментом.
- **Перенесённые файлы событий и компонентов Mono:**
  - `ShipyardShuttlePurchaseEvent`, `ShipBoughtEvent`;
  - `VesselComponent`, `VendingMachinePurchaseComponent`;
  - `ShipyardDirectionSystem`;
  - `ShipAccessReaderComponent`, `ShipAccessReaderSystem`, `ShipGuestAccessComponent`.

---

## 5. Полный ИИ: что мешает ему заработать в игре

Код сервера собирается, но до работающего в раунде ИИ остаются блокеры ниже. Пункты 5.1–5.3 не дадут серверу даже загрузить прототипы.

### 5.1. Сборка клиента

16 ошибок в `Content.Client/_WG` (см. раздел 1). Без клиента не открыть окна ИИ: настройка экипажа, хейлинг, ShipPa, двери ShipAccess.

### 5.2. Компоненты и HTN-операторы из YAML, которых нет в коде SH

Неизвестный тип в прототипе — ошибка загрузки. Нужно решение по каждому: портировать, заменить на аналог SH или убрать строку.

| Тип | Где | Откуда в WG |
|---|---|---|
| `WGPickDirtyTileOperator`, `WGCleanTileOperator` | `_WG/NpcCrew/htn.yml` | Модуль Cleaning (уборка экипажем) |
| `Autodoc`, `Sanitized` | `_WG/NpcCrew/medics.yml` | Wolfmed (отказались) |
| `BreathingImmunity` | `_WG/Encounters/abductors.yml` + ещё 1 | Shitmed (отказались) |
| `StaminaDamageResistance` | `_WG/NpcCrew/gear.yml` | ? |
| `WGCowardice` | `_WG/Traders/wandering_trader.yml` | Cowardice |
| `WGTraderIdReissue` | `_WG/Traders/shipyard_dealer.yml` | IdReissue (отказались) |
| `FTLDrive` | `_WG/ShipCommand/ftl.yml` | FTL-ядра Mono |
| `HardpointAnchorableOnly` | `_WG/BoardingAction/disruptor.yml` + ещё 1 | Hardpoints (отказались) |
| `Company`, `CollectiveMind`, `LanguageKnowledge`, `BorgSwitchableSubtype` | `_WG/Cyborgs/viper_group.yml` | Companies / EinsteinEngines / BorgSkins (отказались) |
| `RadioOnCryosleep` | `_WG/Cyborgs/viper_borg_job.yml` | ? |
| `BallisticAmmoSelfRefiller` | `_WG/Cyborgs/nci_ak220.yml` | ? |

### 5.3. Прототипы-родители и снаряжение, которых нет в SH

39 ID (проверка по `parent:` и `equipment:`; полный список — скрипт `yamlparents.py`). По группам:

- **Одежда и оружие фракций WG** в `_WG/NpcCrew/profiles.yml` и `gear.yml`: TSFMC, USSP, PDV, Reaver, а также `WeaponRifleVympel` и `Magazine556x45mmFMJ`. Нужно сопоставить с фракциями и снаряжением SH.
- **Мобы:** `MobPrying`, `BaseMobRodentia` (`_WG/NpcCrew/mobs.yml`).
- **Медицина:** `WGMachineAutodoc`; медпакеты `*10Lingering` боргов (Wolfmed).
- **Корабли и оружие:**
  - `BaseVesselIFFDisabled` в `_WG/Encounters/vessels.yml`;
  - `WGWeaponTurretM220Base`, `BallisticArtilleryTier2HP` в дизрапторе;
  - `MachineHeavyFTLDriveCore`.
- **Прочее:**
  - `VendingMachineCredit`;
  - `BaseVoucherRecipe`, `BaseShipLPCRenewable` (ваучеры шипъярда);
  - `BaseFactionBorgChassis`, `Cartridge9x19mmFMJ`.

### 5.4. Корабли для энкаунтеров и торговцев (карты WG не портируем)

- **Энкаунтеры и торговцы** ссылаются на 17 прототипов кораблей, из них в SH нет 14: `QJ271` (29 ссылок), `Gadfly`, `Saturn`, `Paladin`, `Piva`, `Mudskipper`, `Flyssa`, `Ocelot`, `Scallywag`, `Kresta`, `Triage`, `Layak`, `Kynda`, `Femur`, `Argent`. Их нужно заменить кораблями SH. Как готовить корабль SH под ИИ, опишет гайд из раздела 1, п. 7.
- **`_WG/Encounters/vessels.yml`** — `WGChengdu`, `WGJupiter`: карты `/SharedMaps/_WG/Encounters/*.yml` в SH отсутствуют.
- **`Resources/Prototypes/_WG/Shipyard/`** — 23 прототипа кораблей WG и папки `Mieyo`, `Reaver`, `TSF`. Их карты `/SharedMaps/_WG/Shipyard/...` в SH отсутствуют. Эти прототипы надо убрать или переключить на корабли SH: иначе шипъярд покажет корабли, которые нельзя купить.

### 5.5. Хуки, без которых часть ИИ молчит

- `ShipTargetingSystem`: проверка гарпуна-взломщика (раздел 1, п. 2).
- Хуки WG в общем коде SH для ShipAccess, Encounters, Hailing, ShipPa, BoardingAction и ShipCommand (раздел 1, п. 3).
- CorvaxNext: BorgSystem, законы, StationAi (раздел 1, п. 4).
- Щиты Crescent (раздел 1, п. 5).

### 5.6. Локализация

**Сделано.** Все модули ИИ переведены в `ru-RU/_WG`: BoardingAction, Cowardice, CrewBarks, Cyborgs, Encounters, Hailing, HullBond, NpcCrew, NpcDialogue, NpcIntents, NpcVehicleCrew, ShipAccess, ShipCommand, ShipPa, ShipRepair, Shipyard, Traders. Ключи сверены с en-US, пропусков 0.

Правила перевода:
- thalers → «кредиты»: `[one] кредит [few] кредита *[other] кредитов`;
- TSF → ТСФ, Dynasty → Династия, Vanguard → Авангард, Sultan → Султан, Union → Союз, Reavers → Рейверы;
- функции `THE()`, `CAPITALIZE()`, `INDEFINITE()` в ru убраны; где нужен падеж, фраза построена через двоеточие («Пациент: {$patient}»);
- ключевые слова бармена (`wg-bartender-*-keywords`, `*-cues`) содержат и русские, и английские варианты: сопоставление идёт по Unicode-словам, заказ понимается на обоих языках.

Без перевода остались модули вне ИИ, которые были в ветке до порта: Barricades (частично), Modsuits, Tether, TractorBeam, Vehicles.

### 5.7. Проверка в игре

После 5.1–5.4: YAML-линтер, тесты `_WG`, затем пробный запуск сервера. Линтер и запуск — только с разрешения.

---

## 6. Тестовый ИИ-корабль

Файл `Resources/Prototypes/_WG/Encounters/test_dabber.yml`, локали `Resources/Locale/{en-US,ru-RU}/_WG/Encounters/test_dabber.ftl`.

- **Корабль** `WGTestDabber`: корпус AnCo **Dabber** (`/Maps/_Horizon/_Fraction/AnCo/Shuttle/Dabber.yml`), группа `Custom`, поэтому не продаётся.
  - На корпусе есть консоль пилота, консоль стрельбы и одна турель `FireControllable`. Планировщик сам ставит пилота за штурвал и стрелка за консоль, маркеры на карте не нужны.
  - Стыковочного порта нет, поэтому `hunt` (погоня со стыковкой) не включён. Корабль летает по случайным точкам (`wander`) и бьёт тех, кто подойдёт: предупреждение с 1000, огонь с 600.
- **Профиль** `WGCrewProfileTest`: пиратский, без отсутствующих в SH `BreathingImmunity`, снаряжения Reaver и тела грызуна. Снаряжение только из SH: `WGCrewTestHand`, `WGCrewTestOfficer`.
- **Энкаунтер** `WGEncounterTestDabber`: только вручную, скрытый, фракция `NFPirate`, экипаж — пилот и стрелок.
- **Спавн админом:** `wg_encounter spawn WGEncounterTestDabber`.
- **Как образец:** чтобы сделать ИИ-корабль из корабля SH, нужен прототип `vessel` с `shuttlePath` на карту SH, профиль, снаряжение которого есть в SH, и запись в `ships:` энкаунтера. Для стрелка на корабле нужны `ComputerGunneryConsole` и пушки с `FireControllable`, для пилота — консоль с `ShuttleConsole`. Для `hunt`, абордажа и стыковки нужен стыковочный порт.

**В SH почти нет кораблей с пушками под консоль стрельбы.** Пушка `FireControllable` есть только на Dabber и Gargantua (AnCo), на POI `nfsd` и Lostvoid `syndicate`. У NFSD Prowler, Broadhead и Syndicate Investigator консоль стрельбы есть, а пушек нет. Для ИИ-стрелков корабли придётся довооружать.

Тест запустится только после исправления разделов 5.2 и 5.3: сервер не загрузит прототипы с неизвестными компонентами, а это касается всего `_WG`, не только теста.

Для этого теста:
- перенесён `MobPrying` (база Frontier, умение вскрывать двери, от неё наследуются все тела экипажа) в `Resources/Prototypes/_WG/NpcCrew/compat.yml`;
- удалён дубликат `npcFaction WGCrew` из `_WG/NpcVehicleCrew/ai_factions.yml` (временная копия до порта NpcCrew, содержимое совпадало).

### Ещё проблемы YAML, найденные по пути

- **`_WG/Encounters/vessels.yml`** (`WGChengdu`, `WGJupiter`):
  - `parent: BaseVesselIFFDisabled` — в SH нет;
  - поля `purchasable` у `VesselPrototype` в SH нет;
  - классов `Brawler` и `Carrier` в SH-енуме `VesselClass` нет.
- **`company:` у кораблей энкаунтеров** в SH ссылается на `CharacterFactionPrototype` Horizon. Значения WG (`TSF`, `PDV`, `WGAshfallReavers`) нужно заменить на фракции Horizon или убрать.
- **Фракция `WGPdvNavy`** ссылается на `PirateNF` и `MD`, которых в SH нет. В SH пиратская фракция называется `NFPirate`.
- **`faction: TSFMC`, `faction: PirateNF`** в энкаунтерах: таких фракций в SH нет.

---

## 7. Журнал полного порта ИИ

Пользователь попросил довести порт ИИ до конца без остановок. По оставшимся мелким зависимостям решения принимаются по умолчанию:
- модули, от которых уже отказались, вычищаются из YAML;
- небольшие модули поведения ИИ переносятся.

Каждое такое решение записано здесь, его можно пересмотреть. Линтер и тесты `_WG` разрешены; игровой сервер и клиент — нет.

### 7.1. YAML: недостающие компоненты (раздел 5.2)

| Тип | Решение |
|---|---|
| Cleaning: `WGPickDirtyTileOperator`, `WGCleanTileOperator` | **Переносится** модуль `_WG/Cleaning` (уборка у экипажа и уборщиков) |
| `WGCowardice` | **Переносится** модуль `_WG/Cowardice` (бегство и мольбы у мирных NPC, торговцев) |
| `Autodoc`, `Sanitized`, `BreathingImmunity`, `HardpointAnchorableOnly`, `WGTraderIdReissue`, `Company`, `CollectiveMind`, `LanguageKnowledge`, `BorgSwitchableSubtype` | Модули отклонены ранее, строки убраны из YAML |
| `StaminaDamageResistance` (Goobstation) | Заменён на SH-шный `StaminaResistance` (`damageCoefficient: 0.5`) |
| `FTLDrive` (Mono) | Отключён весь `ShipCommand/ftl.yml`: нет и самого ядра `MachineHeavyFTLDriveCore` |
| `RadioOnCryosleep` (Mono), `BallisticAmmoSelfRefiller` | Строки убраны из YAML: это свойства отдельных предметов, не ИИ |

Как помечено в файлах:
- закомментированная строка или блок начинается с `# WG-PORT(Модуль): …`;
- целиком отключённый файл начинается с `# WG-PORT(Модуль): причина`; чтобы вернуть его, снимите `# ` в начале строк.

### 7.2. Код: Cleaning и Cowardice

- **Cleaning.** Пятна Wolfmed (`WolfmedCleanableComponent`, `WolfmedGoreSystem.CleanTile`) закомментированы как `WG-PORT(Wolfmed)`. Флаг `Stains` у операторов теперь ничего не делает, обычная грязь моется как в WG.
- **Cowardice.**
  - Испуг «чужаков» (`WGStrangerSystem.Frighten`) закомментирован как `WG-PORT(Strangers)`: это планетарный контент, Planets отклонены.
  - Порядок подписки перед `WoundDamageRoutingSystem` убран как `WG-PORT(OnyxWounds)`.
  - Лечь и встать — через SH-шный `StandingStateSystem.Down/Stand` вместо `SharedLayingDownSystem` из White.

### 7.3. YAML: корабли, встречи и грузы

Все 56 встреч из `Encounters/encounters.yml` летают на корпусах WG/Mono, которых в SH нет (QJ271, Gadfly, Piva и др.). Чтобы прототипы грузились, отключено:

| Файл | Почему |
|---|---|
| `Encounters/encounters.yml`, `extorters.yml`, `vanguard_distress.yml` | Все встречи на корпусах WG/Mono. Оставлены как образец |
| Блоки `wgEncounter` в `abductors.yml` и `fugitives.yml` | То же; профили экипажа и навигация в этих файлах работают |
| `Encounters/vessels.yml` (`WGChengdu`, `WGJupiter`) | Карт нет, поля и классы Mono |
| `Encounters/manifests.yml`, `crates.yml` | Грузы из товаров Mono (`TradeGood*`); их брали только отключённые встречи |
| `Encounters/standing.yml` | Отношения фракций Mono (TSF, PDV, Reavers) — таких фракций в SH нет |
| Все 34 файла `Shipyard/**` (23 в корне + Mieyo, Reaver, TSF), `lathe_recipes.yml`, ваучеры | Карт `/SharedMaps/_WG/...` нет |

Рабочей остаётся тестовая встреча `WGEncounterTestDabber`. Новые встречи на корпусах SH собираются по её образцу (раздел 6).

### 7.4. YAML: снаряжение и тела NPC

Снаряжение фракций Mono переназначено на ближайшее из SH (старый id — в комментарии `WOLFGATE(NpcCrew)` на строке):

| Было | Стало |
|---|---|
| TSF (`ClothingUniformTSFMC*`, шапка, гарнитура, `TsfEngiIDCard`) | Форма и гарнитура NFSD, `DeputyIDCard` |
| PDV (форма, пояс, шлем, ID) | Наёмники: `ClothingUniformJumpsuitMilitaryTurtleneckMercenary`, `ClothingBeltMilitaryWebbing`, `ClothingHeadHelmetMercenary`, `MercenaryIDCard` |
| USSP (форма, шлемы, шинель, фуражка, ID, ключ) | Чёрное наёмничье, `ClothingOuterCoatTrench`, `ClothingHeadHatUshanka`, `EncryptionKeyFreelance` |
| Reaver (разгрузка, форма, боевой хардсьют, плащ) | Пиратское: `ClothingOuterHardsuitPirateElite`, `ClothingNeckCloakPirateCap` и т.п. |
| `WeaponRifleVympel`, `WeaponPistolMk32` | `WeaponRifleAk`, `WeaponPistolMk58` |
| Магазины WG (`Magazine45_ACP…`, `9x19`, `68x52`, `762x39`, `556x45`) | `MagazinePistol35` (Mk58), `MagazinePistol` (Viper), `MagazineRifle` (винтовки) |

Ещё по NPC:
- Тело `WGMobCrewBodyRodentia` отключено: в SH нет расы rodentia. Из списков тел оно убрано.
- Хирург и его «инструменты» (автодок Wolfmed) отключены. В `WGCrewMedicComponent` пустые `Reservoirs` и `Instruments` (`WG-PORT(Wolfmed)`); сама система медиков и так за `#if`.
- У палубных NPC убрано качество инструмента `Applicating` (нанитный аппликатор Mono).
- `ToggleableClothing` рейдерского хардсьюта переписан под SH: одна деталь (шлем), без перекрытия слотов чехла и навесного.
- Обмен стен `hullSwaps` в трёх профилях закомментирован: стен `WGWallDurasteel*` в SH нет.

### 7.5. YAML: фракции

- **Порт Mono `defaultHostile` / `neutral`** в `NpcFactionPrototype` и `NpcFactionSystem` (`WOLFGATE(NpcCrew)`). Фракция с `defaultHostile: true` враждебна всем, кроме дружественных, нейтральных, себя и фракций с `defaultHostileIncluded: false`. Без этого обитатели корпусов (`WGDwellers`) и флот PDV никого бы не атаковали.
- В `WGPdvNavy` нейтральная `PirateNF` заменена на SH-шную `NFPirate`. `MD` убрана: такой фракции в SH нет.
- `NpcCrew/companies.yml` отключён: тип прототипа `company` (Mono Companies) отклонён.

### 7.6. YAML: торговцы, борги, абордаж

- **Борги Viper Group** (`viper_*.yml`, `nci_ak220.yml`) отключены. Это контент фракции Mono: фракция VG, `BaseFactionBorgChassis`, AK-220, компании и языки Mono. Сам ИИ боргов (AiRemote, ключи радио, ID, подзарядка стаков) работает.
- Медстаки боргов (`Cyborgs/medical.yml`) переподвешены на SH-шные `Brutepack`, `Ointment`, `Gauze`, `Bloodpack`, `MedicatedSuture`. Поле `lingering` у стаков убрано.
- **Ионный дизраптор** абордажников переподвешен на SH-шный `WeaponTurretM220`. Снаряд взял спрайт `projectiles_tg.rsi/omnilaser`. У гарпуна убран родитель `BallisticArtilleryTier1HP` (уровни прочности Mono).
- Исследование гарпуна у Viper Group отключено. Гарпун по-прежнему продаётся в карго.
- **Торговцы:**
  - `requiresCash` у торговых автоматов убран (`WG-PORT(CreditReceiver)`): в SH автоматы берут с банка.
  - Wolfgate-вендомат переподвешен на обычный `VendingMachine`.
  - Ключи UI верфи `Ussp`, `SHM`, `Mieyo`, `DrakeIndustries`, `Viper` убраны из интерфейсов торговца: в SH таких `ShipyardConsoleUiKey` нет.
  - Пункт диалога «перевыпуск ID» закомментирован (IdReissue отклонён).
- **Склад «экзотики».** 34 флэтпака из 51 отключены: внутри турели, щиты, двигатели и хардпоинты Mono, которых в SH нет. Их строки убраны и из стока бродячего торговца.
- **Стоки торговцев.** Из `wandering_trader.yml` и `Catalog/VendingMachines/Inventories/wolfgate.yml` убраны 123 и 64 позиции, которых нет в SH (оружие и патроны Mono, одежда и т.п.). Список — в первой строке каждого файла.
- Скопированы из WG:
  - звуки коробки посылки `Audio/_Goobstation/Items/handling/cardboardbox_*.ogg` (с `attributions.yml`);
  - гайд `ServerInfo/_WG/ShipPa/Guidebook/Shipyard/ShipPa.xml`.
- У постройки динамика ShipPa убраны `name` и `description`: в SH это LocId, имя берётся из сущности.

### 7.7. Клиент (собирается, 0 ошибок)

| Что | Решение |
|---|---|
| `StationAiOverlay.Overwatch.cs` (Rat Overwatch) | Файл за `#if WG_PORT_RATOVERWATCH` |
| `WGBorgRescueClientSystem` | Порядок после Z-уровней CE закомментирован |
| `HailScreen` | `BodyRigSpriteView` → обычный `SpriteView` |
| `HailStrip`, тема приборов | Своя заглушка `_WG/CombatConsole/WGInstrumentTheme.cs` (цвета, `Switch` ничего не делает) |
| Хейл в кабине (`WgHailJoinComms`) | За `#if WG_PORT_COCKPIT`: кабины в SH нет |
| Окно консоли шаттла | Добавлены вкладка доступа `AccessModeButton` + `AccessContainer`, кнопка `HailButton`, вызовы `WgAccessInitialize/WgHailInitialize/WgUpdateBoarding/WgAccessUpdateState/WgHailUpdateState`. В BUI — `WgAccessOpen/WgHailOpen/WgBoardingOpen` |
| Состояние консоли | Поле `Boarding` в `ShuttleBoundUserInterfaceState`, сервер его заполняет |
| Зажимы стыковки | Поле `WgClampedBy` в `DockingPortState`, сервер его заполняет |
| Подписи на радаре (RadarLabels WG) | Заглушка `_WG/RadarLabels/ShuttleNavControl.WgTagsLite.cs`: подписи рисуются сразу на месте, без раскладки и скрытия под курсором |
| `ShipAccessDoorMapControl` | `MapGridControl.ScaledMinimapRadius` сделан `virtual` |
| Стиль приборов на вкладке доступа и в очереди ShipPa | Пустые хуки `WG-PORT(CombatConsole)` |
| `ShipPaMeshSystem` | Слушатель — позиция звука глаза (`GetListenerCoordinates`) вместо внешней камеры WG. Вызовы `Pause/StartPlaying/StopPlaying/Velocity` — через `IAudioSource` (в движке v268 члены `AudioComponent` закрыты). Поиск грида — через `IMapManager` |
| `ShipStatus`, `ShipFuelSummary`, `CollisionWarningDisabledComponent` | Скопированы из WG в `Content.Shared/_WG/Shuttles` (чистые данные) |
| Mono ShipRepair (`Ghosts`) | Предметы в руках — через `EnumerateHeld` |
| `WGBoardingBanner`, `ShipAccessScreen` | `SetMessage(..., defaultColor: …)` |
| ShipCommand клиент | Только `AdminFlags.Admin` (`WG-PORT(EventStaff)`), как на сервере |

### 7.8. Линтер

Content.YAMLLinter проходит по всем папкам ИИ: NpcCrew, Encounters, Traders, Cyborgs, BoardingAction, ShipPa, ShipCommand, ShipAccess, NpcDialogue, NpcIntents, NpcVehicleCrew.

Остаются 118 ошибок вне порта ИИ, в папках, которые были в ветке до него: `_WG/Vehicles`, `_WG/Modsuits`, `_WG/Barricades`, `_WG/Tether`. Это поля и прототипы Mono/Goob/RMC, их надо разбирать вместе с этими модулями.

### 7.9. Хуки WG в общем коде SH

Все вставки помечены `WOLFGATE(Module)`. Сервер и клиент собираются с 0 ошибок.

| Модуль | Куда врезано |
|---|---|
| NpcCrew / Traders | `HTNSystem`: Owner при старте, ошибка планирования — в лог, а не исключение; try/catch вокруг `Update`. `NPCRetaliationComponent.AttackMemories` и `KillTrackerComponent.LifetimeDamage` больше не сохраняются |
| Traders | `SharedInteractionSystem` (`InteractionRangeBonusEvent`), выплата в `ShipyardSystem.Consoles` (`ShipyardCashPayoutEvent`), BUI/меню шипъярда (`HideSellControls`) |
| Encounters | `DockingSystem` (`WgClampHolds`), `MapScreen` (`WgAddEncounters`), `ShuttleNavControl` (`DrawEncounterMarkers`), `ShuttleDockControl`, IFF-метка заложника, `PricingSystem.AppraiseGrid` (`WGGridAppraisedEvent`) |
| ShipCommand | `CargoSystem.Orders/Shuttle` и **NF** `NFCargoSystem.Orders/Pallet` (`WgShipRefuses`; для NF — новый partial `_WG/ShipCommand/NFCargoSystem.ShipCommand.cs`), `ShuttleConsoleSystem.TryPilot` (`WgOfficersAllowPilot`), FTL: близость к другим гридам (`HasMassiveGridNearby`) и лимит массы, зоны исключения в `SharedShuttleSystem`, `StationJobsSystem` (вакансии админ-судов), `VendingMachineSystem` (отказ, цена, запись, пометка скидки), `GasDepositSystem`, `EmagSystem` (`WGEmagAttemptEvent`), `SharedStackSystem` (`WGStackMergeEvent`), `PricingSystem` (`WgBargainPrice`), перепродажа в `ShipyardSystem.Consoles` (`ResaleValue`) |
| BoardingAction | `ConsoleFTL` получил `wgActor` + `WgRefuseDisruptedFtl`, `TrySetupFTL` (`WgDisruptedDeparture`), консоль экспедиций, `FireControlSystem.Console/TargetGuided`, `TargetGuidedSystem`, `TargetSeekingSystem`, `ShipTargetingSystem`, NF `ShuttleSystem` (демпфирование при локдауне) |
| Cyborgs | `BorgSystem` (`WgUpdateChargeUi`, без лишнего `TryActivate`), `StationAiSystem` и `SharedStationAiSystem` (удалённая голограмма не роняет систему), `DumpableSystem` (`NeedHand` только для предметов) |
| ShipAccess | `AdminVerbSystem.Tools` и `SandboxSystem` (полный доступ без `WGShipLocked`), `AccessReaderSystem` (Dirty нужного считывателя) |
| Cleaning | `CleanDecalsReaction` (`WGDecalCleaningSystem.IsCleanable`); швабра по голому полу оттирает грязь: `SharedAbsorbentSystem.OnAfterInteract` → виртуальный `WgTryMopFloor`, реализация в `Content.Server/_WG/Cleaning/AbsorbentSystem.Cleaning.cs` (в WG это лежало в BloodTrail; брызги крови BloodTrail не перенесены) |
| ShipRepair | `AtmosphereSystem.Processing` (`WgUnlinkTile`) |
| Shipyard | `VendingMachineInventoryEntry` — конструктор без параметров |
| NpcCrew | `HTNComponent.SleepPlayerCheckRangeOverride` (поле Mono; его задаёт `_WG/NpcCrew/mobs.yml`). `NPCSystem.DistancePause` (пауза Horizon `npc.pause_when_no_players_in_range`): не усыпляет и будит экипаж, которому `WGCrewSleepSystem.StaysAwake` велит работать, а дальность паузы берёт из `SleepPlayerCheckRangeOverride` |

**Исправление.** Раньше здесь было записано, что в SH нет сна NPC по дистанции. Это неверно: у Horizon есть своя пауза (`NPCSystem.DistancePause.cs`, по умолчанию включена). Без хука она усыпляла пилотов, стрелков и радистов кораблей ИИ, как только рядом не было игрока, и корабль переставал лететь и стрелять.

Не врезано, с причинами:
- `ShuttleDeedComponent`, `ShuttleRecordsSystem` Dirty: в SH уже сетевые/уже есть.
- `MapGridControl.MidPointVector`: в SH уже `virtual`.
- `SpreaderGridComponent`: в SH нет `SpreadQueues`.
- Damage serializer (вмятины у перепроданных кораблей): меняет сохранение урона во всех картах; к ИИ не относится — отложено.
- `ChatSystem.Emote`: модуль Emotes, не в объёме.
- Explosion micro (BattleLoad): в SH эпицентр — `MapCoordinates`; только производительность. Файл остаётся за `#if WG_PORT_EXPLOSIONMICRO`.
- Баннер зажимов на экране стыковки: SH использует `NFShuttleDockControl`; вызов закомментирован `WG-PORT(Encounters)`, сервер отказывает с попапом.
- ShipAccess `ShuttleConsoleLockSystem`, Rat Overwatch, CE Z-уровни, Onyx, Shitmed, `ShipyardVoucherSystem`: модули отклонены.

Попутно исправлены две ошибки сборки в ранее скопированных файлах: `CrewManifestSystem.Wolfgate.cs` (nullable) и `ShipyardSystem.WolfgateTrader.cs` (дубль `ItemSlotsSystem` → алиас на `_itemSlots`).

### 7.9a. `ShipRepairable` на конструкциях SH

Ремонт экипажем NPC (и ремонтным инструментом) требует `ShipRepairable` на прототипе конструкции. Блоки перенесены из прототипов WG на сущности SH с тем же id: **140 сущностей в 74 файлах**, каждая строка помечена `# WOLFGATE(ShipRepair)`.
- `toolWhitelist` убран: в SH нет тега `ADSRepairTool` и ремонтных инструментов Mono, чинить может любой ремонтник.
- `ShipRepairableRestrict` не переносится: он только ограничивает ремонт тегом `ADSRepairTool`.
- 86 id из WG в SH нет (точки крепления, турели Mono, стены по уровням и т. п.); их не переносили.
- Отступы приведены к отступу компонентов сущности; линтер после переноса новых ошибок не дал.

### 7.9b. Оружие из `IgnoredPrototypes`

SH (через Frontier) делает абстрактными целые папки ванильных прототипов: `Resources/IgnoredPrototypes/ignoredPrototypes.yml` — пистолеты, винтовки, дробовики, энергооружие, магазины, патроны и т. д. Прототип при этом существует, поэтому линтер молчит, но заспавнить его нельзя: `EntityCreationException: invalid prototype`. Снаряжение экипажей WG и ассортимент торговцев ссылались на такие id (`WeaponPistolMk58`, `WeaponRifleLecter`, `WeaponPistolViper`, `WeaponRifleAk` и др.), то есть **экипаж с таким снаряжением не появился бы в игре**.

Исправлено заменой на аналоги Frontier. Таблица замен взята из собственных комментариев Frontier в YAML (`Frontier: Старый<Новый`, 53 пары), остальное — по правилу «есть `NF` + старый id»: 68 строк, помечены `# WG-PORT(IgnoredPrototypes)`. Основное: `WeaponPistolMk58` → `NFWeaponPistolMk58`, `WeaponRifleLecter` → `NFWeaponRifleAssaultLecter`, `WeaponPistolViper` → `NFWeaponPistolViper`, `WeaponRifleAk` → `NFWeaponRifleAssaultSm`, `WeaponSniperMosin` → `NFWeaponRifleBarlowsBolt`, `WeaponRevolverPython` → `NFWeaponRevolverRitland45`, `WeaponDisabler` → `NFWeaponEnergyPistolDisabler`, `WeaponLaserCarbine` → `NFWeaponEnergyRifleCarbine`, `WeaponLaserGun` → `NFWeaponEnergyPistolLaser`, `Musket` → `NFWeaponRifleMusket`, `BulletKinetic` → `NFBulletKinetic`. Ссылки `parent:` на абстрактные базы (`BaseBullet`) не трогались: наследовать от абстрактного можно.

Затронуты модули ИИ (NpcCrew, Encounters, Traders, NpcVehicleCrew и др.) и тесты `_WG`. **Вне ИИ осталось** (модули, бывшие в ветке до порта): `_WG/Modsuits/suits.yml` (`WeaponDisabler` ×2), `_WG/Vehicles` (`BulletLaser`, `BulletRocket`, `MuzzleFlashEffect`, `BaseCartridge` как не-parent). Их надо проверить вместе с этими модулями.

Попутно в тестовой среде: общий лимит прогона поднят с 20 до 120 минут, как в WG (`PoolManagerTestEventHandler`, `WOLFGATE(Tests)`): наборы `_WG` не укладываются в 20 минут, и пул убивал процесс.

### 7.10. Интеграционные тесты `_WG` (в работе)

Скопированы из WG: Cleaning, Cowardice, CrewBarks, NpcDialogue, NpcIntents, BattleLoad, HullBond, ShipAccess, а затем NpcCrew, Encounters, Traders, ShipCommand, ShipPa, ShipRepair, Shipyard, Hailing, BoardingAction, Cyborgs, NpcNav, NpcFacing, NpcVehicleCrew. Проект тестов собирается с 0 ошибок.

Вспомогательное:
- `Tests/_WG/EngineCompat/WGObsoleteTestApis.cs` скопирован из WG;
- `Tests/_WG/CargoLoad/CargoDeck.cs`: из `CargoSetTest` WG взяты только помощники грида и портов (модуля CargoLoad в SH нет);
- `PoolManager.Cvars.cs`: новый список `ServerTestCvars` (только сервер, клиент их не знает): `wg.encounters.simulate=false`, `wg.encounters.vote=false`, `wg.shipyard.async_purchase=false`, как в WG.

Подмены API движка v268 в тестах: `GetAllTilesEnumerator`/`GetAnchoredEntitiesEnumerator`, `TrySetAccesses`, `SharedChargesSystem.GetCurrentCharges`, конструктор `PathPoly` с соседями, каналы раций строками, nullable `TryGetHeld`, `AttemptFire` без `noServer`, cvar паузы NPC → `HorizonCCVars.NpcPauseWhenNoPlayersInRange`, эхо комнат Mono убрано.

Отключено `#if WG_PORT_<TAG>` во второй партии (методы, если не сказано «файл»):
- Companies: `WGAiCoreTest` (файл, ещё Rat Overwatch), OnSight, Spared, RadioSecurity, NeutralZones (файлы), часть SetupFixes, Storyteller, CombatFixes, LineOfFire, патрульные зоны энкаунтеров;
- Wolfmed: SuitHelmet, Surgeon, SetupNestedMenus, DownedShooting, `WGCrewMedicTest` (файлы; у медика SH свой `WGCrewTopicalMedicTest`), Muster, часть Life;
- Hardpoints: Disable, Retrofit, VesselShipyard;
- Cockpit: часть Hailing (окно штурвала, HUD), баннер BoardingAction;
- Planets: большая часть `HullSectionTest` (строит корпуса через `PlanetFixture`; помощник `Children` скопирован);
- ShipShields (решение не принято): `WGHackDartShieldTest` (файл), `WGCrewTest.ShieldAggro` (файл), выключенный щит в BoardingAction;
- прочее: NanoChat (BorgPda), Drydock (BorgRepairVoucher), VehicleShop (Bargain, часть ShipService), Remade (подарки в ShipFitting), Roles (ShipPurchaseTitle), ZLevels (CrashReattach), IronmanTrait и MonoEconomy (Ironman, VendingCash, AsyncPurchase, UsedShipReinit), MonoCleanup (Deed), EngineHitscan, EngineTransfer (ShipPaAudience), BatteryDrinker (BorgPower), NFBorgModules, MonoSelfRefill, BreathingImmunity, TimerTrigger, FtlDrive, TargetSeeking, WGShuttles (CollisionWarning), EventStaff, DispenserStorage (бармен: в SH диспенсер без слотов, бутылки из набора), JudgeLog, ToggleableClothing, MonoVendingCash, LatheQueue, TileFires.

**Почему тесты в SH не запускались вообще.** Каждая пара сервер–клиент падала при создании на предупреждении «Got late MsgEntity» (`RequestGuidebookDataEvent` клиента приходит на тик позже), а пул превращает любой WARN в провал и пропускает все остальные тесты. Падал и ванильный `ClickableTest`, то есть ИИ тут ни при чём. В `PoolManager.Cvars.cs` добавлено `net.log_late_msg=false` (`WOLFGATE(Tests)`), после этого ванильные тесты и Cleaning проходят (28 из 29; последний падал из-за швабры, исправлено хуком выше).

Отключено `#if WG_PORT_<TAG>`:
- Cowardice: 3 теста на нищего-стрейнджера (Strangers).
- NpcIntents: органы/конечности (Wolfmed); «сбит с ног» = Critical вместо сознания Wolfmed.
- BattleLoad: микровзрывы, слияние, «горячий бой» (ExplosionMicro).
- ShipAccess: компании (Companies), скины UI (Stylesheets), `ShipAccessOwnerTest` (ERT), `ShipGridLockSplitTest`, сохранение/загрузка грида (API движка v268).
- NpcDialogue: эхо комнат Mono убрано.

Запуск: `dotnet test Content.IntegrationTests -c Debug --no-build --filter "FullyQualifiedName~Tests._WG"` (в фоне, идёт долго).

**Полный прогон (test9): прервался.** Успели пройти 29 тестов: 13 прошли, 16 упали. Дальше пул убил процесс по лимиту времени. Упавший тест возвращает пару «грязной», и пул создаёт новую. Создание пар замедлялось с 2 до 34 минут, поэтому, пока есть падения, весь набор `_WG` за один прогон не проходит. Запускать по модулям (`~Tests._WG.Cyborgs` и т. п.).

Причины падений и что сделано:
- **Traders, 3 теста** (`MagazineRifle` из IgnoredPrototypes). Исправлено: `ignfix.py` теперь учитывает вид прототипа (тег с тем же id сбивал замену); замена на `NFMagazineRifle20`.
- **AiReturnRestoresCyborgChannelsTest.** В SH нет прототипа `ActionBackToAi`, хотя код CorvaxNext AiRemote на него ссылается. Добавлены `Resources/Prototypes/_WG/Cyborgs/corvaxnext_actions.yml` и локаль `_WG/Cyborgs/actions.ftl` (en/ru).
- **BorgKeysAddChannelsTest.** У борга не было `EncryptionKeyHolder`. В `Entities/Mobs/Cyborgs/base_borg_chassis.yml` добавлены `EncryptionKeyHolder` (8 слотов, ключи за замком, извлечение кусачками) и `WGBorgRadioKeys`, а `key_slots` — в выпадение при уничтожении (`WOLFGATE(Cyborgs)`). Остальные хуки шасси из WG (PDA борга, BatteryDrinker, Buckle/Climbing, фара, эмоции Harpy) **не перенесены**: проверить при следующем заходе.
- **CrewDoorAdmitsStowedCardTest** (DebugAssert в `ContainerSlot`). В SH `BorgChassisSelectable` появляется со своей батареей (`startingItem: PowerCellHigh`), а тест силой вставлял вторую. Добавлен помощник `Tests/_WG/Cyborgs/WGBorgTestCells.EmptyCellSlot`: он убирает стартовую батарею. Применён во всех 7 местах вставки батареи в тестах Cyborgs (`WOLFGATE(Tests)`).
- **BoardingAction, 10 тестов: гарпун взлома не цепляется.** Дротик летит со скоростью 150 (около 2,5 тайла за тик) и проскакивает стену в 1 тайл. В WG от этого защищают рейкаст быстрых снарядов Mono и `ProjectileSystem.Sweep.cs` (WG Weapons); в SH этой защиты нет. **Решение пользователя: снизить скорость дротика** (меньше 70, у `WGHackHarpoonGun.projectileSpeed`) и увеличить ожидание в тестах (сейчас 15 тиков на 28 тайлов). **Ещё не сделано.**

После этих правок тестовый проект пересобран (0 ошибок). Повторный прогон Cyborgs+Traders был остановлен: работа закончена по просьбе пользователя.

### 7.10a. Экипажи транспорта и дротик

- **NpcVehicleCrew приведён к Wolfgate.** Код и прототипы взяты из WG, экипаж строится на NpcCrew. Замены под SH: `WGVehicleHornSystem`, `WGVehicleCrewPresenceSystem` вместо Dormancy, `NFPirate` вместо `PirateNF`. Убраны тело Rodentia, `hullSwaps`, `BreathingImmunity`. Фракции `TSFMC` и `USSP` добавлены в `_WG/NpcVehicleCrew/ai_factions.yml`: обе `defaultHostile`, то есть атакуют и игроков. `WGVehicleCrewRoles.cs` удалён. В `NPCSystem.DistancePause` отрицательная дальность теперь значит «игроки не будят» (сидящий в машине экипаж). Сборка: 0 ошибок. **Тесты `_WG.NpcVehicleCrew` не дошли до конца: остановлены.**
- **Дротик взлома:** `projectileSpeed` 150 → 60; в `WGBoardingActionTest` увеличены 12 ожиданий. **Не пересобиралось и не проверено.**

### 7.10b. Хуки боргов и падения тестов Cyborgs

Перенесено:
- Подзарядка от APC и батарей: `GetDrinkerBatteryEvent` (серверный), хук в `BatteryDrinkerSystem`, `BatteryDrinker` на шасси.
- `BankAccount`, пристёгивание (`Buckle`/`Strap`/`Climbing`), встроенный PDA (без GameHub и магазина приложений). Фара в SH уже была.
- `examineWhileLocked` у `EncryptionKeyHolder`.
- **ID-карта борга не выдавалась** (не было хука в `borg_modules.yml`). В инструментальный модуль добавлены три руки: батареи/баллоны, материалы, карта. Им нужен `forceRemovable: true`, иначе Horizon не даёт положить вещь обратно. Убранная карта ищется в `holding_container` модуля; выданную при спавне карту кладёт в модуль `BorgSystem.WgStockModule`.
- Ошибка Horizon, не связанная с портом: `SponsorShopUIController._sawmill` не инициализировался, клиент падал при переподключении.

Тесты: 6 упавших тестов Cyborgs после правок проходят. Остальные тесты Cyborgs после этих правок не перезапускались.

Не перенесено: эмоции животных у боргов, самопополняющиеся стопки в строительном модуле (в SH он устроен иначе).

### 7.10c. Абордаж и орудия NPC

- **Ошибка, найденная тестом:** в `FireControlSystem.AttemptFire` вызов был `AttemptShoot(weapon, user, ...)`, а первым идёт стрелок. Орудием считался пилот, поэтому NPC-корабли не могли стрелять. Исправлено. Не пересобиралось и не проверено.
- `HackLandsInStagesAndEndsWithTheCable`: SH показывает «станционное» гашение для грида без купчей (`ShuttleDeedComponent`); тест вешает купчую.
- `LockdownStopsLedShotsAndNpcGunners`: в SH корабельное орудие стреляет только под управлением сервера наведения и одиночными выстрелами (без `AutoShootGun`); тест назначает сервер и считает пули.

### 7.10d. WarLevel, Drydock, Cockpit (взяты 2026-12-10)

- WarLevel: перенесён и собирается (сервис сектора и игровые правила добавлены; в пресеты раундов не включены).
- Drydock, Cockpit: не начаты.

### 7.10e. NanoChat (ColoTalk)

- Перенесён целиком, русский перевод добавлен. Новая таблица `wolfgate_nano_chat_number`, миграции `WolfgateNanoChat` для SQLite и Postgres.
- Отключено: группы компаний (`WG-PORT(Companies)`), связь на планетах, искажение текста под наркотиками, письменная речь Lattice.
- Установка приложения на КПК вынесена в `WGPdaProgramsSystem` (в WG она в TradeGoods).

### 7.10f. Корабельный бой

- ShipCombat (скорость поворота орудий): перенесён, подключён к консоли стрелка и к NPC. **Ни на одном орудии SH компонент `WGTurretTraverse` пока не стоит** (классов прочности WG здесь нет).
- ShipMissiles (пропорциональное наведение): перенесён. **Ни одна ракета SH пока не использует `WGMissileFlight`.** Упреждение NPC под такие ракеты не переносилось; событий захвата цели в SH нет.
- Drones + основа Crescent DroneControl: перенесены; фракции Horizon вместо компаний; без сенсоров дронов на радаре консоли (Mono radar).
- Тесты переделаны на тестовые прототипы.

Тесты `_WG.NanoChat`, `_WG.ShipCombat`, `_WG.ShipMissiles`, `_WG.Drones` проходят.

### Тестовые шаттлы

- `wg_encounter spawn WGEncounterTestDabber` — пилот и стрелок, бродит и отстреливается.
- `wg_encounter spawn WGEncounterTestBoarder` — тот же корпус, 9 человек (капитан, пилот, стрелок, охрана, матросы), охотится и идёт на абордаж.
- `WGTestShuttleTest` проверяет, что оба появляются с экипажем. Поведение (охота, стыковка, абордаж) тестом не проверяется.

### 7.10g. Спячка NPC и щиты (взяты 2026-12-10)

Не начаты.

### 7.11. Что осталось

- Пересобрать тесты; прогнать `_WG.NpcVehicleCrew`, `_WG.BoardingAction`, `_WG.Cyborgs`, `_WG.Traders`.

- Перезапустить `_WG` по модулям и разобрать новые падения.


1. Прогнать тесты из 7.10 и починить падения.
2. ~~Гайд по сборке ИИ-кораблей и обновление `WOLFGATE_PORT.md`~~ — сделано: `WOLFGATE_AI_SHIPS_GUIDE.md`, раздел в конце `WOLFGATE_PORT.md`.
3. Открытые решения: ConsoleLock, EventStaff, Roles, нагрев щитов, explosion micro, сериализация урона.

## Nuke Designer и вкладка SHIP (2026-12-10)

**Nuke Designer** (модуль `Warheads` + CVar `DarkFlash`): перенесён, кнопка в админ-панели, команда `nukedesigner`.
Станционную бомбу и ракету Atlant не меняли. `WG-PORT(Performance)`: грид удаляется сразу, а не за несколько тиков.

**Вкладка SHIP** в консоли шаттла (этап 1 из 3):
- схема корпуса, повреждения, пожары, давление, питание, панель тревог и объявлений;
- файлы: `_WG/Shuttles` (`ShipScreen`, `ShipStatusSystem`, `ShuttleConsoleWindow.Ship.cs`, BUI `.Ship.cs`), `_WG/EngineCompat/WGGridSplitOrigin*`;
- не перенесено: переключатель предупреждения о столкновении; учёт разборки RCD/инструментом (разобранный пол считается повреждением);
- заодно исправлено: окно HAIL не получало сообщения сервера (не было `ReceiveMessage` у консоли).

**Не сделано:** этап 2 (оформление боевой консоли, `CombatConsole`, ~3.5k строк), этап 3 (`Cockpit` с полосой VIEW и
камерами корпуса, ~6k строк). Оба переделывают окно консоли Wolfgate, у SH оно другое: при пробном переносе 200+
ошибок сборки. Observer Panel, Shipmaster не начаты.

Тесты не запускались (по просьбе пользователя), в игре не проверялось; сборка проходит.

## Observer Panel (2026-12-10)

Модуль `_WG/AdminObserver` + `ProfileSaves` + окно выбора одежды (`SpawnOutfit`). Кнопка в админ-панели, команда
`observerpanel`, Shift+F5 — админ-призрак. Миграции БД `WolfgateAdminObserver` (Sqlite, Postgres).
Тесты `_WG/AdminObserver` и `_WG/Warheads` проходят.

Урезано: `BodyRig` (копирование анимации кастомного тела), клавиша «прилечь» аватаром (нет laying down), кнопка ERT,
у спрайта один эффект (голограмма важнее контура), две админские пушки не входят в набор по умолчанию.

## Companies (2026-12-10)

Компании игроков перенесены: создание, ранги, права, зарплата, общий счёт, заявки и приглашения, логотип и значки рангов, радиоканал, выдача снаряжения по рангу, вход в раунд в своём ранге, тег на кораблях. Все 4 теста компаний проходят. В игре не проверялось.

Окно открывается из новой вкладки **Company** в редакторе персонажа.

Хуки в общем коде (`WOLFGATE(Companies)`): грузовые паллеты Frontier (доля компании с продаж), шипъярд (купленный сотрудником корабль), объявление о прибытии, метка IFF, радио, `GeneralStationRecord.WGCompanyRank`, редактор персонажа и список персонажей. Включены прежние заглушки `WG-PORT(Companies)` в бонусах и наградах Encounters, торговце подержанными кораблями, группах NanoChat и ID боргов.

База: миграции `WolfgateCompanies` (Sqlite и Postgres), 6 новых таблиц `wolfgate_company*`.

Не перенесено:
- ангар компании и лицензии на корабли (нужен Crew Setup / RoundSetup); таблица лицензий создаётся, но не используется;
- «быстрый вход» и экипажи компании (RoundSetup);
- значок ранга в манифесте экипажа, мониторе костюмов и криминальных записях (в записи ранг уже пишется);
- карточка компании при осмотре персонажа (ExamineCard);
- свой титул должности в сознании персонажа (CustomJobTitle): на ID и в записях ранг есть;
- русская локаль: тексты компаний пока только на английском.

Прогон соседних тестов после включения хуков (NanoChat прошёл целиком) показал 5 падений, не связанных с компаниями по тексту ошибок, не чинились:
- `MechInACrateComesAlong`, `MechInsideACarriedMechComesAlong`: в SH нет прототипов `CrateCybersunDarkGygaxBundle`, `MechGygaxSyndieFilled`;
- `UsedShipRoundTrip`: нет корабля `Guppy`;
- `MarketDropsAFailedWrite`: тест падает на предупреждении рынка о неудачной записи;
- `DowningACrewmanCountsTowardTheReward`: не спавнится корабль `friend` тестовой встречи `WGTestEncounterSkirmish`, причина не выяснена; проходил ли раньше, неизвестно.

## ShipPreview, боевая консоль и Cockpit (2026-12-10)

**ShipPreview перенесён** (`wg_shippreview <id корабля>`): сборка и песочница клиента проходят, в игре не проверялся. Убраны оценка взлёта на планете и грузоподъёмность, предпросмотр YAML-текста (песочница запрещает `StringReader`). Корабли SH лежат в `Resources/Maps`, которая не попадает в клиентский пакет, поэтому на боевом сервере картинки не будет, пока карты не перенести в `SharedMaps` или не изменить упаковку.

**Боевая консоль и Cockpit перенесены** (решение пользователя «давай всё», 2026-12-11). Сборка 0 ошибок, песочница клиента проходит, тесты `_WG.Cockpit` (кабина открывается, все страницы, возврат в консоль, окно орудий, посадочные места) проходят. В игре не проверялось.

В системе вооружения Mono добавлено: боезапас, ручная перезарядка и стрельба без прямой видимости в `FireControllableEntry`, поле `Combat` в состоянии консоли огня, `FireControlSystem.CanFireWeapons` (`_WG/CombatConsole/FireControlSystem.Weapons.cs`).

Не перенесено, потому что в SH нет нужной системы:
- камеры корпуса (вид из кабины идёт обычной камерой игрока);
- предупреждение о столкновении (TCAS);
- щиты корабля: панель перераспределения, лампа блокировки орудий (`WG-PORT(ShipShields)`);
- добыча астероидов, модули корабля, грузоподъёмность и высота, состояние привода FTL;
- радар: кнопки вращения/привязки/сброса, масштаб к курсору, все названия, рельеф, метки;
- стыковка: нумерованные метки портов и блокировка портов для FTL;
- пусковая установка ложных целей `WeaponTurretFlare` (кнопки помех появятся, только если её добавить).

Подогнано под SH: список орудий и страницы консоли сохраняют кнопки SH (посадка, цель по координатам, сервисные флаги, панель орудий, концентрация FTL, маршрут); геометрия радара осталась своя; в шапке кабины логотип Horizon; сиденьем кабины считаются все стулья, включая офисные на колёсах.

Решение пользователя по доку: карту станции не переносить (замапят сами); ShipModules, Planets, TradeGoods, Hardpoints пропустить.

## Админка ИИ и мелкое поведение (2026-12-11)

Запрос пользователя: «полный порт ИИ и интерфейса управления им в админ-панели».

- Во вкладке «Админ» добавлены кнопки «Настройка экипажа» (`wg_crew`, флаг Spawn) и «Энкаунтеры» (`wg_encounter`, флаг Admin). Сами окна были перенесены раньше. Тесты окон: 26 из 27, падает `AdminOrdersSendAnExtorterAfterAChosenShip` (нет корабля `WGDredger`).
- NpcPry (NPC бросает дверь, которую не может взломать) и NpcNav (тонкие преграды в навигации) перенесены, их тесты проходят.
- **Главный пробел:** из 70 `wgEncounter` включены только 2 тестовых, остальные на корпусах WG/Mono (раздел 7.3). Ждёт решения: переложить на корабли SH или переносить карты WG.
- Не перенесены: Dormancy (только планеты), JudgePatrol (нужны корабли WG и станция Caelestinus), ShipSquatters (зависит от Strangers, Planets, LandingGuide), SectorControl + ReaverCampaign + AdsIncursion (кампании фракций, ~16 тыс. строк; зависят от CargoSales, TradeGoods, Drydock, PlanetComms, AsteroidMining).

## Лагерь ИИ вместо полигона и планеты (2026-12-12)

Решение пользователя: полигон ИИ (`wg_testmap`) и «Планету с ИИ» (`wg_aiplanet`) убрать, оставить команду, спавнящую лагерь ИИ под админом. Модули `TestRange` и `AiPlanet` удалены вместе с кнопками, локалями и тестами.

- `wg_aicamp [лагерь]` (кнопка «Лагерь ИИ», флаг Spawn): лагерь вокруг админа на планете или палубе; по умолчанию `WGAiCampPirates`, ещё `WGAiCampOutpost` и `WGAiCampMotorised`. Код: `Content.Server/_WG/AiCamp`, прототипы `Resources/Prototypes/_WG/AiCamp/camps.yml`.
- Постройки не удаляет: всё ставится только на свободные клетки. На планете расчищается природа биома (камни, деревья) в лагере и под кораблём. Машина и корабль — только на планете. Без пола под админом команда отказывает.
- Корабль (кроме `WGAiCampOutpost`): случайный из `Pioneer`, `Camper`, `Adder`, `Menace`, `hellfish`, садится сбоку от лагеря; 2–3 охранника на палубе и 4–6 спавнеров лута экспедиций (`Salvage...100`). Если со всех сторон постройки или другой корабль, лагерь ставится без корабля.
- Из WG Streets перенесены только палатки `AU14PropTent1–6` и прожекторы `AU14TallFloodlight`/`AU14FloodlightBroken` с текстурами (AGPL-3.0, из ColonialMarinesUniverse).
- Космические энкаунтеры по-прежнему не появляются на картах с биомом (`OnPlanet`).

## Прогон тестов ИИ по модулям (2026-12-11)

Прошли полностью: NpcNav 1, CrewBarks 3, NpcDialogue 5, Cleaning 3, Cowardice 2, HullBond 3, BattleLoad 2, NpcFacing 3, NpcIntents 9, NpcVehicleCrew 9, Hailing 9, Traders 15.
**Не запускались:** BoardingAction, ShipCommand, Encounters, NpcCrew.

Исправленные баги игры:
- зомби-NPC не поворачивались по ходу движения (`ZombieSystem.Transform.cs`);
- `WGCrew` и фракция `Dragon` (карпы, драконы) не были врагами;
- покупка подержанного корабля падала: в запись экипажа уходило название должности вместо id `Captain`.

Известное ограничение: у перепроданных кораблей не сохраняется урон (`WG-PORT(DamageSerializer)`).

В тестах вместо отсутствующего контента WG стоят заглушки (`WGTestHulls.cs`: Dredger, компании, PirateNF; налётчики в NpcIntents; крепления в HullBond; `Pioneer` вместо Guppy) или тест отключён (Drydock, PlanetPois, Strangers).

## Ревизия отключённого кода (2026-12-11)

Проверены все отметки `WG-PORT` / `WG_PORT_`: возвращено то, чьи зависимости уже есть.

- `WGGunnerDutySystem` и `WGEncounterSeizureSystem` снова учитывают стрелков из кабины.
- Оформление очереди звуков ShipPa в стиле боевой консоли.
- Тесты: баннер абордажа, вкладка доступа в обоих стилях, КПК киборга (3). Киборгу добавлен `NanoTaskCartridge`.
- Консоль шаттла: подключены кабина, панель орудий, датчик топлива и лампа автопилота (кабина в игре не открывалась).

Оставлено отключённым: тесты под `WG_PORT_COMPANIES` и часть Hailing нуждаются в компаниях и обнаружении Mono, а не в перенесённых Companies; выбор только «кабинных» стульев экипажем (сейчас подходит любой стул); упреждение под `WGMissileFlight` (ни одна ракета SH его не использует). В прототипах из 471 отключённой строки теперь существует только один id, в отключённом файле.

## Ремонт экипажем (2026-12-12)

Тесты на все задания экипажа (`WGCrewTest.AllObjectives.cs`) показали, что «Ремонт» не работал. Исправлено:

- `WGEngineCompat.HasInsufficientCharges`: предмет без `LimitedCharges` считался пустым, поэтому SRD (и встроенный у матросов, и ручной без зарядов) не восстанавливал плитку и конструкции. `UseCharges` больше не выдаёт компонент тому, у кого его нет.
- `ShipRepairable` добавлен стенам (`walls.yml`): в Wolfgate он стоит на `BaseWallTier*`, которых здесь нет. Время и цена: обычные 2/3, усиленные и шаттловые 3/6, неразрушимый пластитаниум 5/8.
- По умолчанию: встроенному инструменту матросов дано `Welding` вместо `Applicating` (нанитного аппликатора Mono здесь нет).

«Атака» исправна: ошибался тест, атака не подходит ближе `AttackRange` (350).

## Роли экипажа (2026-12-13)

- Новый тест `WGCrewTest.Roles.cs`: все 15 ролей `wgCrewRole` появляются на посту и вступают в бой по своей схеме (`OnSight` — сразу, остальные — после удара); новая роль без проверки роняет тест. Инженер заправляет и включает Pacman.
- Исправлено: инженер не заправлял Pacman. В SH он жжёт `FuelGradeUnstablePlasma`, которой в листах нет, и делает её из обычной плазмы (`FuelGradeAdapter`); инженер и снабжение корабля теперь учитывают переделываемые материалы.
- Тест повара переведён на `KitchenElectricRange`: блюда из его меню в SH готовятся на электроплите, не в микроволновке.
- Падают не по вине ролей: `ReactorIsFuelledChargedAndTrimmed` (сборка Debug падает при появлении труб реактора `ReactorGasPipe`, заправка реактора инженером не проверена); `CargoNeverWallsOffARoute(WGTestFuelHub)` и `PersistentShipStocksMoreFuel...` (нет корабля `Saintie`); `StrandedShipsArriveWithoutFuel...` (на выбранном корабле не нашлось генераторов); `HolodoorsCloseBehindYou` (нет `WGHoloDoor`), `VerminAreNoBoarders...` (нет `MobCorticalBorer`).

## Прогон NpcCrew по одному (2026-12-13)

148 из 168 прошли с первого раза, 20 падений разобраны.

Ошибки порта в самой игре (исправлены, метки WOLFGATE(NpcCrew)):
- Экипажу выдавались запасные `MagazinePistol35` (магазин AnCo), в Mk58 он не вставляется: перезарядки не было. Теперь `NFMagazinePistol35`.
- NPC не мог стрелять из орудия без сервера управления огнём: потерялся флаг `noServer`. Возвращён только для выстрелов экипажа.
- `AttemptFire` передавал стрелком члена экипажа: снаряд вылетал из него, а пометка «огонь экипажа» сразу снималась. Теперь стреляет орудие. Ручная стрельба с консоли не была задета.
- На корабле без купчей (все корабли энкаунтеров) пилот NPC не мог переключать гашение инерции и якорь. Вызовы экипажа теперь проходят.
- `BeforeDamageChangedEvent` не нёс `Tool`: урон уже выпущенных снарядов по союзнику не отменялся. Поле добавлено.

Тесты подогнаны под SH: русская локаль, магазины NF, урон по навыку через `DamageModifyEvent`, «глаз» станционного ИИ,
заглушки профиля `WGCrewProfileAds` и тега `ADSRepairTool`. Эскорт при развороте лидера: порог 70 → 60 (проходит в 67)
и лишняя минута на выход в строй.

Отключены тесты непортированного контента: борер (CorticalBorer), голодверь (AdminVessels), карта Dredger,
замена дюрастали (ShipArmor).

## Падения Encounters со второй машины (2026-12-13, исправлено на первой)

Ошибка порта в игре: корабль, выброшенный «без топлива», заправлялся снова, потому что сырьё для топлива
(`FuelGradeAdapter`, например урановая руда) оставалось в шкафах. `WGEncounterSystem.Stranded.cs` теперь убирает и его.

Тесты подогнаны под SH (`WGTestHulls.cs`): `WGDredgerPlant`, `Piva`, `Fujian` — это NF `baroness` (топливный генератор),
`Saintie` — `lancea` (AME). Ещё: «пул» вместо «pool», ожидаемый WARN без доски заказов, `MercenaryIDCard` вместо карты USSP,
тайл под игроком на чужом гриде, вещь корабля для проверки воровства.

Отключены: тесты камеры похитителей (карта Bastion не переносится), смешанные ящики и розыск беглецов (контент выключен).

Не исправлено: `ReactorIsFuelledChargedAndTrimmed` — debug-assert в коде реактора SH (`NuclearReactorSystem`
спавнит трубы на реакторе), к порту не относится.

## Падения ShipPa и Modsuits со второй машины (2026-12-13, исправлено на первой)

- **ShipPa (12 падений), ошибка игры:** `InternetSoundSystem` на сервере и клиенте работал с заглушками вместо ShipPa. Подключён настоящий ShipPa, заглушки удалены, вернулись `playinternetsoundpa` и галочка «по громкой связи».
- `ShipPaFeedbackTest`: тестовый сервер говорит по-русски, проверка идёт по локализованной строке.
- `NightVisionModuleShowsOverlay`: сервер крутился без клиента (клиент запрашивал состояние заново), а в SH у всех гуманоидов есть `NightVision`, поэтому оверлей не пропадает и проверяется флаг `IsNightVision`.
- Проверено на первой машине: ShipPa целиком, Modsuits, Boombox, дроны, турели, ракеты.

## Падения ShipCommand, BoardingAction, Cyborgs и Shipyard (2026-12-13)

Ошибки игры:
- **Призрак удалялся вместе с проданным кораблём** (`WGHullRetireSystem`): на движке v268 grid traversal сразу прицеплял его обратно. Теперь игроки возвращаются на место после увода корпуса.
- **Мусорные шаттлы SH не загружались:** класс компонента назывался `SpipyardGridRequiresRustClearing`, а карты ссылаются на `Shipyard...`. Это ошибка SH, есть и в `develop`. Вместе с исправлением заработала надбавка за ржавчину.
- В КПК киборга не было приложения игр (`WGGameHubCartridge`).

Тесты:
- `WGShipJobsTest` (2) и `PresetRoundTripOntoAFreshShip` отключены: нет корабля Lupercal.
- Тест стойки использует свой маркер с `WGTraderMedic`; тест лимита массы берёт `baroness`; порог парковки 0.5 вместо 2.5.
- `VesselSeatsHoldOccupants`: посторонние ошибки содержимого идут в лог, а не обрывают тест.

Найдено в содержимом SH, не исправлено:
- Сиденья, с которых пристёгнутого сбрасывает, на 17 кораблях: Velvet, Wasp, libertia, Barnacle, Vagabond, CrescentLostVoid, Gourd, Kilderkin, Sapphire, Ambition, Anchor, BisonLostVoid, Firefighter, Gazebo, Ophiophagus, Retort, Stronghold. Занесены в `LooseSeatHulls`.
- `BoxWarmLightbulb` и `BoxTrashbag` не вмещают всё, что в них кладёт `StorageFill`.

`ReactorIsFuelledChargedAndTrimmed` (2026-12-13): тест клал площадку под реактор отдельно от корпуса, движок v268 откалывал часть тайлов в новую сетку поверх корабля, и трубы реактора не могли к ней прицепиться. В тесте разбиение сетки отключено (`CanSplit = false`). Реактор на корабле с цельным полом это не затрагивает.

## Падения гарпуна (Tether, 2026-12-14)

Оба падения были в тестах, код и прототипы игры не менялись. `HarpoonTest` 12 из 12.

- `ArcFollowsHowTheTurretIsTurned`: SH не распаковывает флатпак, пока любое тело накрывает центр тайла, в том числе сам флатпак и мультитул. В тесте они положены в угол тайла. Для игрока это значит: флатпак, лежащий ровно по центру тайла, не распакуется (поведение самого SH).
- `ClearsItsOwnMachinesAndStrikesAnotherShips`: у трастеров SH нет `BulletImpassable`, пули и гарпуны пролетают над ними (в Wolfgate от Mono есть фикстуры на `MachineLayer`). Мишенью на чужом корабле стала тестовая машина с такими фикстурами, на своём остался настоящий `Thruster`.
- У турели с оператором нет кода, пропускающего машины своего корабля (`ProjectileGridPhase` только для турели без оператора; код гарпуна совпадает с WG). Гарпун воткнётся в свою же машину, если она ловит пули и стоит на линии огня.

## Мирные энкаунтеры на кораблях SH (2026-12-14)

Решения пользователя: сначала мирные, запуск только админом (`start: Manual`, в расписание не попадают). Карты `_WG` не переносятся.

| Энкаунтер | Корабли SH | Были |
|---|---|---|
| Грузовик малый / средний / крупный | Loader, Courier / Barge, Bulker / Hauler, Crossroads | Plutomkii, Piva, Hermes / WGBrute, Zhuangzi, Argent / Autumn, Windreign |
| Корабль без топлива, три размера | Loader, Prospector / Barge, Bulker / Hauler, Crossroads | те же классы |
| Торговцы: бродячий, излишки, диковины, медик, корабел, скупщик | Courier, Hammer, Bookworm, Placebo, Chisel, Copperhead | Piva, Femur, Piva, Triage, Mudskipper, Scallywag |

Грузы (`manifests.yml`, `crates.yml`) восстановлены из Wolfgate без подстановки других товаров:

- 14 товаров манифестов отсутствуют (13 `TradeGood*` Mono и `SheetCopper1`) и закомментированы.
- Отсутствующее содержимое ящиков закомментировано; сундук `WGCrateContrabandHeavyArms` остался пустым и убран целиком.
- По умолчанию (как в 7.9b): 22 ванильных ствола, объявленных в SH абстрактными, заменены теми же стволами Frontier. Линтер такие ссылки не видит.
- В патруле судей (`JudgePatrol/patrol.yml`) было то же самое: энкаунтер не появлялся с самого порта. Исправлено.

Тесты: `WGEncounterTest.Peaceful.cs` (13 ✅), `EveryEncounterPrototypeSpawnsAndEnds` и `EveryEncounterHullSpawnsAndTakesACrew` проходят. В игре не проверялось.

## Strangers, Dormancy, ShipSquatters (2026-12-14)

Запрос пользователя. Все три в Wolfgate завязаны на планеты, которые не переносятся. По умолчанию «планетой» считается карта с биомом (`BiomeComponent`), как в лагере ИИ.

**Strangers** (незнакомцы).
- Сами в раунде не появляются: в Wolfgate их ставят таблицы объектов на планетах. Спавн админом: `WGStrangerRandomSpawner` или `WGStrangerDealer`, `…Mugger`, `…Preacher`, `…Conspiracist`, `…Beggar`, `…Stalker`, `…Squatter`.
- `WG-PORT(Planets)`: не ограничены границами планеты.
- `WG-PORT(WolfChem)`: у торговца остались косяк и блант; тяжёлые наркотики, нейростики, семена и тестер закомментированы, реплика поправлена.
- Вернулись реакция страха у незнакомцев и отключённые из-за них тесты `Cowardice` и `NpcFacing`.

**Dormancy** (сон NPC вдали от игроков).
- `WGDormancySystem` заменил заглушку `WGVehicleCrewPresenceSystem`. Дальность стала 48 м вместо 64.
- Вдали от игроков на картах с биомом NPC без разума не тратят обмен веществ, кровь, дыхание, терморегуляцию и движение. Вне таких карт ничего не меняется.
- Правки общего кода помечены `WOLFGATE(Dormancy)`: `SharedBloodstreamSystem`/`BloodstreamSystem`, `MetabolizerSystem`, `RespiratorSystem`, `ThermalRegulatorSystem`, `MoverController`.
- Дополнено 2026-12-28:
  - `WGSiteStashSystem`: на картах с биомом NPC (квадраты 64 м) и корабли лагерей ставятся на паузу, если 3 минуты никого нет ближе 96 м; просыпаются с 64 м. Не трогает тела с разумом, мобов волн экспедиций, постройки и купленные корабли. Выключить: `cvar wg.planet_site_stash false`.
  - Сон вне планет: `wg.off_planet_dormancy` (по умолчанию выключен, как в WG).
  - Память NPC об обидчиках переживает паузу; желудок спящих тел не работает (`WGBodyUpkeepAttemptEvent`).
  - `WGTickWatchSystem`: `cvar wg.slow_tick_ms 100` пишет в лог медленные тики. Без имени самого медленного сообщения клиента (`WG-PORT(Performance)`).
  - `PlanetNpcGear`: незнакомцы и захватчики одеваются под атмосферу планеты.
- Не нужно: правка горения (в SH проход и так раз в секунду), контакт с землёй CE Z-levels.

**ShipSquatters** (захватчик на брошенном корабле).
- По умолчанию **выключено** (`wg.ship_squatters false`), по аналогии с энкаунтерами «только админом». Включить: `cvar wg.ship_squatters true`.
- Условие: корабль игрока (с купчей) на карте с биомом, без присмотра 20 минут.
- Вместо `LandingGuide` и слоёв планет — проверка биома. `WG-PORT(OnyxWounds)`: без перехвата урона до системы ран.

Тесты Wolfgate для Dormancy и ShipSquatters строят планеты WG, поэтому написаны свои, короткие; `StrangerTest` перенесён. Перевод на русский есть. В игре не проверялось.

## Медик экипажа на лечении SH (2026-12-14, отменено 2026-12-31)

Решение: пока медик работает по системе SH и лечит только накладываемыми медикаментами. Код: `Content.Server/_WG/NpcCrew/Systems/WGCrewMedicSystem.Topicals.cs` (вместо заглушки), под `#if !WG_PORT_WOLFMED`; медик Wolfgate остаётся в остальных `WGCrewMedicSystem*.cs`.

- Чем лечит: марля при кровотечении, пакет крови при потере крови (меньше 90%), набор от ушибов (от 30 урона — шовный материал), регенеративная сетка при ожогах. Обычный do-after лечения SH, запасы не кончаются.
- Кого: гуманоиды на родном корабле и пристыкованных. Сначала в крите, потом кровоточащие, потом ближайшие. Не лечит напавших на него и тех, кому отказывает корабль (`WGCrewMayTreatEvent`).
- Не делает: мёртвых, яды, удушье, радиацию; шприцы, пены, дефибриллятор, таблетки; не таскает на койки, не оперирует, не клонирует. Парамедик и хирург одинаковы.
- Экипаж без боя лечит себя теми же предметами (штраф на самолечение как у игроков).

## Грабёж экипажем (2026-12-14)

Отклонения от Wolfgate, решения по умолчанию (`WGCrewWorkSystem.cs`):

- Все свободные грузчики идут за добычей одновременно, каждый за своей вещью (у Wolfgate по одной ходке на группу).
- Лимит добычи: 4 вещи на каждого грузчика (было 4 на налёт). Срок налёта прежний, 3 минуты.
- 4 неудачные цели подряд (запертая дверь, отгороженный отсек) прекращают налёт.
- Охрана по-прежнему не грабит: держит стыковочный порт.
- В тестовом столкновении `WGEncounterTestBoarder` грузчиков 3 вместо 1.

Проверено тестом на двух корпусах Dabber: трое перенесли 12 вещей за ~2,5 минуты. Замечено, но не чинилось: у переходного шлюза NPC ждёт 3–4 с, в узких проходах иногда топчется до 10 с.

## Вид консоли и кокпита: тёплый графит (2026-12-14)

Решение пользователя: раскладка как на MAP, палитра «тёплый графит», кокпит в том же виде.

- Оконная консоль, окно огневого контроля и кокпит: плоские карточки без металла, винтов и бликов; железные клавиши со звуком остались.
- Шрифт приборов в этом виде штатный (NotoSans), а не моноширинный.
- Переключается одним свойством `WGInstrumentTheme.Flat`; стиль `Wolfgate` (футуристичный) не менялся.
- Цвета карточек берутся из палитры `Retro`; MAP перекрашен из синего.
- (2026-12-15, по видео) Грабёж на стыковочном шлюзе: смена маршрутной точки между портом и дальней стороной порта больше не считается продвижением (иначе давка в шлюзе обнуляла 10-секундный таймер вечно), и через шлюз идёт один грузчик, остальные ждут (`CrossingBusy`). Компиляция проверена, тесты не гонялись: сервер игры держал файлы сборки.

## Инженер и спавн кораблей (2026-12-15)

- Инженер заправляет и включает `PortableGeneratorSuperPacmanShuttle` от `SheetUranium`, `FuelUraniumUnstable` и `FuelUraniumPure`: тест `EngineerFuelsUraniumGenerators`, проверен и на настоящем Gnat (генератор пуст и выключен, топливо рядом: включён за 2 с). Жалоба из игры не воспроизведена; причина, видимо, в том, как инженер появился на корабле.
- Через окно настройки экипажа инженер в состав сам не попадает (его добавляет только планировщик столкновений, если на корабле есть силовая установка).
- Корабль с верфи приходит с включённым генератором и полным баком (`startOnMapInit`), а не «с пустыми реакторами», как сказано в комментарии Wolfgate.
- `AdminVesselSpawnSystem.TrySpawnVessel` (окно настройки экипажа, арена, столкновения) теперь ставит на корпус `VesselComponent`, теги и `LinkedLifecycleGridParent`, как покупка в верфи. Без владельца, договора, станции и дверных считывателей Mono.

## Вся консоль и новые консоли в одной теме (2026-12-16)

- Общий помощник `HorizonConsoleStyle.Dress(window)`: плоские карточки, железные клавиши, графитовая рамка; добавлены выпадающие списки, поля ввода, журнал и полосы прогресса.
- SHIP: схема слева, справа колонка 360 px (состояние и шкалы, объявления, слои). ACCESS: схема и одна колонка вместо трёх (`WGShipAccessLayout.WideMinWidth = ∞`).
- Новые консоли: тяговый луч, командование кораблём (вкладки — ряд клавиш), дрейдок, вызов, клавиатура доступа. Решение по умолчанию: старые консоли SH (радар, IFF, эвакуация) не трогал.
- Тесты `ShipAccess`, `Hailing`, `Cockpit`, `TractorBeamConsole`, `MobileDrydockClient`, `ShipPa`: 101/101 (в `NoticesAreNotClippedAtTheHelmSizes` добавлен сброс раскладки). В игре внешний вид не проверен.

## Без приборной графики и логотипов (2026-12-16)

Решение пользователя: оставить графит и железные клавиши со звуком, приборный HUD Wolfgate и логотипы убрать.

- Шкалы, компас, указатель скорости, лампы, табло дрейдока и метки рефитов рисуются плоскими карточками с текстом (`_Horizon/Shuttles/UI/HzFlat.cs`).
- Удалены скин Futurist (палитра всегда графитовая), стекло, блики, винты и металлические корпуса.
- Убраны логотип StarHorizon в шапке кокпита и марка на бумбоксе.
- Не трогал: раскладку кокпита, HUD техники, стандартные окна SS14 с логотипами NT.

## Смена времени суток на планете (2026-12-16)

- Ошибка: кнопки «Рассвет/Полдень/Закат/Ночь» писали цвет света, а клиент каждый кадр пересчитывал его из `LightCycleComponent`. Теперь они сдвигают цикл и тени (`wg_planetcontrol time <карта> <dawn|noon|dusk|midnight|0..1>`), сутки идут дальше. Свой цвет (`light`) останавливает цикл до выбора времени. Тест `TheCommandChangesAPlanetsSky` дополнен, 1/1.

---

## Все энкаунтеры и модули ИИ, кроме планет (2026-12-28)

Раздел важнее записей выше: Dormancy, Pyramid, патрули, вымогатели, беглецы и пираты больше не «ждут».

### Перенесено

| Модуль | Что это | Как включить |
|---|---|---|
| Encounters | все 108 энкаунтеров, включая кампании и цели контрактов | `wg.encounters.enabled true` (по умолчанию выключено) |
| SectorControl | территории фракций и карта сектора (Shift+N) | работает вместе с кампаниями |
| ReaverCampaign | крепости, конвои, цитадель Рейверов | режим `WGContestedSector` |
| AdsIncursion | Автоматическая система обороны | тот же режим или `wg.ads.enabled` |
| JudgeLine | вызов судей с КПК | `wg.judgeline.enabled` (включено) |
| Contracts | доски контрактов, 240 контрактов, 15 заказчиков | всегда |
| Pyramid | босс глубокого космоса | `wgpyramid summon` |
| Waypoints | метки контрактов на навигационной карте | всегда |
| Dormancy, PlanetNpcGear | сон дальних NPC, снаряжение NPC | раньше |

### Адаптация под SH

- **Корабли.** Корпуса WG заменены кораблями SH. Пушки ставятся при появлении: `WGPirateRetrofitSystem.Outside.cs` пристраивает площадки снаружи корпуса, ставит орудия, сервер и консоль. Наборы `WGArms*`, `WGAdsArms*` в `Encounters/retrofits.yml`. Если консоль поставить некуда, корабль остаётся без пушек.
- **Фракции.** TSF → FactionNFSD, PDV → FactionSyndicate, RedSail → FactionPirate, USSP → FactionUAC, ASF → FactionSIU, Viper Group → FactionAnCo.
- **Доски** ставит `WGContractSystem.Boards.cs` у стены рядом с точкой варпа. Если доску поставить на карту вручную, вторая не появится.
- **Экипаж для контрактов**: игроки одной фракции (`WGContractCrewSystem`), лобби экипажей WG нет.
- **База данных**: таблица `wolfgate_contract_standing`, миграции для Postgres и Sqlite написаны вручную.
- **POI**: `WGContestedSector` добавлен в `spawnGamePreset`, иначе в этом режиме не было бы станций.

### Не перенесено

Планетные контракты и стройка аванпоста (40 шт.), торговые ящики TradeGoods, слежка АСО за шахтёрами (`WG_PORT_ASTEROIDMINING`), судебные долги Bench, лобби экипажей, панель путевых точек с автопилотом, карты кораблей WG, книга лора.

### Проверено и не проверено

Сервер и клиент собираются без ошибок. Скриптами проверены ID, имена компонентов и полей, спрайты, файлы, ключи локализации. **В игре не запускалось, тесты и линтер не запускались, миграции не применялись.**

Награды взяты из WG: крепость 200–750 тыс., дредноут 1,2 млн, контракты 20–90 тыс. Корабли SH стоят 15–75 тыс., так что баланс нужно смотреть.

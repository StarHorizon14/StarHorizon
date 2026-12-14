# Как собрать ИИ-корабль в StarHorizon

Гайд по кораблям с NPC-экипажем Wolfgate (модули `NpcCrew` и `Encounters`). Готовый образец лежит в `Resources/Prototypes/_WG/Encounters/test_dabber.yml`.

ИИ-корабль состоит из четырёх частей:

1. **Корпус** — карта шаттла SH и прототип `vessel`.
2. **Снаряжение экипажа** — `startingGear`.
3. **Профиль экипажа** — `wgCrewProfile`: имена, тела, навык, снаряжение по ролям.
4. **Энкаунтер** — `wgEncounter`: какие корабли, кто на борту, куда летят и что делают.

Можно обойтись без энкаунтера и посадить экипаж на любой грид вручную (см. «Экипаж без энкаунтера» ниже).

---

## 1. Корпус

### Что должно быть на карте

| Чтобы экипаж… | на корабле нужно |
|---|---|
| летал | консоль с `ShuttleConsole` (штурвал), с питанием; двигатели и гироскопы |
| стрелял из корабельных орудий | `ComputerGunneryConsole` с питанием и пушки с `FireControllable`, связанные с ней, плюс боеприпасы |
| стыковался, брал на абордаж, охотился (`hunt`), грабил (`loot`), пополнял запасы | стыковочный порт (`AirlockShuttle` или аналог) |
| чинил корабль | `ShipRepairable` на конструкциях (уже перенесён на 140 прототипов SH: стены, окна, шлюзы, консоли, свет и т. д.) |
| жил | пол с нормальным давлением, температурой и кислородом на постах; иначе пост не планируется |

**Важно: в SH почти нет кораблей с пушками под консоль стрельбы.** `FireControllable` стоит только на Dabber и Gargantua (AnCo), на POI `nfsd` и Lostvoid `syndicate`. У NFSD Prowler, Broadhead и Syndicate Investigator консоль стрельбы есть, а пушек под неё нет. Под ИИ-стрелков корабль придётся довооружить в маппере.

### Посты экипажа

Планировщик сам расставляет людей, если маркеров нет: пилот и радист у штурвала, стрелок у консоли стрельбы, матрос у каждого шлюза, остальные на открытой палубе. Чтобы задать посты точно, поставьте на карту маркеры:

`WGCrewSpawnPointPilot`, `WGCrewSpawnPointGunner`, `WGCrewSpawnPointRadioOperator`, `WGCrewSpawnPointCaptain`, `WGCrewSpawnPointMarine`, `WGCrewSpawnPointDeckhand`.

Маркер на небезопасном тайле (вакуум, холод, нет пола) пропускается.

Для повара и бармена нужны: камбуз с `WGCrewChefPantry` и `WGCrewChefServeSpot`; бар с диспенсерами напитков рядом с барменом.

### Прототип `vessel`

```yaml
- type: vessel
  id: MyAiGunship
  name: Мой ИИ-канонерка
  description: Корабль для NPC.
  price: 30000
  category: Small
  group: Custom          # Custom — не продаётся ни на одной верфи
  shuttlePath: /Maps/_Horizon/.../MyShip.yml
  class:
  - Pirate
  engine:
  - APU
```

`group: Custom` обязателен, если корабль не должен продаваться игрокам.

---

## 2. Снаряжение

Обычный `startingGear`, но **только из предметов SH**. Наушники экипажа — `WGCrewHeadset`: через них идут переговоры и тревоги.

```yaml
- type: startingGear
  id: MyCrewHand
  equipment:
    jumpsuit: ClothingUniformJumpsuitPirateSlops
    shoes: ClothingShoesBootsPirate
    belt: ClothingBeltSecurityWebbing
    pocket1: WeaponPistolMk58
    ears: WGCrewHeadset
    id: PirateIDCard
```

Оружие держится в кобуре и достаётся только в бою. Снаряжение убитого — лут.

---

## 3. Профиль экипажа

```yaml
- type: wgCrewProfile
  id: MyCrewProfile
  firstNames: WGNamesPirateFirst
  lastNames: WGNamesPirateLast
  components:            # добавляются каждому члену экипажа
  - type: PirateAccent
  - type: WGCrewSuitUp   # надевает скафандр при разгерметизации
  - type: PressureImmunity
  bodies:
  - WGMobCrewBodyHuman
  skills: [ Regular ]    # Green | Regular | Veteran | Elite
  loadouts:              # роль -> список снаряжения (берётся случайное)
    WGCrewDeckhand: [ MyCrewHand ]
    WGCrewEngineer: [ MyCrewHand ]
    WGCrewMarine: [ MyCrewHand ]
    WGCrewPilot: [ MyCrewOfficer ]
    WGCrewRadioOperator: [ MyCrewOfficer ]
    WGCrewCaptain: [ MyCrewOfficer ]
    WGCrewGunner: [ MyCrewOfficer ]
```

Готовые профили: `WGCrewProfilePirate`, `WGCrewProfileTsf`, `WGCrewProfilePdv`, `WGCrewProfileUssp`, `WGCrewProfileMercenary`, `WGCrewProfileHauler`, `WGCrewProfileAbductor`, `WGCrewProfileFugitive`, `WGCrewProfileFugitiveArmed`. Перед использованием проверьте, что в них нет отсутствующего в SH снаряжения: `WGCrewProfileTest` сделан как раз потому, что пиратский профиль WG тянул `BreathingImmunity`, снаряжение Reaver и тело грызуна.

**Навык** определяет меткость, скорость реакции, наводку корабельных орудий и пилотирование. Новички медленно стреляют, мажут и не уклоняются; элита не промахивается по своей вине.

**Роли:** `WGCrewDeckhand`, `WGCrewEngineer`, `WGCrewMarine`, `WGCrewPilot`, `WGCrewRadioOperator`, `WGCrewCaptain`, `WGCrewGunner`, `WGCrewJanitor`, `WGCrewChef`, `WGCrewBartender`. Медик и хирург (`WGCrewParamedic`, `WGCrewSurgeon`) в SH работают одинаково: лечат марлей, наборами от ушибов, швами, сеткой от ожогов и пакетами крови. Мёртвых не поднимают, яды не лечат, не оперируют.

---

## 4. Энкаунтер

```yaml
- type: wgEncounter
  id: MyEncounterGunship
  name: wg-encounter-name-my-gunship   # ключ в ftl, en-US и ru-RU
  start: Manual          # Manual — только админ; иначе его может запустить планировщик
  category: Traffic
  hidden: true           # скрыт из списков
  duration: 1800         # секунд до завершения
  leash: 2500            # как далеко корабли уходят от точки старта
  ships:
  - key: main
    vessel: MyAiGunship
    navigation: WGCrewNavigationRaider
    profile: MyCrewProfile
    faction: NFPirate
    side: pirates
    deckhands: 2
    captain: false
    engineer: false
    roles: [ WGCrewPilot, WGCrewGunner ]
    wander: 6            # сколько случайных точек облететь
    wanderRadius: 1500
    wanderPause: 30
    warnRange: 1000      # с этой дистанции предупреждает по рации
    attackRange: 600     # с этой открывает огонь
    distress: false      # звать ли на помощь при атаке
```

### Поля корабля (основные)

| Поле | Что делает |
|---|---|
| `vessel` / `vessels` | корпус или список корпусов для случайного выбора |
| `navigation` | лётный профиль: `WGCrewNavigationFreight` (осторожный грузовоз), `Warship`, `Raider`, `Hunter`, `Fugitive` |
| `profile`, `faction`, `side` | профиль экипажа, фракция NPC, сторона в энкаунтере (корабли одной стороны — союзники) |
| `roles`, `deckhands`, `captain`, `engineer` | состав экипажа |
| `skill` | навык экипажа, если отличается от профиля |
| `wander`, `wanderRadius`, `wanderPause` | патрулирование по случайным точкам |
| `hunt` | ищет ближайший корабль с игроком, стыкуется и идёт на абордаж; **нужен стыковочный порт** |
| `extort`, `abduct` | вымогательство, похищение |
| `warnRange`, `attackRange` | зоны предупреждения и огня |
| `boarding`, `docking` | реакция на чужой абордаж и стыковку: игнорировать, предупредить, считать врагом |
| `disengage` | до какого состояния бить корабль: отогнать, вывести из строя, уничтожить экипаж |
| `distress`, `evades`, `flees` | звать на помощь, уклоняться, бежать |
| `stranded` | корабль «застрял» (`Fuel` / `Thrusters` / `Random`), награда тому, кто поможет |
| `lurks` | ждёт, пока игрок подойдёт ближе радиуса старта |
| `cargo`, `fuelStores` | груз в трюме, запас топлива для генератора |
| `deed` | купчая у старшего по званию; если её поднять и использовать, корабль останется навсегда |

Полный список — в `Content.Shared/_WG/Encounters/WGEncounterPrototype.cs` и в `Content.Server/_WG/Encounters/README.md`.

### Запуск

- Вручную: `wg_encounter spawn MyEncounterGunship` (команда админа; можно указать расстояние к северу от себя и `keep` / `jump`).
- Список и завершение: `wg_encounter list`, `wg_encounter end <uid>`; планировщик: `wg_encounter schedule | pause | resume`.
- Планировщик запускает энкаунтеры сам только при `wg.encounters.enabled true` (по умолчанию выключен), по пресету `wg.encounters.preset`. Для него нужны `start` не `Manual`, `weight`, `cost` и `threat`.

### Симуляция вдали от игроков

Пока рядом никого нет, корабль энкаунтера живёт как точка на карте (`wg.encounters.simulate`). В 4 км от игрока или админа-призрака появляются корпус и экипаж. Корабль, на который никто не поднимался и с которым никто не дрался, снова уходит в симуляцию, когда все игроки отлетят.

---

## Экипаж без энкаунтера

Админ может посадить экипаж на любой грид (игрок нанять экипаж не может):

- админ-панель, вкладка «Админ», кнопка **«Настройка экипажа»** (Crew Setup): выбрать корабль → спланировать посты → правила охраны → создать. Потом там же ставится очередь задач: держать позицию, лететь к точке, стыковаться, кружить, сопровождать, атаковать, чинить, пополнять запасы, собирать трофеи;
- или команда `wg_crew`: `plan here`, `spawn here [group] [deckhands]`, `spawnrole gunner`, `orders <mob> goto <x> <y>`, `orders <mob> dock <grid>` и т. д.

---

## Особенности StarHorizon

- **Пауза NPC без игроков.** В SH есть своя пауза (`npc.pause_when_no_players_in_range`). Она подключена к экипажам WG: занятой экипаж (летит, стреляет, по тревоге, идёт к посту) не засыпает. Экипаж на посту без дела засыпает, если ближе `sleepPlayerCheckRangeOverride` (64 м для тел экипажа) нет игроков; полёт, стрельба, рация и тревоги при этом продолжают работать в своих системах.
- **Стыковка** в SH идёт через `NFShuttleDockControl`: баннера «зажимы держат» на экране стыковки нет, сервер отказывает попапом.
- **Груз** идёт через NF-консоли. На корабле под командованием (ShipCommand) службы — грузовые консоли, автоматы, газовые скважины — отказывают тем, кому вход на борт запрещён; цены и учёт ведёт `WGShipServiceSystem`.
- **Нет в SH:** щиты WG (используются щиты Crescent), точки крепления орудий, компании Mono, Wolfmed (операции и клонирование NPC, сознание, раны), планеты WG, Z-уровни. Лагерь NPC там, где стоит админ, создаёт `wg_aicamp`.

## Проверка

1. YAML-линтер: `dotnet run --project Content.YAMLLinter`.
2. Сервер, затем `wg_encounter spawn <id>` рядом с собой.
3. Убедиться, что пилот сел за штурвал, стрелок — за консоль, а корабль реагирует на подход (предупреждение, огонь).

# Shipmaster, админская панель кораблей


## Открытие

wg-ship-admin-button = Shipmaster
wg-ship-admin-verb = Shipmaster
wg-ship-admin-verb-description = Открыть Shipmaster на корабле { $ship }.
cmd-shipmaster-desc = Открывает Shipmaster, админскую панель кораблей, на указанном корабле. Если корабль не указан, открывается на том, над которым вы находитесь; «spawn» открывает страницу создания.
cmd-shipmaster-help = Использование: { $command } [сущность грида | here | spawn]
cmd-shipmaster-not-grid = «{ $grid }» — не грид.
cmd-shipmaster-hint-grid = [сущность грида | here | spawn]
cmd-shiprefit-desc = Бесплатно поднимает линию модернизации любого корабля до указанного уровня, как это делает модернизация в Shipmaster.
cmd-shiprefit-help = Использование: { $command } <сущность грида | here> <ID модернизации> <уровень>
cmd-shiprefit-hint-grid = <сущность грида | here>
cmd-shiprefit-hint-refit = <ID модернизации>
cmd-shiprefit-hint-tier = <уровень>
ent-WGActionShipmaster = Shipmaster
    .desc = Открыть Shipmaster на корабле, над которым вы находитесь.

## Окно

wg-ship-admin-title = Shipmaster
wg-ship-admin-search = Поиск кораблей, владельцев или проектов...
wg-ship-admin-refresh = Обновить
wg-ship-admin-sort-nearest = Сортировка: ближайшие
wg-ship-admin-sort-name = Сортировка: по названию
wg-ship-admin-sort-owner = Сортировка: по владельцу
wg-ship-admin-sort-aboard = Сортировка: больше всего на борту
wg-ship-admin-compass-here = здесь
wg-ship-admin-compass-distance = { $distance } м
wg-ship-admin-compass-other-map = прыжок
wg-ship-admin-page-ships = Корабли
wg-ship-admin-page-spawn = Создать судно
wg-ship-admin-filter-ships = Корабли и порты
wg-ship-admin-filter-all = Все гриды
wg-ship-admin-filter-note = «Корабли и порты» — купленные и принадлежащие кому-то корабли, а также порты и базы, куда они стыкуются. «Все гриды» добавляет все остальные: обломки, мусор и планеты. Списки отправки и стыковки на вкладке «Перемещение» следуют этому фильтру.
wg-ship-admin-jump-tooltip = Перейти к этому кораблю
wg-ship-admin-empty = Кораблей не найдено.
wg-ship-admin-count = Показано { $shown } из { $total }
wg-ship-admin-count-truncated = Показано { $shown } из первых { $total }; уточните поиск
wg-ship-admin-none-selected = Выберите корабль из списка.
wg-ship-admin-row =
    { $owner } { $state ->
        [online] (в сети)
        [offline] (не в сети)
       *[none] { "" }
    } | на борту: { $aboard }
wg-ship-admin-summary = Владелец: { $owner } | { $map } | на борту: { $aboard }
wg-ship-admin-unowned = нет владельца
wg-ship-admin-none = нет
wg-ship-admin-locked = Заперт
wg-ship-admin-unlocked = Отперт
wg-ship-admin-needs-flag = Нужно разрешение { $flag }.
wg-ship-admin-confirm = Подтвердить?
wg-ship-admin-notify = Сообщить владельцам
wg-ship-admin-notify-tooltip = Отправляет прежним и новым владельцам строку в чат о том, что администрация изменила корабль. Снимите галочку для тихого исправления; в журнале админов это записывается в любом случае.
wg-ship-admin-unclaimed = Ничей

## Вкладки

wg-ship-admin-tab-overview = Обзор
wg-ship-admin-tab-ownership = Владение
wg-ship-admin-tab-access = Доступ
wg-ship-admin-tab-repair = Ремонт
wg-ship-admin-tab-move = Перемещение
wg-ship-admin-tab-systems = Системы
wg-ship-admin-tab-upgrades = Улучшения
wg-ship-admin-tab-danger = Опасная зона

## Метки

wg-ship-admin-tag-locked = заперт
wg-ship-admin-tag-docked = состыкован
wg-ship-admin-tag-inftl = в FTL
wg-ship-admin-tag-snapshot = есть снимок для ремонта
wg-ship-admin-tag-crewlinked = экипажный корабль
wg-ship-admin-tag-company = корабль компании
wg-ship-admin-tag-hangar = ангарный корабль
wg-ship-admin-tag-fixing = чинится

## Режимы доступа и виды владельцев

wg-ship-admin-mode-private = Личный
wg-ship-admin-mode-faction = Фракция
wg-ship-admin-mode-crew = Экипаж
wg-ship-admin-mode-company = Компания
wg-ship-admin-mode-public = Общий
wg-ship-admin-owner-deedcard = Карта-документ
wg-ship-admin-owner-voucher = Ваучер-документ
wg-ship-admin-owner-account = Учётная запись
wg-ship-admin-owner-unstamped = { $name } (игрок не записан)
wg-ship-admin-owner-stamped =
    { $name } ({ $username }, { $online ->
        [true] в сети
       *[false] не в сети
    })

## Вкладка «Обзор»

wg-ship-admin-scan = Оценить стоимость
wg-ship-admin-scan-tooltip = Оценить корабль. На крупном корпусе выполняется медленно, поэтому запускается только по запросу.
wg-ship-admin-overview-ship = Корабль
wg-ship-admin-overview-design = Проект
wg-ship-admin-overview-entity = Сущность
wg-ship-admin-overview-place = Позиция
wg-ship-admin-overview-place-value = { $map } ({ $x }, { $y })
wg-ship-admin-overview-mass = Масса
wg-ship-admin-overview-docked = Состыкован с
wg-ship-admin-overview-value = Стоимость
wg-ship-admin-overview-value-amount = { $value } кредитов
wg-ship-admin-overview-not-scanned = не оценено
wg-ship-admin-overview-state = Состояние
wg-ship-admin-overview-owners = Владельцы
wg-ship-admin-overview-record-owner = Указанный владелец
wg-ship-admin-overview-registered = Учётная запись верфи
wg-ship-admin-overview-account =
    { $name } ({ $online ->
        [true] в сети
       *[false] не в сети
    })
wg-ship-admin-overview-no-owners = Документа ни у кого нет, и ни одна учётная запись не зарегистрирована.
wg-ship-admin-overview-access = Доступ
wg-ship-admin-overview-no-access = У этого грида нет корабельного доступа.
wg-ship-admin-overview-mode = Режим
wg-ship-admin-overview-lock = Замок
wg-ship-admin-overview-allowed = Список допущенных
wg-ship-admin-overview-crew = Экипаж
wg-ship-admin-overview-company = Компания
wg-ship-admin-overview-faction = Фракция корпуса
wg-ship-admin-overview-aboard = На борту ({ $count })
wg-ship-admin-overview-aboard-more = и ещё { $count }

## Вкладка «Владение»

wg-ship-admin-ownership-give = Передать корабль игроку
wg-ship-admin-ownership-give-note = При передаче корабль отбирается у всех текущих владельцев. Новый владелец получает документ на свою ID-карту, если она при нём и без документа; иначе корабль регистрируется только на его учётную запись.
wg-ship-admin-ownership-nobody-picked = Выберите игрока выше.
wg-ship-admin-ownership-picked = Выбран: { $name } ({ $username })
wg-ship-admin-ownership-keep-previous = Оставить прежних владельцев экипажем
wg-ship-admin-ownership-keep-previous-tooltip = Добавляет каждую ID-карту, державшую документ, в список допущенных, чтобы прежние владельцы могли по-прежнему открывать двери.
wg-ship-admin-ownership-clear-allow = Очистить список допущенных
wg-ship-admin-ownership-clear-allow-tooltip = Убирает всех, кого прежний владелец пускал на борт. Если не отмечено, его гости сохраняют доступ.
wg-ship-admin-ownership-drop-company = Снять привязку к компании
wg-ship-admin-ownership-drop-company-tooltip = Корабль перестаёт летать под флагом игровой компании прежнего владельца. Её заменяет компания нового владельца, если она есть на его ID-карте.
wg-ship-admin-ownership-leave-crew = Вывести из режима «Экипаж»
wg-ship-admin-ownership-leave-crew-tooltip = Связанный экипаж продолжает появляться на борту, но его карты больше не открывают двери.
wg-ship-admin-ownership-detach-hangar = Отвязать от ангара компании
wg-ship-admin-ownership-detach-hangar-tooltip = Ангарный корабль принадлежит своей компании и не может менять владельца, пока не отвязан.
wg-ship-admin-ownership-faction-keep = Фракция корпуса: оставить
wg-ship-admin-ownership-faction-fromcard = Фракция корпуса: по ID нового владельца
wg-ship-admin-ownership-faction-clear = Фракция корпуса: нет
wg-ship-admin-ownership-transfer = Передать владение
wg-ship-admin-ownership-add = Добавить совладельцем
wg-ship-admin-ownership-add-tooltip = Регистрирует корабль также на его учётную запись. Никто не теряет корабль.
wg-ship-admin-ownership-remove = Убрать
wg-ship-admin-ownership-remove-last = Последнего владельца убрать нельзя. Вместо этого освободите корабль.
wg-ship-admin-ownership-name = Название
wg-ship-admin-ownership-rename = Переименовать
wg-ship-admin-ownership-affiliation = Фракция и компания
wg-ship-admin-ownership-affiliation-note = Меняет, под чьим флагом летает корабль, не меняя владельца.
wg-ship-admin-ownership-set-faction = Задать фракцию корпуса
wg-ship-admin-ownership-set-faction-tooltip = Фракция, под флагом которой летает корпус: цвет метки на радаре, доступ «Фракция» и то, какие NPC считают его союзником.
wg-ship-admin-ownership-set-company = Задать игровую компанию
wg-ship-admin-ownership-company-gone = Выбранной вами компании больше нет. Выберите снова.
wg-ship-admin-ownership-set-company-tooltip = Игровая компания, под флагом которой летает корабль: цвет на радаре и доступ «Компания». Если у корпуса есть фракция, показывается она.
wg-ship-admin-ownership-release-heading = Оставить без владельца
wg-ship-admin-ownership-release-note = Все владельцы теряют корабль, его двери отпираются. Штурвал остаётся заблокированным, поэтому летать на нём может только администрация, пока корабль не передадут.
wg-ship-admin-ownership-release = Освободить корабль
wg-ship-admin-label-previous-owner = Прежний владелец

## Вкладка «Доступ»

wg-ship-admin-access-status =
    Режим: { $mode } | { $locked ->
        [true] Заперт
       *[false] Отперт
    }
wg-ship-admin-access-no-key = Ни одна карта владельца не может его открыть, поэтому запереть нельзя.
wg-ship-admin-access-lock = Запереть корабль
wg-ship-admin-access-unlock = Отпереть корабль
wg-ship-admin-access-set-mode = Задать режим
wg-ship-admin-access-set-mode-tooltip = «Экипаж» и «Компания» работают только на корабле, уже связанном с ними. «Фракция» требует фракции корпуса. «Общий» пропускает любого через каждую дверь без собственного правила, запертую или нет; шкафчики остаются как есть.
wg-ship-admin-access-nobody = В списке допущенных никого нет.
wg-ship-admin-access-add-heading = Допустить игрока на борт
wg-ship-admin-access-add-note = Добавляет ID-карту, которую игрок несёт сейчас. Ему нужны живое тело и карта с записью об экипаже.
wg-ship-admin-access-add = Добавить в список допущенных
wg-ship-admin-access-clear = Очистить список допущенных
wg-ship-admin-access-reset-doors = Сбросить правила и код дверей
wg-ship-admin-access-reset-doors-tooltip = Возвращает каждой двери правило по умолчанию и сбрасывает код дверей корабля. Двери в зоне не затрагиваются.
wg-ship-admin-access-console-note = Правило, список или код отдельной двери настраиваются на вкладке «Доступ» собственной консоли корабля. Администрация может открыть её на любом корабле и разблокировать любой штурвал командой консоли «Разблокировать».
wg-ship-admin-label-staff = Добавлено администрацией

## Вкладка «Ремонт»

wg-ship-admin-repair-fix-heading = Исправление
wg-ship-admin-repair-fix-note = Исправление никогда не удаляет то, что игроки переставили или построили. Корпус и детали возвращаются только там, где по снимку для ремонта чего-то не хватает.
wg-ship-admin-repair-not-scanned = Не проверено. Проверьте, чтобы сосчитать недостающее и повреждённое.
wg-ship-admin-repair-damage = Недостающих плиток корпуса: { $tiles } | недостающих деталей: { $parts } | повреждённых деталей: { $damaged }
wg-ship-admin-repair-progress = Исправление: выполнено { $done } из { $total } пунктов корпуса и повреждений.
wg-ship-admin-repair-scan = Проверить повреждения
wg-ship-admin-repair-fix = Исправить отмеченное
wg-ship-admin-repair-part-structures = Повреждённые детали
wg-ship-admin-repair-part-structures-tooltip = Лечит каждую повреждённую стену, машину и арматуру и снимает аварийные сбои с APC.
wg-ship-admin-repair-part-hull = Недостающие корпус и детали
wg-ship-admin-repair-part-hull-tooltip = По снимку для ремонта заново укладывает пропавшие плитки корпуса и воссоздаёт пропавшие детали. Нужен снимок.
wg-ship-admin-repair-part-air = Воздух
wg-ship-admin-repair-part-air-tooltip = Восстанавливает атмосферу корабля, что заодно тушит огонь на полу.
wg-ship-admin-repair-part-fires = Горящие объекты
wg-ship-admin-repair-part-fires-tooltip = Тушит всё и всех, кто горит на борту.
wg-ship-admin-repair-part-power = Питание
wg-ship-admin-repair-part-power-tooltip = Заряжает каждый SMES, подстанцию и APC и включает автоматы.
wg-ship-admin-repair-part-fuel = Топливо
wg-ship-admin-repair-part-fuel-tooltip = Заправляет и запускает генераторы, меняет отработанные банки AME и топливные стержни и подстраивает реакторы.
wg-ship-admin-repair-part-bolts = Болты дверей
wg-ship-admin-repair-part-bolts-tooltip = Поднимает болты на каждой двери, кроме дверей, которые запер владелец.
wg-ship-admin-repair-part-consoles = Консоли
wg-ship-admin-repair-part-consoles-tooltip = Сбрасывает застрявших пилотов, переподключает штурвал, ставит орудия на точки подвеса под ними и сразу заново связывает управление огнём.
wg-ship-admin-repair-part-trash = Мусор вразброс
wg-ship-admin-repair-part-trash-tooltip = Удаляет мусор, лежащий на полу: обёртки, банки, окурки и подобное. Ничего из держимого, надетого или лежащего в хранилище.
wg-ship-admin-repair-part-puddles = Лужи и пятна
wg-ship-admin-repair-part-puddles-tooltip = Убирает каждую лужу на полу и смывает следы, кровь и грязь, включая кровь на стенах. Рисунки картографа остаются.
wg-ship-admin-repair-part-lights = Освещение
wg-ship-admin-repair-part-lights-tooltip = Вставляет новую лампу в каждый светильник, где её нет, она разбита или перегорела.
wg-ship-admin-repair-quick-heading = Быстрые исправления
wg-ship-admin-repair-quick-note = Каждое сразу выполняет только эту часть исправления.
wg-ship-admin-repair-quick-air = Исправить воздух
wg-ship-admin-repair-quick-fires = Потушить пожары
wg-ship-admin-repair-quick-trash = Убрать мусор
wg-ship-admin-repair-quick-puddles = Вытереть лужи и пятна
wg-ship-admin-repair-quick-lights = Исправить освещение
wg-ship-admin-repair-snapshot-heading = Снимок для ремонта
wg-ship-admin-repair-has-snapshot = У этого корабля есть снимок для ремонта.
wg-ship-admin-repair-no-snapshot = У этого корабля нет снимка для ремонта, поэтому недостающие корпус и детали восстановить нельзя.
wg-ship-admin-repair-snapshot-note = По снимку корабль восстанавливается: он делается при покупке или создании корабля.
wg-ship-admin-repair-retake = Переснять снимок
wg-ship-admin-repair-retake-tooltip = Заменяет снимок кораблём в его нынешнем виде. Делайте это после того, как игрок намеренно перестроил корабль; старый снимок пропадает навсегда.
wg-ship-admin-repair-restore = Восстановить по снимку
wg-ship-admin-repair-restore-tooltip = Удаляет и заново строит каждую деталь, сдвинутую со времени снимка, и заново укладывает каждую плитку корпуса. Изменения игроков теряются.

## Вкладка «Перемещение»

wg-ship-admin-move-status = { $map } ({ $x }, { $y }) | скорость: { $speed } | прыжковый привод: { $ftl }
wg-ship-admin-move-ftl-ready = готов
wg-ship-admin-move-ftl-available = готов
wg-ship-admin-move-ftl-invalid = неизвестно
wg-ship-admin-move-ftl-starting = раскручивается
wg-ship-admin-move-ftl-travelling = в пути
wg-ship-admin-move-ftl-arriving = прибытие
wg-ship-admin-move-ftl-cooldown = остывает
wg-ship-admin-move-heading = Переместить корабль
wg-ship-admin-move-note = Перемещение мгновенное. Корабль сначала расстыковывается, ставится в ближайшее свободное место и останавливается. Станции и планеты отсюда переместить нельзя.
wg-ship-admin-move-to-me = Переместить ко мне
wg-ship-admin-move-x = X
wg-ship-admin-move-y = Y
wg-ship-admin-move-to-position = Отправить в эту позицию
wg-ship-admin-move-to-grid-heading = Отправить к другому гриду
wg-ship-admin-move-to-grid-note = Список гридов следует фильтру кораблей слева: «Корабли и порты» или «Все гриды». Выберите стыковочный узел, чтобы встать именно к нему; узел, занятый другим кораблём, выбрать нельзя.
wg-ship-admin-move-next-to = Отправить рядом с
wg-ship-admin-move-dock-at = Стыковаться к
wg-ship-admin-move-dock-any = Любой свободный узел
wg-ship-admin-move-dock-free = { $dock } (свободен)
wg-ship-admin-move-dock-used = { $dock } (занят: { $with })
wg-ship-admin-dock-unnamed = Узел { $number }
wg-ship-admin-move-unstick = Расцепить
wg-ship-admin-move-unstick-tooltip = Освобождает корабль, зацепившийся за другой грид или застрявший в обломках: расстыковывает, обрывает тросы и тяговые лучи на нём и ставит его неподвижно в ближайшее свободное место.
wg-ship-admin-move-orbit = Вернуть на орбиту
wg-ship-admin-move-orbit-tooltip = Поднимает корабль, севший на планету или летящий в её атмосфере, на орбиту планеты вместе с пристыкованными к нему кораблями.
wg-ship-admin-move-spot = точка на { $map }
wg-ship-admin-move-free-heading = Освободить застрявший корабль
wg-ship-admin-move-undock = Расстыковать
wg-ship-admin-move-undock-tooltip = Отпускает все стыковочные узлы корабля.
wg-ship-admin-move-halt = Остановить
wg-ship-admin-move-halt-tooltip = Останавливает корабль, который дрейфует или вращается.
wg-ship-admin-move-clear-pilots = Убрать пилотов
wg-ship-admin-move-clear-pilots-tooltip = Снимает всех со штурвалов, в том числе пилотов, застрявших на них.
wg-ship-admin-move-reset-ftl = Сбросить остывание прыжка
wg-ship-admin-move-reset-ftl-tooltip = Прекращает ожидание после прыжка, чтобы корабль мог сразу прыгнуть снова.
wg-ship-admin-move-ftl-lock-on = Путешествие с пристыкованными кораблями: включить
wg-ship-admin-move-ftl-lock-off = Путешествие с пристыкованными кораблями: выключить
wg-ship-admin-move-ftl-lock-tooltip = Пока включено, корабль уносит с собой, когда прыгает корабль, к которому он пристыкован.

## Вкладка «Системы»

wg-ship-admin-systems-radar = Радарная сигнатура
wg-ship-admin-systems-colour-hint = #RRGGBB
wg-ship-admin-systems-set-colour = Задать цвет
wg-ship-admin-systems-hidden = Скрыт с радара
wg-ship-admin-systems-hidden-tooltip = Радары других кораблей вообще его не показывают.
wg-ship-admin-systems-label-hidden = Название скрыто
wg-ship-admin-systems-label-hidden-tooltip = Радары показывают корпус, но не его название.
wg-ship-admin-systems-shields = Щиты
wg-ship-admin-systems-shields-status = Прочность щита: { $percent }%
wg-ship-admin-systems-shields-none = На этом корабле нет генератора щита.
wg-ship-admin-systems-shields-on = Поднять щиты
wg-ship-admin-systems-shields-off = Опустить щиты
wg-ship-admin-systems-shields-restore = Восстановить полностью
wg-ship-admin-systems-shields-restore-tooltip = Возвращает каждому генератору щита полную прочность и прекращает перезарядку или перегрузку, так что щиты сразу поднимаются, если они запитаны и подняты.
wg-ship-admin-systems-shields-strength-hint = от 0 до 100
wg-ship-admin-systems-shields-set = Задать прочность, %
wg-ship-admin-systems-shields-set-tooltip = Задаёт, сколько прочности остаётся у щитов. Ниже ста она спадает по мере восстановления генераторов.
wg-ship-admin-systems-power = Питание
wg-ship-admin-systems-power-on = Включить питание
wg-ship-admin-systems-power-off = Отключить питание
wg-ship-admin-systems-power-off-tooltip = Разряжает все батареи на борту и выключает автоматы. Экипаж вернёт питание, включив автоматы.
wg-ship-admin-systems-protect = Защиты
wg-ship-admin-systems-protect-blastproof = Взрывоустойчивость
wg-ship-admin-systems-protect-blastproof-tooltip = Взрывы и ЭМИ не вредят кораблю, а взрывные волны не ломают его пол.
wg-ship-admin-systems-protect-pacified = Умиротворение
wg-ship-admin-systems-protect-pacified-tooltip = Никто на борту не может драться.
wg-ship-admin-systems-protect-cleanupimmune = Защита от очистки
wg-ship-admin-systems-protect-cleanupimmune-tooltip = Очистка брошенных гридов никогда его не удаляет.
wg-ship-admin-systems-protect-gunsdisabled = Орудия корабля отключены
wg-ship-admin-systems-protect-gunsdisabled-tooltip = Его корабельные орудия не стреляют.
wg-ship-admin-systems-protect-ftlunrestricted = Без ограничений прыжка
wg-ship-admin-systems-protect-ftlunrestricted-tooltip = Он прыгает при любой массе, при других кораблях рядом и в зоны, закрытые для прыжков.

## Вкладка «Улучшения»

wg-ship-admin-upgrades-refits = Модернизации
wg-ship-admin-upgrades-refits-note = Бесплатно поднимает линию модернизации до уровня. Корабль после этого владеет этим уровнем, как если бы купил его в сухом доке.
wg-ship-admin-upgrades-tier = уровень { $tier } из { $max }
wg-ship-admin-upgrades-to-tier = До уровня { $tier }
wg-ship-admin-upgrades-parts = Детали машин
wg-ship-admin-upgrades-fit = Установить лучшие детали
wg-ship-admin-upgrades-fit-tooltip = Заменяет детали в каждой машине на борту лучшими в своём роде.
wg-ship-admin-upgrades-modifiers = Модификаторы корпуса
wg-ship-admin-upgrades-modifiers-note = Модификатор корпуса заменяет части корабля другими. Отменить его нельзя.
wg-ship-admin-upgrades-modify = Применить модификатор

## Вкладка «Опасная зона»

wg-ship-admin-danger-aboard = Игроков на борту: { $count }
wg-ship-admin-danger-event-heading = Нацелить событие на этот корабль
wg-ship-admin-danger-event-note = Событие на борту выбирает этот корабль и место на нём либо не срабатывает, но не уходит в другое место. Прибывающие корабли ставятся рядом с ним. Оно начинается после собственной задержки предупреждения, обычно 10–20 секунд, и записывается в журнал админов.
wg-ship-admin-danger-event-start = Запустить событие
wg-ship-admin-danger-event-aboard = На борту: { $name }
wg-ship-admin-danger-event-arrival = Прибытие: { $name }
wg-ship-admin-danger-eject-heading = Опустошить корабль
wg-ship-admin-danger-eject-note = Переносит всех игроков на борту и то, что они тащат, туда, где вы стоите.
wg-ship-admin-danger-eject = Перенести всех с борта ко мне
wg-ship-admin-danger-strip-heading = Снять до голого корпуса
wg-ship-admin-danger-strip-note = Убирает владельца, все документы, настройку доступа, слоты экипажа и станцию позднего входа корабля, оставляя бесхозный корпус, как на площадке подержанных кораблей. Всё, что на борту, остаётся.
wg-ship-admin-danger-strip = Раздеть корабль
wg-ship-admin-danger-delete-heading = Удалить корабль
wg-ship-admin-danger-delete-note = Удаляет корабль и всё на борту, кроме игроков: их вместе с ним не удаляют никогда.
wg-ship-admin-danger-bring = Сначала перенести игроков с борта ко мне
wg-ship-admin-danger-bring-tooltip = Если не отмечено, игроки остаются парить там, где был корабль.
wg-ship-admin-danger-delete = Удалить корабль

## Строки чата для игроков

wg-ship-admin-notice-lost = Администрация вывела { $ship } из вашего владения.
wg-ship-admin-notice-gained = Администрация сделала вас владельцем { $ship }.
wg-ship-admin-notice-access = Администрация изменила, кто может подняться на борт { $ship }.

## Результаты

wg-ship-admin-result-no-permission = У вас нет на это разрешения.
wg-ship-admin-result-gone = Этого корабля больше нет.
wg-ship-admin-result-unknown = Панель пока этого не умеет.
wg-ship-admin-result-scanned = Оценён корабль { $ship }.
wg-ship-admin-result-not-ship = Этот грид — станция или поверхность планеты, у него не может быть владельца.
wg-ship-admin-result-no-access = У этого грида нет корабельного доступа. Сначала назначьте владельца.
wg-ship-admin-result-offline = Этот игрок не подключён. Корабль можно передать только тому, кто в сети.
wg-ship-admin-result-hangar = Это ангарный корабль компании. Отметьте «Отвязать от ангара компании», чтобы передать его.
wg-ship-admin-result-transfer-failed = Не удалось выдать документ.
wg-ship-admin-result-transferred = Корабль { $ship } передан от { $from } к { $to }.
wg-ship-admin-result-already-owner = { $name } уже владеет им.
wg-ship-admin-result-owner-added = { $name } теперь совладеет кораблём { $ship }.
wg-ship-admin-result-not-owner = Этого владельца больше нет на корабле.
wg-ship-admin-result-last-owner = Это последний владелец. Вместо этого освободите корабль.
wg-ship-admin-result-owner-removed = { $name } больше не владелец корабля { $ship }.
wg-ship-admin-result-no-owner = У этого корабля нет владельца, которого можно снять.
wg-ship-admin-result-released = Корабль { $ship } освобождён. Теперь у него нет владельца.
wg-ship-admin-result-lock-refused = Ни одна карта владельца не может его открыть, поэтому замок запер бы их снаружи. Сначала назначьте владельца с ID-картой.
wg-ship-admin-result-locked = Корабль { $ship } заперт.
wg-ship-admin-result-unlocked = Корабль { $ship } отперт.
wg-ship-admin-result-mode-unavailable = Режим «{ $mode }» недоступен: у корабля нет связанного экипажа, компании или фракции корпуса для него.
wg-ship-admin-result-mode = Кораблю { $ship } задан режим «{ $mode }».
wg-ship-admin-result-allow-no-body = У этого игрока нет живого тела, чтобы нести ID-карту.
wg-ship-admin-result-allow-no-card = У { $name } нет при себе ID-карты.
wg-ship-admin-result-allow-no-record = В ID-карте { $name } нет записи об экипаже, поэтому ни одну дверь нельзя привязать к ней.
wg-ship-admin-result-allow-already = { $name } уже в списке, либо его карта держит документ.
wg-ship-admin-result-allow-added = { $name } добавлен в список допущенных корабля { $ship }.
wg-ship-admin-result-allow-missing = Этой записи больше нет в списке.
wg-ship-admin-result-allow-removed = { $name } удалён из списка допущенных корабля { $ship }.
wg-ship-admin-result-allow-cleared = Из списка допущенных корабля { $ship } очищено записей: { $count }.
wg-ship-admin-result-doors-reset = На корабле { $ship } сброшены правила дверей ({ $count }) и очищен код.
wg-ship-admin-result-fix-nothing = Для исправления ничего не отмечено.
wg-ship-admin-result-fix-running = На этом корабле уже идёт исправление.
wg-ship-admin-result-fix-started = Исправление корабля { $ship }: в очереди пунктов корпуса и повреждений — { $count }.
wg-ship-admin-result-fixed = Исправлен корабль { $ship }: плиток корпуса — { $tiles }, восстановлено деталей — { $parts }, вылечено деталей — { $healed }.
wg-ship-admin-result-snapshot = Снимок для ремонта корабля { $ship } переснят.
wg-ship-admin-result-no-snapshot = У этого корабля нет снимка для ремонта, чтобы по нему восстанавливать.
wg-ship-admin-result-restored = Корабль { $ship } восстановлен по снимку для ремонта.
wg-ship-admin-result-move-station = Этот грид — станция или поверхность планеты. Панель перемещает только корабли.
wg-ship-admin-result-move-no-body = У вас нет тела на карте, к которому можно переместить.
wg-ship-admin-result-move-bad-position = Эта позиция недопустима.
wg-ship-admin-result-move-bad-target = Выберите другой грид, куда отправить.
wg-ship-admin-result-move-failed = Там не нашлось свободного места.
wg-ship-admin-result-moved = Корабль { $ship } перемещён: { $where }.
wg-ship-admin-result-docked = Корабль { $ship } состыкован: { $where }.
wg-ship-admin-result-undocked = Корабль { $ship } расстыкован.
wg-ship-admin-result-halted = Корабль { $ship } остановлен.
wg-ship-admin-result-pilots-cleared = Пилоты корабля { $ship } убраны.
wg-ship-admin-result-ftl-lock-on = Корабль { $ship } теперь путешествует с кораблями, к которым пристыкован.
wg-ship-admin-result-ftl-lock-off = Корабль { $ship } больше не путешествует с кораблями, к которым пристыкован.
wg-ship-admin-result-ftl-ready = Его прыжковый привод уже готов.
wg-ship-admin-result-ftl-jumping = Он в середине прыжка. Дождитесь прибытия.
wg-ship-admin-result-ftl-reset = Остывание прыжка корабля { $ship } сброшено.
wg-ship-admin-result-bad-name = Название корабля — от 1 до { $max } символов.
wg-ship-admin-result-rename-failed = Не удалось переименовать корабль.
wg-ship-admin-result-renamed = Корабль «{ $old }» переименован в «{ $ship }».
wg-ship-admin-result-bad-colour = Это не цвет. Используйте hex, например #FFC000.
wg-ship-admin-result-iff = Радарная сигнатура корабля { $ship } изменена.
wg-ship-admin-result-no-shields = У этого корабля нет щитов, которые можно переключить.
wg-ship-admin-result-shields-on = Щиты корабля { $ship } подняты.
wg-ship-admin-result-shields-off = Щиты корабля { $ship } опущены.
wg-ship-admin-result-bad-strength = Прочность щита — число от 0 до 100.
wg-ship-admin-result-shields-restored = Щиты корабля { $ship } восстановлены до полной прочности.
wg-ship-admin-result-shields-strength = Щитам корабля { $ship } задана прочность { $percent }%.
wg-ship-admin-result-no-power = У этого корабля нет ни батарей, ни APC.
wg-ship-admin-result-power-on = Корабль { $ship } запитан.
wg-ship-admin-result-power-off = Корабль { $ship } обесточен.
wg-ship-admin-result-protect-on = Для корабля { $ship } включена защита «{ $protect }».
wg-ship-admin-result-protect-off = Для корабля { $ship } выключена защита «{ $protect }».
wg-ship-admin-result-bad-refit = Такой модернизации или уровня не существует.
wg-ship-admin-result-refit-no-parts = На корабле нет деталей, которые охватывает линия «{ $refit }».
wg-ship-admin-result-refit-started = Модернизация корабля { $ship }: { $refit }, в очереди деталей — { $count }.
wg-ship-admin-result-refitted = Корабль { $ship } модернизирован: { $refit } теперь уровня { $tier }.
wg-ship-admin-result-fitted = На корабле { $ship } установлены лучшие детали в машинах: { $count }.
wg-ship-admin-result-bad-modifier = Такого модификатора корпуса не существует.
wg-ship-admin-result-modified = К кораблю { $ship } применён модификатор «{ $modifier }».
wg-ship-admin-result-ejected = С корабля { $ship } к вам перенесено: { $count }.
wg-ship-admin-result-stripped = Корабль { $ship } снят до голого бесхозного корпуса.
wg-ship-admin-result-deleted = Корабль { $ship } удалён.
wg-ship-admin-result-bad-faction = Такой фракции не существует.
wg-ship-admin-result-faction = Корабль { $ship } теперь летает под флагом: { $faction }.
wg-ship-admin-result-bad-company = Такой компании больше не существует.
wg-ship-admin-result-company = Корабль { $ship } теперь летает под флагом компании { $company }.
wg-ship-admin-result-company-cleared = Корабль { $ship } больше не летает под флагом игровой компании.
wg-ship-admin-result-jump-failed = На корабле { $ship } нет свободного пола, чтобы вас поставить. Станьте призраком, чтобы перейти туда.
wg-ship-admin-result-jumped = Переход к кораблю { $ship }.
wg-ship-admin-result-spawned = Создан корабль { $ship }. Он выбран на странице кораблей.
wg-ship-admin-result-hopping = Он перелетает на планету или с неё. Дождитесь посадки.
wg-ship-admin-result-unstuck = Корабль { $ship } освобождён и поставлен в свободное место.
wg-ship-admin-result-not-on-planet = Корабль { $ship } не сидит на планете.
wg-ship-admin-result-orbit-refused = Корабль { $ship } не может взлететь: { $reason }
wg-ship-admin-result-orbit = Корабль { $ship } отправляется на орбиту.
wg-ship-admin-result-dock-occupied = Узел { $dock } занят кораблём { $with }.
wg-ship-admin-result-dock-no-fit = Ни один из стыковочных узлов корабля { $ship } не подходит к { $dock }.
wg-ship-admin-result-docked-at = Корабль { $ship } состыкован с { $dock } у { $where }.
wg-ship-admin-result-bad-event = Это событие нельзя нацелить на корабль.
wg-ship-admin-result-event-no-station = Корабль { $ship } не принадлежит ни одной станции, поэтому события не могут его найти. К нему можно отправить только прибывающие корабли.
wg-ship-admin-result-event = Событие «{ $event }» запущено на борту { $ship }.
wg-ship-admin-result-event-queued = Событие «{ $event }» нацелено на { $ship } и поставлено в очередь. Оно начнётся после задержки предупреждения; если на борту ничего не найдётся, вы узнаете здесь.
wg-ship-admin-result-event-arrival = Событие «{ $event }» запущено; его корабли прибудут рядом с { $ship }.
wg-ship-admin-result-event-arrival-partial = Событие «{ $event }» запущено, но рядом с { $ship } удалось поставить только { $arrived } из { $loaded } его кораблей.
wg-ship-admin-result-event-shared-station = Корабль { $ship } делит станцию { $station } с другими гридами, и событие на борту затронуло бы и их. К нему можно отправить только прибывающие корабли.
wg-ship-admin-result-event-no-map = Корабль { $ship } не на карте, поэтому ни одно событие не может его найти.
wg-ship-admin-result-event-refused = Событие «{ $event }» отказалось запускаться; возможно, не удалось загрузить его корабли.
wg-ship-admin-result-event-missed = Событие «{ $event }» не нашло на борту { $ship } ничего подходящего, поэтому там ничего не произошло.
wg-ship-admin-gone-ship = корабль, которого больше нет
wg-ship-admin-result-cleaned = Убрано мусора: { $trash }, вытерто луж и пятен: { $puddles }, исправлено светильников: { $lights }.
wg-ship-admin-note-no-snapshot = У него нет снимка для ремонта, поэтому недостающие корпус и детали не восстановлены.
wg-ship-admin-note-account-only = Зарегистрирован только на его учётную запись: { $reason }
wg-ship-admin-note-crew = Это корабль экипажа «{ $crew }», который продолжает появляться на борту.
wg-ship-admin-note-unlocked = Он был отперт, так как ещё ни одна карта владельца не могла его открыть; он запрётся сам, как только такая появится.
wg-ship-admin-note-untold = Не в сети, поэтому не уведомлены: { $names }.

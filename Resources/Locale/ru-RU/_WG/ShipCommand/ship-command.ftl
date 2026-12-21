cmd-wg_shipzone-desc = Показывает или переключает зоны корабля под командованием.
cmd-wg_shipzone-help = Использование: { $command } list <грид|here> | set <грид|here> <зона|all> <public|staff|locked|sealed>
cmd-wg_shipzone-line = { $id } ({ $name }): { $mode }, дверей: { $doors }
cmd-wg_shipzone-none = У этого корабля нет зон.
cmd-wg_shipzone-set = Зон переключено в { $mode }: { $count }.
cmd-wg_shipzone-bad-mode = Режим должен быть public, staff, locked или sealed.
cmd-wg_shipzone-bad-zone = У этого корабля нет зоны { $zone }.
cmd-wg_shipzone-hint-sub = Подкоманда
cmd-wg_ship-bad-grid = Это не ID сущности.
cmd-wg_ship-not-on-grid = Вы не стоите на гриде.
cmd-wg_ship-not-commanded = Эта сущность — не корабль под командованием или у неё нет зон.
cmd-wg_ship-hint-grid = ID грида или here
cmd-wg_shipcrew-desc = Показывает и укомплектовывает расписание экипажа корабля под командованием.
cmd-wg_shipcrew-help = Использование: { $command } list <грид|here> | staff <грид|here> [пост|all] | down|up <грид|here> <пост> | auto <грид|here> on|off
cmd-wg_shipcrew-auto = Автопополнение: { $auto }, не больше { $cap } в час, через { $delay } с после потери.
cmd-wg_shipcrew-line =
    { $slot } ({ $role }): { $state ->
        [held] занят: { $who }
        [player] занят: { $who }, игрок
        [down] снят с поста
       *[empty] пусто
    }
cmd-wg_shipcrew-staffed = Укомплектовано постов: { $count }.
cmd-wg_shipcrew-auto-set =
    Автопополнение { $auto ->
        [true] включено
       *[false] выключено
    }.
cmd-wg_shipcrew-no-slot = Поста { $slot } нет.
cmd-wg_shipcrew-hint-sub = Подкоманда
cmd-wg_shipcrew-hint-auto = on или off
cmd-wg_shipcrew-hint-slot = ID поста или all
cmd-wg_shipprice-desc = Показывает и правит ценовые правила корабля под командованием.
cmd-wg_shipprice-help = Использование: { $command } list <грид|here> | add <грид|here> <имя> <everyone|staff|officers|company:<id>> <услуги,...|all> <множитель> | toggle <грид|here> <имя|owner|admins> | remove <грид|here> <имя>
cmd-wg_shipprice-free = Владелец обслуживается бесплатно: { $owner }. Админы обслуживаются бесплатно: { $admins }.
cmd-wg_shipprice-line = { $name }: { $audience }, { $services }, x{ $multiplier }, включено { $enabled }
cmd-wg_shipprice-bad-rule = Аудитория — everyone, staff, officers или company:<id>; услуги — список через запятую или all; множитель от 0 до 10.
cmd-wg_shipprice-added = Правило { $name } задано.
cmd-wg_shipprice-toggled =
    { $name } теперь { $enabled ->
        [true] включено
       *[false] выключено
    }.
cmd-wg_shipprice-removed = Правило { $name } удалено.
cmd-wg_shipprice-no-rule = Правила { $name } нет.
cmd-wg_shipprice-hint-sub = Подкоманда
cmd-wg_shipprice-hint-name = Имя правила
cmd-wg_shipprice-hint-audience = Для кого
cmd-wg_shipprice-hint-services = Услуги через запятую или all
cmd-wg_shipprice-hint-multiplier = Множитель: 0 — бесплатно, 1 — обычно, больше 1 — дороже
cmd-wg_shipzone-hint-zone = ID зоны или all
cmd-wg_shipzone-hint-mode = Режим
cmd-wg_ship-not-yours = Менять настройки может только владелец корабля или админ, пока владелец это разрешает.
cmd-wg_shipcrew-stood =
    Пост { $slot } { $down ->
        [true] снят
       *[false] снова занят
    }.
cmd-wg_shipjobs-desc = Показывает, открывает и закрывает вакансии для игроков на корабле под командованием.
cmd-wg_shipjobs-help = Использование: { $command } list <грид|here> | open <грид|here> <должность> <число> | close <грид|here> <должность|all> | release <грид|here> <имя>
cmd-wg_shipjobs-line = { $job }: открыто { $open }; заняты: { $held }
cmd-wg_shipjobs-set = У { $job } теперь открыто мест: { $count }.
cmd-wg_shipjobs-closed-all = Все должности закрыты.
cmd-wg_shipjobs-no-job = У этого корабля нет должности { $job }.
cmd-wg_shipjobs-no-holder = Никто по имени { $who } не занимает должность на этом корабле.
cmd-wg_shipjobs-released = { $who } освобождён от должности; пост возвращается в расписание.
cmd-wg_shipjobs-hint-sub = Подкоманда
cmd-wg_shipjobs-hint-job = ID должности или all
cmd-wg_shipjobs-hint-who = Имя персонажа, занимающего должность
cmd-wg_shipjobs-hint-count = Открытых мест, от 0 до 10
cmd-wg_shippreset-desc = Показывает, сохраняет, загружает и удаляет ваши пресеты корабля под командованием.
cmd-wg_shippreset-help = Использование: { $command } list <грид|here> | save <грид|here> <имя> | load <грид|here> <имя> | delete <грид|here> <имя>
cmd-wg_shippreset-players-only = Пресеты принадлежат игрокам; запускайте из игры.
cmd-wg_shippreset-no-vessel = У этого корабля нет проекта, под которым хранить пресеты.
cmd-wg_shippreset-bad-name = Имя пресета — буквы, цифры, дефисы и подчёркивания, не длиннее { $max }.
cmd-wg_shippreset-none = У вас нет пресетов для { $vessel }.
cmd-wg_shippreset-line = { $name } (сохранён { $saved })
cmd-wg_shippreset-saved = Пресет { $name } для { $vessel } сохранён.
cmd-wg_shippreset-loaded = Пресет { $name } загружен.
cmd-wg_shippreset-deleted = Пресет { $name } удалён.
cmd-wg_shippreset-missing = У вас нет пресета { $name } для этого корабля.
cmd-wg_shippreset-full = У вас уже { $max } пресетов для { $vessel }, это максимум. Сначала удалите один или перезапишите его по имени.
cmd-wg_shippreset-failed = Пресет не удалось прочитать или записать; смотрите лог сервера.
cmd-wg_shippreset-hint-sub = Подкоманда
cmd-wg_shippreset-hint-name = Имя пресета
wg-shipcommand-preset-applied = Применён пресет корабля { $name }.
wg-shipcommand-preset-missing = Пресет корабля { $name } не найден; корабль сохраняет настройки с карты.
wg-shipcommand-relieved-1 = Меня сменил { $name }. Пост твой.
wg-shipcommand-relieved-2 = { $name }, принимай пост. Я сменяюсь.
wg-shipcommand-relieved-3 = Всё твоё, { $name }. Береги его.
wg-shipcommand-stood-down = Снимаюсь с поста. Смена окончена.
wg-shipcommand-wires-staff-only = Открыть эту панель может только персонал корабля.
wg-shipcommand-emag-staff-only = Емаг искрит о защиту корабля и ничего не делает.
wg-shipcommand-bottomless-no-eject = Запас этого фабрикатора только для печати. Листами он не выдаётся.
wg-shipcommand-bottomless-print-examine = Напечатано из бездонного запаса фабрикатора. Ни один покупатель это не возьмёт.

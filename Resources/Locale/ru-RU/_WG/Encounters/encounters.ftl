wg-encounter-ship-name = { $vessel } { $designation }
wg-encounter-name-convoy = Конвой { $designation }
wg-encounter-open-space = открытый космос
wg-encounter-name-patrol = Патруль ТСФ { $designation }
wg-encounter-name-freighter = Независимый грузовик { $designation }
wg-encounter-name-tsf-transport = Транспорт ТСФ { $designation }
wg-encounter-cargo-none = без груза
wg-encounter-cargo-general = генеральный груз
wg-encounter-cargo-food = продовольствие
wg-encounter-cargo-medical = медицинские припасы
wg-encounter-cargo-industrial = промышленные материалы
wg-encounter-cargo-parts = запчасти для кораблей
wg-encounter-cargo-munitions = боеприпасы
wg-encounter-cargo-arms = оружие и снаряжение
wg-encounter-cargo-luxury = предметы роскоши
wg-encounter-cargo-salvage = утиль и лом
wg-encounter-announce-freight-run = Говорит { $name }, входим в сектор с грузом: { $cargo }. Остановок: { $stops }, первая — { $destination }. Всех на нашем маршруте просим освободить путь.
wg-encounter-announce-tsf-transport = Всем судам, говорит { $name }, транспорт Объединённых Наций под конвоем, следуем в { $destination }. Держитесь дальше километра. Дважды предупреждать не будем.
# $need — fuel, thrusters или none. Настоящий вызов называет зарегистрированное имя корабля, как его показывают сканеры, позицию и чего не хватает.
wg-encounter-distress-adrift =
    Mayday, mayday. Говорит { $name }, дрейфуем в точке { $x }, { $y }. { $need ->
        [fuel] Генераторы сухие, батареи разряжены. Нужно доставить на борт топливо, чтобы их запустить.
        [thrusters] Двигатели разбиты. Нужен кто-то с ремонтным устройством или запасными двигателями.
       *[none] Мы потеряли ход. Просим помощи у любого судна.
    }
wg-encounter-zone-warn-label = ЗОНА ПРЕДУПРЕЖДЕНИЯ
wg-encounter-zone-attack-label = ЗОНА АТАКИ
wg-encounter-zone-warn-1 = { $intruder }, вы в { $distance } метрах от судна с ограниченным доступом. Смените курс и увеличьте дистанцию немедленно.
wg-encounter-zone-warn-2 = { $intruder }, вы в нашей зоне предупреждения. Немедленно отворачивайте, или по вам откроют огонь.
wg-encounter-zone-warn-3 = Судно { $intruder }, это предупреждение. Смените курс от нас. Не приближайтесь.
wg-encounter-zone-attack = { $intruder }, вас предупреждали. Огонь без ограничений.
wg-encounter-zone-unknown = Неопознанное судно
wg-encounter-zone-identify = Неопознанное судно в { $distance } метрах, вы в запретной зоне без IFF. Включите IFF или немедленно отворачивайте. Это были предупредительные выстрелы; следующие такими не будут.
wg-encounter-zone-seized = { $intruder }, ваши коды мертвы. Кто управляет этим кораблём? Ложитесь в дрейф и отвечайте, или мы открываем огонь.
wg-encounter-pirate-zone-warn-1 = { $intruder }, глуши двигатели и стой где стоишь. Мы подходим к борту.
wg-encounter-pirate-zone-warn-2 = Эй, { $intruder }. Ложись в дрейф и открывай трюм, и никто не пострадает.
wg-encounter-pirate-zone-warn-3 = { $intruder }, ты на { $distance } метров зашёл в наши охотничьи угодья. Глуши двигатель.
wg-encounter-pirate-zone-attack = Слишком медленно, { $intruder }. Жги их.
wg-encounter-name-pirates = Неопознанные налётчики { $designation }
wg-encounter-name-boarders = Пираты-абордажники { $designation }
wg-encounter-name-trader = Странствующий торговец { $designation }
wg-encounter-name-backup = Патруль ТСФ { $designation } под атакой
wg-encounter-announce-backup = Всем судам, всем судам, говорит { $name }. Ведём бой с пиратами-налётчиками, они превосходят нас огнём. Просим немедленной поддержки. Федерация платит по долгам.
wg-encounter-kill-bounty-paid = За убийство одного из { $company } на ваш счёт зачислено { $amount } кредитов.
wg-encounter-reward-capped = Вы достигли часового лимита выплат в { $cap } кредитов, поэтому ваша доля за { $name } урезана.
wg-encounter-reward-paid =
    За помощь { $name } на ваш счёт зачислено { $amount } { $amount ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-encounter-reward-paid-credits =
    За помощь { $name } на ваш счёт зачислено { $amount } { $amount ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }, а также выдано { $credits } военных кредитов.
wg-encounter-reward-thanks-tsf = Всем судам, ответившим на наш вызов: Федерация благодарит вас. Оплата произведена.
wg-encounter-reward-thanks-hauler = Кто бы вы ни были — спасибо. Отправили, сколько можем.
wg-encounter-announce-trader = { $name } проходит через сектор и торгует со всеми, кто подойдёт к борту. Ассортимент небольшой, цены низкие, возвратов нет.
wg-encounter-name-ambush = Грузовоз { $designation } под атакой
wg-encounter-name-station-blockade = Блокада налётчиков { $designation }
wg-encounter-announce-station-blockade = Всем судам: налётчики перекрыли подходы к { $origin }. Линии снабжения перерезаны, грузовики разворачиваются. Любое вооружённое судно, способное их прогнать, получит оплату.
wg-encounter-blockade-zone-warn-1 = { $intruder }, вы в { $distance } метрах от нашей линии. На эту станцию никто не входит и не выходит. Разворачивайтесь.
wg-encounter-blockade-zone-warn-2 = { $intruder }, этот путь закрыт. Разворачивайтесь немедленно.
wg-encounter-blockade-zone-warn-3 = Последнее предупреждение, { $intruder }. Эту блокаду никто не прорывает.
wg-encounter-blockade-zone-attack = { $intruder }, хотели прорваться — получайте. Огонь.
wg-encounter-sender-traffic = Управление движением сектора
wg-encounter-announce-freighter = { $name } входит в сектор у { $origin }, следует в { $destination } с генеральным грузом.
wg-encounter-announce-ambush = Mayday, mayday, mayday. { $name }. На нас напали налётчики, нам от них не уйти. Всем судам поблизости, нам нужны здесь стволы. Скорее, пожалуйста.
wg-encounter-preset-quiet = Спокойный сектор
wg-encounter-preset-standard = Обычный сектор
wg-encounter-preset-dangerous = Опасный сектор
wg-encounter-vote-title = Насколько опасен сектор в этом раунде?
wg-encounter-vote-initiator = Управление движением сектора
wg-encounter-vote-result = В этом раунде: { $preset }.
wg-encounter-resolution-expired = Истёк
wg-encounter-resolution-completed = Выполнен
wg-encounter-resolution-decided = Решён
wg-encounter-resolution-destroyed = Уничтожен
wg-encounter-resolution-ended = Завершён
# Окно энкаунтеров админа
wg-encounter-admin-title = Энкаунтеры
wg-encounter-admin-scheduler = Планировщик
wg-encounter-admin-enabled = Запускать энкаунтеры автоматически
wg-encounter-admin-paused = На паузе
wg-encounter-admin-next = Следующая попытка через { $time }
wg-encounter-admin-next-none = Не запущен
wg-encounter-admin-interval = Каждые (секунд)
wg-encounter-admin-to = до
wg-encounter-admin-cap = Не больше одновременно
wg-encounter-admin-apply = Применить
wg-encounter-admin-schedule-now = Выбрать сейчас
wg-encounter-admin-start = Запустить энкаунтер
wg-encounter-admin-distance = Метров к северу от вас
wg-encounter-admin-spawn = Запустить
wg-encounter-admin-prototype-manual = { $id } (только вручную)
wg-encounter-admin-search = Поиск
wg-encounter-admin-keep = Держать до завершения
wg-encounter-admin-tier-sector = Уровень угрозы сектора
wg-encounter-admin-tier = Уровень { $tier }
wg-encounter-admin-search-hint = имя, прототип, корабль или состояние
wg-encounter-admin-none = Энкаунтеров нет.
wg-encounter-admin-none-match = Ничего не найдено.
wg-encounter-admin-bad-input = Введите целые секунды, лимит и расстояние обычными числами.
wg-encounter-admin-bad-settings = Интервалы — от 30 до 86400 секунд, наибольший не меньше наименьшего, лимит — от 0 до 10.
wg-encounter-admin-gone = Этого энкаунтера или корабля больше нет.
wg-encounter-admin-expires = Истекает через { $time }
wg-encounter-admin-ship-gone = { $key }: исчез, сторона { $side }
wg-encounter-admin-teleport = Перейти
wg-encounter-admin-resolve = Завершить
wg-encounter-admin-end = Завершить и удалить
wg-encounter-admin-crew = Экипаж
wg-encounter-admin-preset = Пресет
wg-encounter-admin-budget = Использовано бюджета: { $cost } из { $budget }
wg-encounter-admin-start-round = Расставить энкаунтеры начала раунда
wg-encounter-admin-reveal = Раскрыть
wg-encounter-admin-tab-encounters = Идущие
wg-encounter-admin-tab-start = Запуск
wg-encounter-admin-tab-scheduler = Планировщик
wg-encounter-admin-show-resolved = Показывать завершённые
wg-encounter-admin-pick = Выберите энкаунтер слева.
wg-encounter-admin-start-search-hint = ID прототипа
wg-encounter-admin-prototype = Энкаунтер
wg-encounter-admin-tier-label = Угроза
wg-encounter-admin-prototype-running = { $label } (идёт)
wg-encounter-admin-list-entry =
    { $rank }{ $name } · кораблей: { $ships }{ $simulated ->
        [0] { "" }
       *[other] , симулируется { $simulated }
    }{ $resolved ->
        [1] { " " }(завершён)
       *[other] { "" }
    }
wg-encounter-admin-detail-prototype = Прототип: { $prototype }
wg-encounter-admin-detail-state = Состояние: { $state }
wg-encounter-admin-detail-age = Идёт { $age }
wg-encounter-admin-detail-pinned = Держится до завершения
wg-encounter-admin-detail-threat = Угроза { $threat }
wg-encounter-admin-ships = Корабли
wg-encounter-admin-ship-line = { $key }: { $name } · { $side } · { $status } · экипаж { $crew }
wg-encounter-admin-ship-status-gone = исчез
wg-encounter-admin-ship-status-building = создаётся
wg-encounter-admin-ship-status-simulated = симулируется
wg-encounter-admin-ship-status-disabled = выведен из боя
wg-encounter-admin-ship-status-real = создан
wg-encounter-admin-order = Отдать приказ
wg-encounter-admin-order-ship = Корабль
wg-encounter-admin-order-do = Приказ
wg-encounter-admin-order-target = Цель
wg-encounter-admin-order-go = Выполнить
wg-encounter-admin-target = { $name } ({ $players }), { $distance }
wg-encounter-admin-target-distance = { $km } км
wg-encounter-admin-target-elsewhere = другая карта
wg-encounter-admin-target-none = Нет кораблей игроков
wg-encounter-admin-order-extort = Вымогать
wg-encounter-admin-order-board = Абордаж
wg-encounter-admin-order-attack = Атаковать
wg-encounter-admin-order-follow = Следовать
wg-encounter-admin-order-cometome = Ко мне
wg-encounter-admin-order-hold = Держать позицию
wg-encounter-admin-order-resume = Вернуться к своим приказам
wg-encounter-admin-order-spawnnow = Создать сейчас
wg-encounter-admin-order-sendaway = Отослать
wg-encounter-admin-order-extort-hint = Идёт за целью ради пошлины: сближается, вызывает и берёт на абордаж тех, кто не платит.
wg-encounter-admin-order-board-hint = Догоняет цель, стыкуется и грабит её.
wg-encounter-admin-order-attack-hint = Атакует цель, потом держит позицию там, где окажется.
wg-encounter-admin-order-follow-hint = Держится рядом с целью, потом стоит на месте.
wg-encounter-admin-order-cometome-hint = Летит туда, где вы, и держит там позицию.
wg-encounter-admin-order-hold-hint = Останавливается, где есть.
wg-encounter-admin-order-resume-hint = Возвращается к приказам, с которыми был создан.
wg-encounter-admin-order-spawnnow-hint = Создаёт корпус и экипаж симулируемого корабля прямо сейчас, где бы он ни был.
wg-encounter-admin-order-sendaway-hint = Сворачивает энкаунтер: его корабли прыгают прочь, как только на борту никого не останется.
wg-encounter-admin-order-no-target = Выберите корабль игрока как цель приказа.
wg-encounter-admin-order-done = { $key }: { $order }.
wg-encounter-admin-order-resolved = Этот энкаунтер уже завершён.
wg-encounter-admin-order-building = Корабль создаётся; попробуйте чуть позже.
wg-encounter-admin-order-failed = Корабль не смог принять этот приказ.
wg-encounter-admin-order-not-extorter = Вымогать может только вымогатель.
wg-encounter-admin-order-boarding = Он уже берёт корабль на абордаж.
wg-encounter-admin-order-not-hunter = На абордаж может идти только абордажный корабль.
wg-encounter-admin-order-not-here = Нужно быть на карте корабля.
wg-encounter-admin-order-not-simulated = Этот корабль уже создан.
# Команда wg_encounter
cmd-wg_encounter-desc = Показывает, запускает и завершает энкаунтеры, а также запускает или ставит на паузу планировщик.
cmd-wg_encounter-help = Использование: { $command } list | spawn <прототип> [расстояние] [keep|jump] [tier=N] | end <энкаунтер> | schedule | pause | resume
cmd-wg_encounter-hint-sub = <подкоманда>
cmd-wg_encounter-hint-prototype = <прототип энкаунтера>
cmd-wg_encounter-hint-distance = [метров к северу от вас] [keep|jump]
cmd-wg_encounter-hint-keep = [держать до завершения | уйти прыжком как обычно]
cmd-wg_encounter-hint-tier = [tier=0..5, по умолчанию — угроза сектора]
cmd-wg_encounter-hint-uid = <сущность энкаунтера>
cmd-wg_encounter-list-line = { $uid } { $prototype } "{ $name }" { $state }, кораблей: { $ships }, начало { $x }, { $y }
cmd-wg_encounter-list-footer = Энкаунтеров: { $count }.
cmd-wg_encounter-state-active = Активен
cmd-wg_encounter-no-player = Чтобы запустить энкаунтер, нужно тело или призрак на карте.
cmd-wg_encounter-unknown = { $prototype } — не энкаунтер.
cmd-wg_encounter-bad-distance = { $arg } — не расстояние от 0 до 20000.
cmd-wg_encounter-bad-tier = { $arg } — не уровень угрозы от tier=0 до tier={ $max }.
cmd-wg_encounter-spawned = Запущен "{ $name }" как { $uid }.
cmd-wg_encounter-spawn-failed = { $prototype } не удалось запустить. Станционным энкаунтерам нужна станция на этой карте (маршрутам — две); иначе в логе сервера указано, какой корабль не создался.
cmd-wg_encounter-not-found = { $arg } — не энкаунтер.
cmd-wg_encounter-ended = { $uid } завершён, его корабли удалены.
cmd-wg_encounter-scheduled = Планировщик запустил { $uid }.
cmd-wg_encounter-not-scheduled = Планировщик ничего не запустил; причина в логе сервера.
cmd-wg_encounter-paused = Планировщик энкаунтеров на паузе.
cmd-wg_encounter-resumed = Планировщик энкаунтеров возобновлён.
wg-encounter-distress-attacked = Mayday, mayday! Говорит { $name }. Нас атакуют в точке { $x }, { $y }. Все суда, пожалуйста, нам нужна помощь!
wg-encounter-map-object = Контакт: { $name }
wg-encounter-map-object-ranked = Контакт: { $name } · угроза { $threat }
wg-encounter-threat-rank =
    Угроза: { $threat ->
        [0] нет
        [1] один шеврон
        [2] два шеврона
        [3] три шеврона
        [4] одна звезда
        [5] две звезды
       *[other] три звезды
    }
wg-encounter-threat-retrofit = Переоборудованные гражданские корпуса
wg-encounter-threat-gunship = Пиратские канонерки
wg-encounter-name-trader-surplus = Торговец армейскими излишками { $designation }
wg-encounter-announce-trader-surplus = { $name } в секторе со списанным военным имуществом. Оружие, снаряжение и боеприпасы по ценам для быстрой распродажи. Подходите к борту, держа руки на виду.
wg-encounter-name-trader-curios = Торговец диковинками { $designation }
wg-encounter-announce-trader-curios = { $name } проходит через сектор с антиквариатом и диковинками из поместий по всему фронтиру. По одной штуке, и завтра ничего из этого здесь уже не будет.
wg-encounter-name-trader-medic = Поставщик медикаментов { $designation }
wg-encounter-announce-trader-medic = { $name } в секторе с медицинским товаром: перевязка, автоинъекторы, таблетки и клиническое оборудование дешевле станционных цен, пока не закончатся.
wg-encounter-name-trader-shipwright = Корабел { $designation }
wg-encounter-announce-trader-shipwright = { $name } в секторе с корабельным оснащением прямо со стапеля: двигатели, гироскопы, приводы, шлюзы и платы к ним. Подходите к борту со списком переоснащения.
wg-encounter-name-trader-fence = Пиратский скупщик { $designation }
wg-encounter-announce-trader-fence = { $name } везёт товар через сектор без лишних вопросов. Оружие, снаряжение и дешёвая контрабанда; любой, кто подойдёт к борту мирно, может посмотреть.
# Крупная засада
wg-encounter-name-ambush-large = Грузовик { $designation } под атакой
wg-encounter-announce-ambush-large = Mayday, mayday, mayday. { $name }. Нас зажали два налётчика, наши пушки их не сдержат. Все суда поблизости, нам нужна помощь сейчас. Заплатим, сколько сможем.
# Застрявшие грузовики. Сигнал о дрейфе — wg-encounter-distress-adrift выше.
wg-encounter-name-stranded = Обездвиженный грузовик { $designation }
wg-encounter-reward-thanks-stranded = У нас снова есть тяга. Кто бы вы ни были — спасибо. Отправили, сколько можем.
# Ложный mayday. Подаётся сразу, в общем канале, кораблём-приманкой. В отличие от настоящего, не называет
# зарегистрированного имени и позиции, говорит только, что двигатель потерян, и называет класс корпуса, которого нет на сканере.
wg-encounter-announce-false-mayday = Mayday, mayday. Говорит грузовоз класса «Брут», дрейфуем и теряем питание. Двигателя больше нет. Подходите к борту и стыкуйтесь, любое судно. Долго мы не продержимся.
# Корпуса обитателей
wg-encounter-name-hulk = Брошенный корпус { $designation }
wg-encounter-announce-hulk = Управление движением всем судам: { $name }, дрейфует без регистрации, без питания, не отвечает ни на одном канале. Сканеры показывают движение на борту. Корпус ничей; кто его зачистит и оформит документы, тот его и получит.
wg-salvage-claim-gone = Корабля из этих документов больше нет.
wg-salvage-claim-taken = У этого корабля уже есть владелец.
wg-salvage-claim-not-aboard = Чтобы заявить права на корабль, нужно быть на его борту.
wg-salvage-claim-no-card = Нужна ID-карта без купчей на корабль, чтобы на неё записать корабль.
wg-salvage-claim-failed = Реестр не принимает заявку.
wg-salvage-claim-done = { $ship } записан на вас.
# Купчие кораблей энкаунтеров
wg-encounter-deed-name = купчая на { $ship }
wg-encounter-deed-gone = Корабля из этой купчей больше нет.
wg-encounter-deed-already = { $ship } уже постоянный.
wg-encounter-deed-done = { $ship } теперь постоянный. Он никогда не исчезнет.
wg-encounter-ambush-sprung-1 = Мило, что вы прилетели. Никакого mayday не было. Глушите двигатели и открывайте трюмы, наши друзья уже на подходе.
wg-encounter-ambush-sprung-2 = Достаточно близко. Двигатель, кстати, в порядке. Выключайтесь и готовьтесь к абордажу, или корабли у вас за спиной откроют огонь.
wg-encounter-ambush-sprung-3 = Спасибо, что ответили. Спасать здесь нужно только вас. Глушите двигатели, мы забираем корабль.
wg-encounter-announce-false-mayday-large = Mayday, mayday. Говорит грузовик класса «Олимп», дрейфуем, свет гаснет. Двигателя больше нет. Подходите к борту и стыкуйтесь, пожалуйста. Долго мы не продержимся.
# Стычки
wg-encounter-name-skirmish-patrol = Патруль против налётчиков { $designation }
wg-encounter-announce-skirmish-patrol = Управление движением всем судам: { $name }. Патруль ТСФ загнал пиратов-налётчиков, сейчас начнётся перестрелка. Ни те, ни другие на вызовы не отвечают. Держитесь в стороне, если не собираетесь вставать на чью-то сторону.
wg-encounter-name-skirmish-bands = Соперничающие налётчики { $designation }
wg-encounter-announce-skirmish-bands = Управление движением всем судам: { $name }. Две банды налётчиков встретились в открытом космосе и сводят старые счёты. Ни те, ни другие на вызовы не отвечают. Держитесь подальше от обеих или выберите сторону.
wg-encounter-name-skirmish-corsairs = Патруль против корсаров { $designation }
wg-encounter-announce-skirmish-corsairs = Управление движением всем судам: { $name }. Патруль ТСФ зажал экипаж корсаров RedSail в открытом космосе. Ожидается плотный огонь. Кто окажется между ними — сам по себе.
wg-encounter-name-skirmish-hostile = Затяжной бой { $designation }
wg-encounter-announce-skirmish-hostile = Управление движением всем судам: { $name }. Две вооружённые стороны выясняют отношения в открытом космосе, и обе стреляют по всему, что приближается. Не подходите ни к одной.
wg-encounter-reward-thanks-skirmish-tsf = Патруль ТСФ судам, что встали рядом с нами: ваша помощь отмечена и оплачена.
wg-encounter-reward-thanks-skirmish-pirates = Для чужака ты неплохо дерёшься. Вот доля того, что мы с них сняли.
wg-encounter-reward-thanks-skirmish-corsairs = RedSail помнит услуги. Бери свою долю и лети дальше.
# Транспорт чёрного рынка. Распространяется только слух, после того как кто-то с ним сразился.
wg-encounter-name-blackmarket = Незарегистрированный транспорт { $designation }
wg-encounter-announce-blackmarket = У управления движением сектора есть неподтверждённые сообщения о стрельбе вокруг { $name }, судна, которого нет ни в одном манифесте. Что бы оно ни везло, это без лицензии. Держите дистанцию.
wg-encounter-blackmarket-zone-warn-1 = { $intruder }, вы в { $distance } метрах от частного судна. Разворачивайтесь. Дважды просить не будем.
wg-encounter-blackmarket-zone-warn-2 = { $intruder }, это частный груз, и что бы вам ни показалось, вы ничего не видели. Увеличьте дистанцию.
wg-encounter-blackmarket-zone-warn-3 = Вы влезаете в то, что вас не касается, { $intruder }. Летите дальше.
wg-encounter-blackmarket-zone-attack = { $intruder }, это был ваш последний шанс. Огонь.
# Флот Династии Фаэтона. Строки его зоны никого не называют по имени, потому что враждебные стычки используют их для каждого корабля.
wg-encounter-name-pdv-patrol = Патруль Династии { $designation }
wg-encounter-name-pdv-transport = Конвой снабжения Династии { $designation }
wg-encounter-announce-pdv-transport = Всем судам, говорит { $name }, конвой снабжения Династии Фаэтона под охраной Авангарда, следуем в { $destination }. Всем судам держаться дальше километра. Дважды предупреждать не будем.
wg-encounter-pdv-zone-warn-1 = { $intruder }, вы в { $distance } метрах от судна Авангарда. Увеличьте дистанцию немедленно, именем Султана.
wg-encounter-pdv-zone-warn-2 = { $intruder }, вы в зоне предупреждения Авангарда. Немедленно отворачивайте, или по вам откроют огонь.
wg-encounter-pdv-zone-warn-3 = Судно { $intruder }, говорит Авангард. Смените курс и держитесь от нас подальше. Это последняя любезность.
wg-encounter-pdv-zone-attack = { $intruder }, вас предупреждали. Пушки Султана спущены с цепи.
wg-encounter-name-pdv-backup = Патруль Династии { $designation } под атакой
wg-encounter-announce-pdv-backup = Всем судам, всем судам, говорит { $name }. На нас напали истребители Федерации, они превосходят нас огнём. Просим немедленной поддержки. Авангард платит по долгам, и с процентами.
wg-encounter-reward-thanks-pdv = Всем судам, ответившим на наш вызов: Авангард благодарит вас, и Султан помнит. Оплата произведена.
wg-encounter-announce-pdv-backup-reavers = Всем судам, всем судам, говорит { $name }. На нас напали налётчики-Рейверы, они превосходят нас огнём. Просим немедленной поддержки. Авангард платит по долгам, и с процентами.
wg-encounter-announce-pdv-frigate-reavers = Всем судам, всем судам, говорит { $name }. Стая Рейверов атакует нас со всех сторон, мы получаем попадания быстрее, чем успеваем отвечать. Любое вооружённое судно, атакуйте Рейверов. Авангард платит по долгам, и с процентами.
wg-encounter-announce-pdv-capital-reavers = Всем судам, всем судам, говорит { $name }. Боевая банда Рейверов бросилась на нас, наши щиты отказывают. Любое вооружённое судно, атакуйте Рейверов. Султан не забывает долгов.
wg-encounter-name-skirmish-navies = Соперничающие патрули { $designation }
wg-encounter-announce-skirmish-navies = Управление движением всем судам: { $name }. Патруль ТСФ и патруль Династии встретились в открытом космосе, сейчас начнётся перестрелка. Ни те, ни другие на вызовы не отвечают. Держитесь в стороне, если не собираетесь вставать на чью-то сторону.
wg-encounter-name-skirmish-pdv-corsairs = Патруль Династии против корсаров { $designation }
wg-encounter-announce-skirmish-pdv-corsairs = Управление движением всем судам: { $name }. Патруль Династии поймал экипаж корсаров RedSail в открытом космосе и намерен его добить. Ожидается плотный огонь. Кто окажется между ними — сам по себе.
wg-encounter-reward-thanks-skirmish-pdv = Патруль Авангарда судам, что встали рядом с нами: ваша помощь отмечена, и казна Султана за неё заплатила.
# Фрегаты под атакой
wg-encounter-name-frigate = Фрегат ТСФ { $designation } под атакой
wg-encounter-announce-frigate = Mayday, mayday, всем судам, говорит { $name }. Пиратская стая окружила нас, налётчики и истребители со всех сторон, наши пушки не справляются. Любое вооружённое судно, атакуйте пиратов. Федерация заплатит, и заплатит щедро.
wg-encounter-name-pdv-frigate = Фрегат Династии { $designation } под атакой
wg-encounter-announce-pdv-frigate = Всем судам, всем судам, говорит { $name }. Ударная группа Федерации атакует нас со всех сторон, мы получаем попадания быстрее, чем успеваем отвечать. Любое вооружённое судно, атакуйте истребители Федерации. Авангард платит по долгам, и с процентами.
# Тяжёлые и необычные патрули
wg-encounter-name-patrol-heavy = Тяжёлый патруль ТСФ { $designation }
wg-encounter-announce-patrol-heavy = Управление движением всем судам: { $name }. Канонерка Федерации с эскортом некоторое время будет стоять у { $destination }. Всем судам рекомендуется держать дистанцию.
wg-encounter-name-pdv-patrol-heavy = Тяжёлый патруль Династии { $designation }
wg-encounter-announce-pdv-patrol-heavy = Управление движением всем судам: { $name }. Канонерка Авангарда с эскортом некоторое время будет стоять у { $destination }. Всем судам рекомендуется держать дистанцию.
wg-encounter-name-ussp-patrol = Остатки Союза { $designation }
wg-encounter-announce-ussp-patrol = Управление движением всем судам: { $name }. Военные корабли Союза удерживают позицию в открытом космосе и не отвечают ни на чьи вызовы. Всем судам рекомендуется обходить их стороной.
wg-encounter-ussp-zone-warn-1 = { $intruder }, вы в { $distance } метрах внутри пространства Союза. На ваших картах его нет. На наших — есть. Разворачивайтесь.
wg-encounter-ussp-zone-warn-2 = Судно { $intruder }, говорит военный корабль Союза. Ваша компания здесь ничего не значит. Смените курс от нас.
wg-encounter-ussp-zone-warn-3 = { $intruder }, мы не сдались и не ведём переговоров. Увеличьте дистанцию.
wg-encounter-ussp-zone-attack = { $intruder }, за Союз. Огонь.
# Битва флотов с капитальными кораблями
wg-encounter-name-fleet-battle = Сражение капитальных флотов { $designation }
wg-encounter-announce-fleet-battle = ТРЕВОГА ГАММА. Управление движением всем судам: { $name }. Целестинское соглашение нарушено. Капитальный корабль Федерации с завесой фрегатов встретил боевую группу Династии в открытом космосе, идёт бой. Всем гражданским судам держаться подальше. Оба флота призывают любое вооружённое судно, готовое за них сражаться.
# Капитальные корабли под атакой
wg-encounter-name-capital = Капитальный корабль ТСФ { $designation } под атакой
wg-encounter-announce-capital = Mayday, mayday, всем судам, говорит { $name }. Пиратская флотилия окружила нас, налётчики и истребители со всех сторон, они берут на абордаж наши повреждённые секции. Любое вооружённое судно в секторе, атакуйте пиратов. Федерация запомнит, кто пришёл.
wg-encounter-name-pdv-capital = Капитальный корабль Династии { $designation } под атакой
wg-encounter-announce-pdv-capital = Всем судам, всем судам, говорит { $name }. Ударное крыло Федерации бросилось на нас, наши щиты отказывают. Любое вооружённое судно, атакуйте Федерацию. Султан не забывает долгов.
# Суперкапитальные корабли под атакой
wg-encounter-name-supercapital = Суперкапитальный корабль ТСФ { $designation } под атакой
wg-encounter-announce-supercapital = Mayday, mayday, всем судам, говорит { $name }. Вся пиратская флотилия обрушилась на «Чэнду»: тяжёлые корабли, налётчики и истребители со всех сторон, наши щиты сдают. Это последний авианосец Федерации. Каждое вооружённое судно в секторе, атакуйте пиратов. Федерация не забудет, кто пришёл.
wg-encounter-name-pdv-supercapital = Суперкапитальный корабль Династии { $designation } под атакой
wg-encounter-announce-pdv-supercapital = Всем судам, всем судам, говорит { $name }. Ударные силы Федерации всем, что у них есть, обрушились на «Юпитер», наши щиты отказывают. Это флагман Авангарда. Каждое вооружённое судно в секторе, атакуйте Федерацию. Султан не забывает долгов, и этого не забудет.
# Битва флотов с суперкапитальными кораблями
wg-encounter-name-fleet-battle-large = Генеральное сражение флотов { $designation }
wg-encounter-announce-fleet-battle-large = ТРЕВОГА ЭПСИЛОН. Управление движением всем судам: { $name }. Целестинское соглашение нарушено. Федерация и Династия ввели в бой суперкапитальные корабли вместе с капитальными кораблями и крыльями истребителей. В открытом космосе идёт полномасштабное сражение флотов. Всем гражданским судам немедленно покинуть трассы сектора. Оба флота призывают каждое вооружённое судно, готовое за них сражаться.
wg-encounter-name-trader-exotic = Торговцы экзотикой { $designation }
wg-encounter-announce-trader-exotic = { $name } в секторе под охраной Blackhawk с корабельными орудиями, точками крепления и системами, которых нет ни в одном каталоге. Серьёзные покупатели могут подойти к борту. Остальным напоминаем: охрана здесь не для красоты.
# Патрули фрегатов, капитальных и суперкапитальных кораблей
wg-encounter-name-frigate-patrol = Фрегатный патруль ТСФ { $designation }
wg-encounter-announce-frigate-patrol = Управление движением всем судам: { $name }. Фрегат Федерации с крылом истребителей некоторое время будет стоять у { $destination }. Судам Династии рекомендуется держаться подальше.
wg-encounter-name-pdv-frigate-patrol = Фрегатный патруль Династии { $designation }
wg-encounter-announce-pdv-frigate-patrol = Управление движением всем судам: { $name }. Фрегат Авангарда с крылом истребителей некоторое время будет стоять у { $destination }. Судам Федерации рекомендуется держаться подальше.
wg-encounter-name-capital-patrol = Капитальный патруль ТСФ { $designation }
wg-encounter-announce-capital-patrol = Управление движением всем судам: { $name }. Капитальный корабль Федерации «Флисса» с крылом истребителей стоит у { $destination }. Судам Династии рекомендуется держаться подальше.
wg-encounter-name-pdv-capital-patrol = Капитальный патруль Династии { $designation }
wg-encounter-announce-pdv-capital-patrol = Управление движением всем судам: { $name }. Капитальный корабль Авангарда «Сатурн» с крылом истребителей стоит у { $destination }. Судам Федерации рекомендуется держаться подальше.
wg-encounter-name-supercapital-patrol = Суперкапитальный патруль ТСФ { $designation }
wg-encounter-announce-supercapital-patrol = Управление движением всем судам: { $name }. Суперкапитальный корабль Федерации «Чэнду» с крылом истребителей стоит у { $destination }. Судам Династии рекомендуется держаться подальше.
wg-encounter-name-pdv-supercapital-patrol = Суперкапитальный патруль Династии { $designation }
wg-encounter-announce-pdv-supercapital-patrol = Управление движением всем судам: { $name }. Суперкапитальный корабль Авангарда «Юпитер» с крылом истребителей стоит у { $destination }. Судам Федерации рекомендуется держаться подальше.
# Торговцы, отвечающие на вызов; вызывающий может попросить их остановиться, чтобы пристыковаться.
wg-encounter-trader-hail-greet = Торговец на связи, идём своим ходом. Чем можем помочь?
wg-encounter-trader-hail-holding = Торговец на связи. Держим позицию, подходите к борту, когда будете готовы.
wg-encounter-trader-hail-stop = Остановитесь, мы идём на стыковку.
wg-encounter-trader-hail-leave = Неважно.
wg-encounter-trader-hail-stopping = Понял. Держим позицию { $minutes } мин. Стыкуйтесь, когда будете готовы.
wg-encounter-trader-hail-cannot = Простите, здесь мы остановиться не можем.
wg-encounter-trader-hail-farewell = Счастливого пути.
wg-encounter-admin-target-anchor = якорь реальности

## StarHorizon: вкладка лагерей (кнопка «Лагерь ИИ» с админ-вкладки)
wg-encounter-admin-tab-camps = Лагеря
wg-encounter-admin-camps = Лагеря NPC
wg-encounter-admin-camps-hint = Лагерь ставится там, где вы стоите (нужен пол). Нужен флаг Spawn.
wg-encounter-admin-camp = Лагерь:
wg-encounter-admin-camp-spawn = Поставить здесь
wg-encounter-admin-camp-sent = Команда отправлена, ответ в консоли.
wg-encounter-admin-camp-ship = Посадить шаттл рядом (только на планете)
wg-encounter-admin-camp-tents = Палатки и реквизит
wg-encounter-admin-camp-guards = Своё число NPC у костра:
wg-encounter-admin-camp-guards-hint = Без галочки берётся число из прототипа лагеря. Охрана на шаттле считается отдельно.

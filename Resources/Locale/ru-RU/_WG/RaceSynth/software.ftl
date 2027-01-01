ent-WGActionPrograms = Программы
    .desc = Загружать, закрывать и раздавать программы в вашей голове. Пока они работают, вы быстрее голодаете.
ent-WGProgramStickBatch = флешка с программой «Серия»
    .desc = Носитель с программой для КПБ. На этикетке написано «СЕРИЯ».
ent-WGProgramStickTwoHands = флешка с программой «Две руки»
    .desc = Носитель с программой для КПБ. На этикетке написано «ДВЕ РУКИ».
ent-WGProgramStickHeatRouting = флешка с программой «Отвод тепла»
    .desc = Носитель с программой для КПБ. На этикетке написано «ОТВОД ТЕПЛА».

wg-program-batch = Серия
wg-program-batch-desc = Сделайте одну работу инструментом, и она повторится на следующем подходящем предмете рядом, до 12 раз. Расходники тратятся каждый раз. Прервётся, если сдвинуться, получить удар или убрать инструмент. Только стройка, сварка и ремонт.
wg-program-two-hands = Две руки
wg-program-two-hands-desc = Начните работу одной рукой, смените руку и начните вторую. Обе идут в полтора раза дольше. Только стройка, сварка и ремонт, и не в боевом режиме.
wg-program-heat-routing = Отвод тепла
wg-program-heat-routing-desc = Тепло разгона уходит не в корпус, а в выбранную руку или ногу. Когда она раскалится, её приводы сгорят, и тепло снова пойдёт в корпус. Если отвод тепла прервался, 3 минуты ни одна конечность его не примет.
wg-program-brownout = Экономия
wg-program-brownout-desc = Пока вы не двигаетесь, расход заряда вчетверо меньше.

wg-software-stick-examine = На ней [color=#ffb000]{ $program }[/color], программа для КПБ. Занимает блоков памяти: { $blocks }.
wg-software-stick-no-core = Прочитать её может только КПБ.
wg-software-stick-known = Вы уже знаете эту программу.
wg-software-stick-read = Вы считываете программу «{ $program }». Флешка теперь пуста.

wg-software-loaded = Программа «{ $program }» запущена.
wg-software-closed = Программа «{ $program }» закрыта.
wg-software-busy = Вы загружаете другую программу.
wg-software-full = Не хватает памяти. Сначала закройте что-нибудь.
wg-software-needs-chassis = Этой программе нужно шасси с батареей и приводами. Ваше тело из плоти.
wg-software-needs-food = Тело из плоти платит за программы едой, а вы не едите.
wg-software-starving = Вы умираете от голода. Поешьте, прежде чем запускать программы.
wg-software-starved = Вы умираете от голода, и программы закрываются.
wg-software-batch-done = «Серия» остановлена. Сделано работ: { $count }.
wg-software-heat-wait = Конечность принимала тепло меньше { $minutes } мин. назад. Другую выбрать пока нельзя.
wg-software-heat-ruined = Сгорели приводы: { $part }!

wg-software-offer-radio = Могу поделиться копией программы «{ $program }». Запросите её в своём списке программ.
wg-software-offer-wait = Вы только что предлагали программу. Подождите полминуты.
wg-software-offer-gone = Это предложение уже снято.
wg-software-no-trinary = Копии передаются по троичному каналу, а у вас его нет.
wg-software-ask = { $name } просит по троичному каналу копию программы «{ $program }». Нажмите на значок, чтобы отправить.
wg-software-ask-sent = Вы просите копию.
wg-software-ask-busy = Ответа пока нет. Попробуйте чуть позже.
wg-software-copy-start = Копирование началось. Оно займёт минуту.
wg-software-copy-busy = Копии передаются только по одной.
wg-software-copy-done = Теперь у вас есть копия программы «{ $program }».
wg-software-copy-sent = Ваша копия дошла.
wg-software-copy-stopped = Копирование остановлено.
wg-software-copy-lost = Связь пропала, а с ней и копия.

wg-software-alert-name = Запрос программы
wg-software-alert-desc = Кто-то просит копию программы, которую вы предлагаете. Нажмите, чтобы отправить её по троичному каналу, или не трогайте, чтобы отказать.

# Раздел на панели шасси и отдельное окно. Заглавными, как и вся панель.
wg-software-window = Программы
wg-software-ui-heading = ПРОГРАММЫ
wg-software-ui-memory = ПАМЯТЬ { $gauge } { $used } ИЗ { $max } БЛОКОВ
wg-software-ui-tip-memory = Программа загружается 5 секунд. Каждая, кроме «Экономии», увеличивает расход заряда на четверть. Перезагрузка закрывает все. Новые программы бывают на флешках: используйте флешку в руке, чтобы её считать.
wg-software-ui-tip-memory-flesh = Программа загружается 5 секунд. Каждая ускоряет голод на величину обычного, а при истощении все закрываются. Новые программы бывают на флешках: используйте флешку в руке, чтобы её считать.
wg-software-ui-empty = ПРОГРАММ ПОКА НЕТ. ИСПОЛЬЗУЙТЕ ФЛЕШКУ С ПРОГРАММОЙ, ЧТОБЫ ЕЁ СЧИТАТЬ.
wg-software-ui-needs-chassis = НУЖНО ШАССИ
wg-software-ui-needs-food = НУЖНА ЕДА
wg-software-ui-starving = СЛИШКОМ СИЛЬНЫЙ ГОЛОД
wg-software-ui-loading = ЗАГРУЗКА { $program }: { $seconds } С
wg-software-ui-idle = ГОТОВО
wg-software-ui-program = { $program } ({ $blocks })
wg-software-ui-running = РАБОТАЕТ
wg-software-ui-closed = ЗАКРЫТА
wg-software-ui-load = ЗАПУСТИТЬ
wg-software-ui-close = ЗАКРЫТЬ
wg-software-ui-tip-load = Загружает или закрывает эту программу.
wg-software-ui-offer = ПРЕДЛОЖИТЬ
wg-software-ui-unoffer = ОТОЗВАТЬ
wg-software-ui-tip-offer = Сообщает всем на троичном канале, что у вас можно попросить копию. Перед отправкой вас спросят ещё раз. Своя программа останется у вас.
wg-software-ui-heat = ТЕПЛО УХОДИТ В: { $limb }
wg-software-ui-heat-none = КОРПУС
wg-software-ui-heat-next = ДРУГАЯ КОНЕЧНОСТЬ
wg-software-ui-tip-heat = Выбирает следующую руку или ногу для тепла разгона. При разгоне нога греется и сама по себе, поэтому рука продержится дольше.
wg-software-ui-copying = КОПИРОВАНИЕ { $program } ОТ { $name }: { $seconds } С
wg-software-ui-stop = СТОП
wg-software-ui-tip-stop = Останавливает копирование.
wg-software-ui-offers = ПРЕДЛАГАЮТ ПО ТРОИЧНОМУ КАНАЛУ
wg-software-ui-unlinked = НЕТ ТРОИЧНОГО КАНАЛА: ОБМЕН ПРОГРАММАМИ НЕДОСТУПЕН
wg-software-ui-tip-unlinked = Копии передаются по троичному радиоканалу, он должен быть встроен в ваше тело.
wg-software-ui-offer-line = { $program } ОТ { $name }
wg-software-ui-ask = ПОПРОСИТЬ
wg-software-ui-tip-ask = Просит копию. Если владелец согласится, копирование займёт минуту.

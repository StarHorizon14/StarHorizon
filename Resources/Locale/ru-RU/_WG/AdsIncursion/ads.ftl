wg-sector-faction-ads = Автоматическая система обороны
wg-company-ads-name = Автоматическая система обороны
wg-company-ads-description = Древний флот машин, который снова проснулся и буквально исполняет свои директивы. Он разоружает флоты и Рейверов, держит свою землю, не трогая станций, и выводит из строя тех, кто ему мешает. Он не охотится и не останавливается.
wg-ads-notice-entered = ДИРЕКТИВА: вы входите в запретную зону Автоматической системы обороны ({$callsign}). Ваше судно будет опрошено. Из строя выводятся только объявленные угрозы и нападающие.
wg-ads-notice-left = ДИРЕКТИВА: вы покидаете запретную зону Автоматической системы обороны ({$callsign}). Опрос закрыт. Подчинение отмечено.
wg-ads-title-captain = Командное ядро
wg-ads-title-pilot = Блок пилотирования
wg-ads-title-radio-operator = Блок связи
wg-ads-title-gunner = Блок управления огнём
wg-ads-title-engineer = Реакторный блок
wg-ads-title-deckhand = Блок обслуживания
wg-ads-title-marine = Сторожевой блок
wg-ads-name-node = Узел АСО
wg-ads-name-sentinel = Страж АСО
wg-ads-name-sweep = Дозор АСО
wg-ads-name-interdictor = Перехватчик АСО
wg-ads-name-deployment = Развёртывание АСО
wg-ads-name-dreadnought = Дредноут АСО
wg-ads-cargo-tech = древняя техника АСО
wg-ads-zone-warn-1 = ДИРЕКТИВА О РАЗОРУЖЕНИИ. {$intruder}, вы в запретной зоне, глубина {$distance} м. Огонь ведётся только по объявленным угрозам и нападающим. Вы одна из них. Уходите.
wg-ads-zone-warn-2 = ДИРЕКТИВА О РАЗОРУЖЕНИИ. {$intruder}, вы внесены в список угроз. Обесточьте орудия и уходите.
wg-ads-zone-warn-3 = ПОСЛЕДНЕЕ ПРЕДУПРЕЖДЕНИЕ. {$intruder}, вы в запретной зоне, глубина {$distance} м, и внесены в список угроз. Уходите немедленно.
wg-ads-zone-hail-question = ЗАПРОС. ЯВЛЯЕТЕСЬ ЛИ ВЫ УГРОЗОЙ ДЛЯ АВТОМАТИЧЕСКОЙ СИСТЕМЫ ОБОРОНЫ?
wg-ads-zone-hail-yes = ДА
wg-ads-zone-hail-no = НЕТ
wg-ads-zone-hail-declared = УГРОЗА ОБЪЯВЛЕНА. ВАШЕ СУДНО БУДЕТ ВЫВЕДЕНО ИЗ СТРОЯ.
wg-ads-zone-hail-cleared = ОТВЕТ ЗАПИСАН. ВЫ НЕ ЦЕЛЬ. НЕ СТРЕЛЯЙТЕ ПО БЛОКАМ АСО.
wg-ads-zone-attack = Время на подчинение вышло. {$intruder}: судно будет выведено из строя.
guide-entry-wg-ads = Автоматическая система обороны
wg-ads-watch = Дозор сектора
wg-ads-anomaly-alert = Тревога: аномалия
wg-ads-announcement-wrap = [font size=14][bold]{$sender}:[/font][font="WGAdsSynth" size=10]
    {$message}[/bold][/font]
wg-ads-place-origin = центр сектора
wg-ads-tier-0 = Сон
wg-ads-tier-1 = Пробуждение
wg-ads-tier-2 = Активность
wg-ads-tier-3 = Тревога
wg-ads-tier-4 = Укрепление
wg-ads-tier-5 = Захват сектора
wg-ads-tier-rising = Угроза Автоматической системы обороны растёт: {$tier}. Узлов: {$nodes}, ячеек: {$cells}. Награда за узел: {$bounty} { $bounty ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-ads-tier-falling = Угроза Автоматической системы обороны падает: {$tier}. Узлов: {$nodes}, ячеек: {$cells}. Награда за узел: {$bounty} { $bounty ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-ads-node-founded = Включился узел Автоматической системы обороны: {$callsign}, {$range} км от станции {$station}, пеленг {$bearing}. Награда: {$bounty} { $bounty ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-ads-node-regrouped = Автоматическая система обороны снова проснулась. Новый узел: {$callsign}, {$range} км от станции {$station}, пеленг {$bearing}. Награда: {$bounty} { $bounty ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-ads-node-broken = Узел АСО разбит: {$callsign}, {$range} км от станции {$station}, пеленг {$bearing}. Освобождено ячеек: {$cells}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-dormant = Автоматическая система обороны уснула. Её узлов больше нет, сектор чист.
wg-ads-dreadnought-activated = ОБНОВЛЕНИЕ ДИРЕКТИВЫ. Активирован дредноут: {$callsign}. Вражеские крепости будут нейтрализованы.
wg-ads-dreadnought-destroyed = Дредноут АСО уничтожен: {$callsign}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    } Автоматическая система обороны уснула навсегда.
wg-ads-deployment-launched = АСО отправила развёртывание в {$callsign}, {$range} км от станции {$station}, пеленг {$bearing}. Остановите его, пока оно не включилось.
wg-ads-deployment-arrived = Развёртывание АСО прибыло и стало узлом: {$callsign}, {$range} км от станции {$station}, пеленг {$bearing}. Награда: {$bounty} { $bounty ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-ads-deployment-stopped = Развёртывание АСО в {$callsign} остановлено. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-sentinel-lost = Страж АСО уничтожен: {$callsign}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-sweep-destroyed = Дозор АСО уничтожен: {$callsign}. Ячейка свободна. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-sweep-destroyed-held = Дозор АСО уничтожен: {$callsign}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-interdict-warning = ДИРЕКТИВА О РАЗОРУЖЕНИИ. Перехватчик АСО идёт к судну {$ship} для опроса, пеленг {$bearing}, {$range} км.
wg-ads-hunt-warning = ДИРЕКТИВА ОБ УНИЧТОЖЕНИИ. {$ship}: судно напало на имущество АСО. Дозор летит его уничтожить, пеленг {$bearing}, {$range} км.
wg-ads-stolen-warning = ДИРЕКТИВА О ВОЗВРАТЕ. {$ship}: судно украдено у АСО. Дозор летит его уничтожить, пеленг {$bearing}, {$range} км.
wg-ads-mining-warning = ДИРЕКТИВА. {$ship}, эти ресурсы под охраной. Прекратите добычу, иначе судно будет внесено в список угроз.
wg-ads-mining-declared = УГРОЗА ЗАПИСАНА. {$ship}: судно не прекратило добычу и будет выведено из строя.
wg-ads-challenge-launched = Перехватчик АСО идёт в {$callsign}, чтобы отбить ячейку. Сейчас её держит {$holder}. {$range} км от станции {$station}, пеленг {$bearing}.
wg-ads-challenge-won = Ячейку {$callsign} заняла Автоматическая система обороны.
wg-ads-challenge-lost = Перехватчик АСО уходит из {$callsign}.
wg-ads-challenge-destroyed = Перехватчик АСО уничтожен: {$callsign}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-picket-destroyed = Пост АСО уничтожен: {$callsign}. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-clearing = Пространство АСО очищается: {$cells}. Дроны вернутся через {$minutes} мин. Покините район.
wg-ads-retaken = Ячейка {$callsign} отбита у Автоматической системы обороны. { $paid ->
        [0] Награду никто не получил.
       *[other] Награда выплачена: {$bounty}.
    }
wg-ads-retake-name = отвоевание {$callsign}
wg-ads-legend = {$faction}: {$tier}, узлов: {$nodes}, ячеек: {$cells}, награда {$bounty}
wg-ads-legend-dormant = {$faction}: спит, узлов нет
wg-ads-legend-finished = {$faction}: покончено, осталось узлов: {$nodes}, ячеек: {$cells}
wg-ads-round-end = Автоматическая система обороны удерживала ячеек, самое большее: {$peak}. Узлов включено: {$founded}, разбито: {$broken}. Уничтожено дозоров и стражей: {$sweeps}, остановлено развёртываний: {$deployments}. Игроки отбили ячеек: {$retaken}.
wg-ads-round-end-challenges = АСО оспорила ячеек: {$challenged}. Побед: {$won}, поражений: {$lost}.
wg-ads-round-end-dormant = Сколько раз АСО засыпала: {$count}.
wg-ads-round-end-dreadnought = Дредноутов АСО активировано: {$activated}, уничтожено: {$destroyed}. Крепостей Рейверов разбито с их участием: {$strongholds}.
wg-ads-round-end-finished = АСО уснула навсегда, когда уничтожили её дредноут.
wg-ads-speech-verb-name = Синтетик

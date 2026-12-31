## Команда администратора

cmd-wg_shiftend-desc = Досрочно завершает смену: запускает отсчёт до конца раунда и открывает всем игрокам панель, чтобы рассчитаться откуда угодно.
cmd-wg_shiftend-help = Использование: wg_shiftend <минуты 1-59> | cancel | status
cmd-wg_shiftend-hint = <минуты> | cancel | status
wg-shift-end-started = Конец смены объявлен. Раунд закончится через { $minutes } мин.
wg-shift-end-cancelled = Конец смены отменён.
wg-shift-end-status-off = Конец смены не объявлен.
wg-shift-end-status-on = Конец смены объявлен. Раунд закончится примерно через { $minutes } мин.
wg-shift-end-status-no-countdown = Конец смены объявлен, но отсчёт до конца раунда отозван.
wg-shift-end-error-not-in-round = Конец смены можно объявить только во время раунда.
wg-shift-end-error-active = Конец смены уже объявлен.
wg-shift-end-error-not-active = Конец смены не объявлен.
wg-shift-end-error-minutes = Укажите время в целых минутах, от 1 до 59.

## Окно администратора

wg-shift-end-admin-button = Конец смены
wg-shift-end-admin-title = Досрочный конец смены
wg-shift-end-admin-help = Запускает отсчёт до конца раунда и открывает каждому игроку панель: продать корабль, положить деньги в банк и уйти в криосон. Дайте отсчёту дойти до конца, а не перезапускайте раунд вручную.
wg-shift-end-admin-minutes = Минут до конца раунда
wg-shift-end-admin-start = Объявить конец смены
wg-shift-end-admin-cancel = Отменить

## Объявления

wg-shift-end-announcement = Смена заканчивается досрочно. Раунд закончится через { $time } { $units }. Через панель конца смены продайте корабль и положите деньги в банк.
wg-shift-end-announcement-sender = Командование сектора
wg-shift-end-cancelled-announcement = Досрочный конец смены отменён.

## Панель игрока

ent-WGActionShiftEndPanel = Панель конца смены
    .desc = Смена заканчивается досрочно. Продайте корабль и положите деньги в банк откуда угодно.
wg-shift-end-title = Конец смены
wg-shift-end-intro-early = Смена заканчивается досрочно.
wg-shift-end-intro-lost = Всё, что вы не продадите и не положите в банк, пропадёт в конце раунда.
wg-shift-end-countdown = Раунд закончится через { $time }
wg-shift-end-countdown-off = Отсчёт до конца раунда отозван.
wg-shift-end-section-ship = Корабль
wg-shift-end-no-ship = На вашей ID-карте нет документа на корабль.
wg-shift-end-ship-quote = { $ship }: верфь зачислит { $amount } на ваш счёт.
wg-shift-end-ship-voucher = { $ship }: получен по ваучеру, поэтому сдаётся бесплатно.
wg-shift-end-sell-ship = Продать корабль (всех на борту перенесёт на станцию)
wg-shift-end-section-bank = Банк
wg-shift-end-balance = На счёте: { $bank }
wg-shift-end-no-bank = Нет банковского счёта.
wg-shift-end-cash-held = Кредитов в руках и карманах: { $amount }
wg-shift-end-deposit = Положить в банк наличные при себе
wg-shift-end-amount = Сумма
wg-shift-end-withdraw = Снять
wg-shift-end-section-leave = Уход
wg-shift-end-cryo-note = Всё, что у вас при себе, останется здесь, поэтому сначала продайте корабль и положите деньги в банк.
wg-shift-end-cryo = Уйти в криосон сейчас

## Результаты

wg-shift-end-no-shipyard = Верфь станции сейчас не принимает корабли.
wg-shift-end-ship-refused = Верфь отказалась покупать корабль.
wg-shift-end-ship-sold = Корабль продан. Всех, кто был на борту, перенесло на станцию.
wg-shift-end-no-cash = У вас нет при себе кредитов.
wg-shift-end-cryo-not-alive = Уйти в криосон могут только живые.
wg-shift-end-cryo-passenger = Сначала опустите { $name }.
wg-shift-end-cryo-no-pod = Нет свободной криокапсулы.
wg-shift-end-contract-reason = смена заканчивается досрочно.

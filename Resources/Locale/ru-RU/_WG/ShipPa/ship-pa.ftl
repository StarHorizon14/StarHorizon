# Коды обстановки корабельного оповещения (Resources/Prototypes/_WG/ShipPa/alert_codes.yml).
ship-alert-code-green = Зелёный код
ship-alert-code-green-desc = Обычный режим. Известных угроз нет.
ship-alert-code-green-announcement = Всему экипажу: состояние зелёное. Вернуться к обычной работе.
ship-alert-code-yellow = Жёлтый код
ship-alert-code-yellow-desc = Повышенная готовность. Ждать приказов.
ship-alert-code-yellow-announcement = Всему экипажу: состояние жёлтое. Закрепить незакреплённое оборудование и ждать на своих постах.
ship-alert-code-red = Красный код
ship-alert-code-red-desc = Идут боевые действия. Боевая тревога.
ship-alert-code-red-announcement = Всему экипажу: состояние красное. Боевая тревога, задраить все отсеки. Это не учения.
ship-alert-code-black = Чёрный код
ship-alert-code-black-desc = Гибель корабля неизбежна. Покинуть корабль.
ship-alert-code-black-announcement = Всему экипажу: покинуть корабль. Пройти к ближайшей спасательной капсуле или стыковочному порту. Это не учения.
# Боевая тревога.
ship-pa-general-quarters-announcement = Боевая тревога, боевая тревога. Всему экипажу занять боевые посты.
ship-pa-general-quarters-secure = Отбой боевой тревоги. Экипажу вернуться к обычной службе.
# Объявления.
ship-pa-sender = Оповещение { $ship }
ship-pa-unknown-ship = Неизвестное судно
# Облачко над каждым динамиком; клиент рисует BubbleHeader/BubbleContent как обычную речь.
ship-pa-bubble = [BubbleHeader][bold]{ $sender }[/bold][/BubbleHeader] [BubbleContent][color={ $color }]{ $message }[/color][/BubbleContent]
ship-pa-announce-cooldown = Система оповещения ещё перезапускается. Подождите немного перед следующим объявлением.
ship-pa-announce-no-speakers = На борту нет исправных динамиков оповещения.
# Осмотр динамика.
ship-pa-speaker-examine-ok = Индикатор ровно горит зелёным. Динамик готов передавать объявления.
ship-pa-speaker-examine-damaged = Индикатор мигает жёлтым, из решётки слышен слабый треск помех.
ship-pa-speaker-examine-broken = Решётка треснула, динамик молчит. В таком виде он сигнал не передаст.
ship-pa-speaker-examine-unpowered = Индикатор не горит. Нет питания.
# Консольные команды (Content.Server/_WG/ShipPa/Commands/ShipPaCommands.cs).
cmd-shippa_announce-desc = Передаёт объявление по оповещению корабля.
cmd-shippa_announce-help = Использование: { $command } <грид> <текст...>
cmd-shippa_code-desc = Устанавливает код тревоги корабля.
cmd-shippa_code-help = Использование: { $command } <грид> <WGShipCodeX>
cmd-shippa_gq-desc = Включает или выключает боевую тревогу на корабле.
cmd-shippa_gq-help = Использование: { $command } <грид> <true|false>
cmd-shippa_speakers-desc = Показывает динамики оповещения корабля и их состояние.
cmd-shippa_speakers-help = Использование: { $command } <грид>
cmd-shippa_speakers-online = { $online }/{ $total } в сети
# Общие ошибки и подсказки команд.
cmd-shippa-invalid-grid = '{ $grid }' — не грид.
cmd-shippa-invalid-code = '{ $code }' — не код тревоги корабля.
cmd-shippa-no-speakers = На этом гриде нет исправных динамиков оповещения; никто ничего не услышал.
cmd-shippa-hint-code = <код тревоги корабля>
cmd-shippa-hint-active = <true|false>
# Руководство.
guide-entry-ship-pa = Корабельное оповещение

## Звуки из интернета с консоли

ship-pa-sound-disabled = Оповещение не принимает внешний звук.
ship-pa-sound-cooldown =
    { $seconds ->
        [one] Подождите { $seconds } секунду, прежде чем заказывать следующий трек.
        [few] Подождите { $seconds } секунды, прежде чем заказывать следующий трек.
       *[other] Подождите { $seconds } секунд, прежде чем заказывать следующий трек.
    }
ship-pa-sound-refused = Оповещение это воспроизводить не будет.
ship-pa-sound-queued = Трек загружается. Каждый слушатель услышит его, как только получит.
ship-pa-playlist-added = Добавлено в очередь под номером { $position }.
ship-pa-playlist-full = Очередь заполнена. Дождитесь конца трека или уберите один из очереди.
ship-pa-subtitle-title = { $ship } · оповещение
ship-distress-radio = MAYDAY, MAYDAY, MAYDAY. Говорит { $ship }, требуется срочная помощь в точке { $x }, { $y }.
ship-distress-radio-cancel = Говорит { $ship }. Отменяем сигнал бедствия.
ship-distress-announcement = Сигнал бедствия отправлен. Корабль отмечен на всех радарах.
ship-distress-announcement-cancel = Сигнал бедствия отменён.
ship-distress-announcement-lapsed = Сигнал бедствия истёк. Отправьте новый, если помощь всё ещё нужна.
ship-distress-cooldown = Подождите { $seconds } с, прежде чем отправлять новый сигнал бедствия.
ship-distress-marker = SOS: { $ship }
ui-options-ship-pa-volume = Корабельное оповещение

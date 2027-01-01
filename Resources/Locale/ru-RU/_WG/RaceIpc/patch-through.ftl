# Машина выводит собеседника в эфир через свою рацию.
ent-WGIpcOnAirSign = табличка «В эфире»

wg-ipc-patch-verb-category = Вывести в эфир
wg-ipc-patch-verb-desc = Предложить линию на этом канале. Если собеседник согласится, всё, что он скажет вслух, минуту будет идти в эфир.
wg-ipc-patch-alert-name = Линия в эфир
wg-ipc-patch-alert-desc = Кто-то рядом предлагает вывести вас в эфир через свою рацию. Нажмите, чтобы согласиться. Всё, что вы скажете вслух, минуту будет слышно на его канале. Шёпот останется между вами.

wg-ipc-patch-offer-self = Вы предлагаете линию на канале «{ $channel }»: { THE($guest) }.
wg-ipc-patch-offer-guest = { CAPITALIZE(THE($host)) } предлагает вам линию на канале «{ $channel }». Нажмите на значок, чтобы согласиться.
wg-ipc-patch-asked = { CAPITALIZE(THE($guest)) } уже получает приглашение.
wg-ipc-patch-failed = { CAPITALIZE(THE($host)) } сейчас не может открыть линию.

wg-ipc-patch-busy = Ваша линия уже открыта.
wg-ipc-patch-soon = Линию можно будет открыть снова через { $seconds } сек.
wg-ipc-patch-no-channel = В вашей рации нет этого канала.
wg-ipc-patch-no-charge = Заряда батареи не хватает на линию.
wg-ipc-patch-hungry = Вы слишком голодны, чтобы питать линию. Сначала поешьте.
wg-ipc-patch-taken = { CAPITALIZE(THE($guest)) } уже на другой линии.
wg-ipc-patch-guest-soon = { CAPITALIZE(THE($guest)) } недавно был(а) на линии. Снова можно через { $seconds } сек.
wg-ipc-patch-far = { CAPITALIZE(THE($guest)) } слишком далеко.

wg-ipc-patch-open-guest = Вы в эфире на { $seconds } сек. Стойте на месте и говорите громко.
wg-ipc-patch-dropped = Линия глотает эти слова. На канале их никто не слышит.
wg-ipc-patch-on-air = В ЭФИРЕ: { $channel }
wg-ipc-patch-examine = [color=#ff5a5a]В ЭФИРЕ на канале «{ $channel }», на линии собеседник.[/color]
wg-ipc-patch-examine-guest = [color=#ff5a5a]В ЭФИРЕ на канале «{ $channel }».[/color]

# Объявления на самом канале и имя у каждой реплики.
wg-ipc-patch-notice-open = Линия открыта. Вывожу собеседника в эфир, ваши ответы звучат здесь вслух.
wg-ipc-patch-notice-close = Линия закрыта.
wg-ipc-patch-name = { $guest } (через { $host })

wg-ipc-patch-end-time = Линия закрывается. Минута вышла.
wg-ipc-patch-end-moved = Линия обрывается. Кто-то из вас сдвинулся.
wg-ipc-patch-end-power = Линия обрывается. Не хватило питания.
wg-ipc-patch-end-channel = Линия обрывается. Канал пропал.
wg-ipc-patch-end-out = Линия обрывается.

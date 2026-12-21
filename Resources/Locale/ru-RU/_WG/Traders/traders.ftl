# NPC-торговцы


## Разговор

trader-busy = Минутку, пожалуйста.
trader-put-on-table = Положите на стол, пожалуйста.
trader-not-your-id = Это не ваш ID.
trader-short = Не хватает { $amount }.
trader-request-item = Дайте, пожалуйста, ваш { $thing }.
trader-thing-payment = ID или наличные
trader-thing-id = ID
trader-thing-id-voucher = ID или ваучер на корабль
trader-thing-deed-id = ID корабля
trader-cannot-help = С этим я помочь не могу.
trader-wont-trade = Торговец не хочет иметь с вами дела.
trader-verb-talk = Поговорить
trader-confirm-yes = Да, давайте.
trader-confirm-no = Неважно.

## Окна

trader-dialogue-window-title = Разговор
trader-shop-window-title = На продажу
trader-shop-zone-cash = Наличные в зоне: { $amount }
trader-shop-zone-id = ID в зоне: { $name }
trader-shop-zone-none = В зоне ничего нет.
trader-shop-balance = На счету: { $amount }
trader-shop-basket-title = Ваш заказ
trader-shop-basket-empty = Пока ничего не выбрано.
trader-shop-total = Итого: { $amount }
trader-shop-purchase = Купить
trader-shop-clear = Очистить
trader-shop-search = Поиск...
trader-shop-search-empty = Ничего не найдено.
trader-shop-stock-left = { $name } (осталось { $count })
trader-wanderer-greeting = Приветствую, космолётчик! Всё должно уйти, и по таким ценам уйдёт.
trader-wanderer-farewell = Счастливого полёта. Пока передумаете, меня уже не будет.
trader-wanderer-prompt-shop = Что у тебя есть?
trader-wanderer-response-shop = Всего понемногу, ничего помногу. Смотрите.
trader-wanderer-prompt-who = Откуда у тебя всё это?
trader-wanderer-response-who = Отсюда и оттуда. Наследство, утиль, партия в карты. Всё достаточно честно.
trader-shop-empty = Сейчас ничего нет в наличии.
trader-shop-thanks = Приятно иметь с вами дело.

## Посылки

trader-parcel-open-verb = Открыть
trader-parcel-examine = Внутри предметов: { $count }.

## Чек магазина

trader-shop-receipt-name = Товарный чек
trader-shop-receipt-header = [head=2]{ $trader }[/head]
    Покупатель: { $customer }
    { $time }
trader-shop-receipt-line = { $count }x { $item } — { $price }
trader-shop-receipt-total =
    Итого: { $total }
    Оплачено: { $paid }
    Сдача: { $change }

## Заправка

trader-refuel-not-docked = Ваш корабль здесь не пристыкован.
trader-refuel-no-ship = Не вижу вашего корабля.
trader-refuel-full = Баки уже полные.
trader-refuel-quote = Генераторов: { $count }, { $cost }.
trader-refuel-done = Всё готово.
trader-refuel-receipt-name = Чек за заправку
trader-refuel-receipt-header = [head=2]{ $trader }[/head]
    Обслужен: { $customer }
    Корабль: { $ship }
    { $time }
trader-refuel-receipt-line = { $generator }: { $amount } ед. { $fuel } — { $price }
trader-refuel-receipt-total =
    Итого: { $total }
    Оплачено: { $paid }
    Сдача: { $change }

## Продавец кораблей

trader-shipyard-no-selling = Я их только продаю. Отведите её к продавцу подержанных кораблей.
trader-shipyard-prompt-unassign = Хочу отказаться от документов на корабль.
trader-shipyard-response-unassign = Покажите карту.
trader-shipyard-unassign-confirm = Вычеркнуть { $ship } из вашей карты? Корабль останется на месте, но по документам он больше не ваш, и его двери вас не узнают.
trader-shipyard-unassigned = Готово. { $ship } больше не на вашей карте, можете покупать другой.
trader-shipyard-prompt-rename = Хочу переименовать свой корабль.
trader-shipyard-response-rename = Новая краска в документах? Покажите карту.
trader-shipyard-rename-ask = И как теперь будет называться { $ship }?
trader-shipyard-rename-placeholder = Новое название корабля
trader-shipyard-rename-cancelled = Значит, оставляем старое название.
trader-shipyard-renamed = Готово. Теперь это { $ship }.
trader-shipyard-papers-refused = Сейчас я не могу изменить эти документы.
trader-shipyard-papers-refused-reason = Сейчас я не могу изменить эти документы. { $reason }
trader-text-submit = Подтвердить
trader-shipyard-sold = Он весь ваш. Летайте аккуратно.
trader-shipyard-cash-only = Я не могу списать с вашего счёта, так что вся сумма должна лежать на прилавке наличными. Сдачу получите.
trader-shipyard-counter-cash-label = На прилавке:{ " " }
trader-shipyard-unknown-design = Неизвестный проект
trader-shipyard-receipt-name = Чек о покупке судна
trader-shipyard-receipt-header = [head=2]{ $trader }[/head]
    Покупатель: { $customer }
    { $time }
trader-shipyard-receipt-line = { $ship } ({ $design }) — { $price }

## Подержанные корабли

trader-used-window-title = Площадка
trader-used-empty = Сейчас на площадке пусто. Загляните, когда кто-нибудь сдаст корабль.
trader-used-buy = Купить
trader-used-row-detail = { $design } — один владелец: { $seller }
trader-used-no-ship = Не вижу корабля на этом ID.
trader-used-quote = Могу дать { $amount } за { $ship }.
trader-used-sale-refused = Боюсь, в таком виде я его не возьму.
trader-used-sale-refused-reason = Боюсь, в таком виде я его не возьму. { $reason }
trader-used-sale-done = { $amount }, сразу на ваш счёт. Приятно иметь дело.
trader-used-sale-done-cash = { $amount }, наличными на прилавке. Приятно иметь дело.
trader-used-quote-voucher = { $ship } куплен по ваучеру, так что я его заберу, но денег за него не будет.
trader-used-sale-done-voucher = Он снят с вашего ваучера. Приятно иметь дело.
trader-used-gone = Кто-то вас опередил.
trader-used-load-failed = Он не выходит с верфи. Ваши деньги снова на столе.
trader-used-sold = { $ship } продан! Без возвратов и обменов.
trader-used-no-session = Мне нужен настоящий покупатель для оформления.
trader-used-deed-failed = Документы не проходят. Я вернул деньги на ваш счёт; корабль остаётся на площадке.
trader-used-deed-failed-cash = Документы не проходят. Ваши деньги снова на прилавке; корабль остаётся на площадке.
trader-used-new-stock = Новинка на площадке: { $ship }, { $design } — { $price }.
trader-used-sale-receipt-name = Чек о сдаче судна
trader-used-sale-receipt-header = [head=2]{ $trader }[/head]
    Продавец: { $seller }
    { $time }
trader-used-sale-receipt-line = { $ship } — { $amount }
trader-used-buy-receipt-name = Чек о покупке подержанного судна
trader-used-buy-receipt-header = [head=2]{ $trader }[/head]
    Покупатель: { $customer }
    { $time }
trader-used-buy-receipt-line = { $ship } ({ $design }), бывший владелец { $seller } — { $price }

## Корвин Эшгроув — продавец кораблей (shipyard_dealer.yml)

trader-shipyard-greeting = Хотите записать корпус на своё имя?
trader-shipyard-farewell = Чистого неба.
trader-shipyard-prompt-civilian = Какие корабли продаются?
trader-shipyard-response-civilian = Весь гражданский каталог. Не торопитесь.
trader-shipyard-prompt-expedition = Есть что-нибудь для экспедиций?
trader-shipyard-response-expedition = Корпуса дальнего действия, прошу.
trader-shipyard-prompt-sr = Я из персонала колонии — что в служебном списке?
trader-shipyard-response-sr = Служебный список. Полномочия говорят сами за себя.
trader-shipyard-prompt-who = Чем вы занимаетесь?
trader-shipyard-response-who = Корвин Эшгроув, продажи напрямую с завода. Каждый корпус в моём каталоге сходит с линии нетронутым и сразу записывается на вас. Обратно не выкупаю — если корабль надоел, сдачей занимается Бенни дальше по залу.

## Бенни Соколов — продавец подержанных кораблей (used_ship_salesman.yml)

trader-used-greeting = Подходите — пинаете колёса или подписываете бумаги?
trader-used-farewell = Знаете, где меня найти.
trader-used-prompt-lot = Что у вас на площадке?
trader-used-response-lot = Смотрите. Каждый из них прилетел сюда своим ходом.
trader-used-prompt-sell = Хочу продать свой корабль.
trader-used-response-sell = Посмотрим, сколько он стоит.
trader-used-prompt-who = Чем вы занимаетесь?
trader-used-response-who = Бенни Соколов, приём и перепродажа. Пристыкуйте его здесь, и я выкуплю его по рыночной цене, деньги на счёт в ту же минуту. Через несколько минут он снова на площадке ровно в том виде, в каком вы его оставили, с небольшой наценкой. Всё продаётся как есть, и каждая сделка окончательна.

## Дара Восс — торговец на топливном доке (fuel_technician.yml)

trader-fuel-tech-greeting = Чем могу помочь?
trader-fuel-tech-farewell = Осторожнее с парами на выходе.
trader-fuel-tech-prompt-shop = Что у вас есть на продажу?
trader-fuel-tech-response-shop = Вот что у меня есть!
trader-fuel-tech-prompt-refuel = Можете заправить мой корабль?
trader-fuel-tech-response-refuel = Дайте взглянуть.
trader-fuel-tech-prompt-who = Кто вы?
trader-fuel-tech-response-who = Я Дара Восс, заведую топливным доком Caelestinus Central. Продаю топливную плазму, уран и бананиум, банки IRE и сварочное топливо. Дайте ID вашего корабля, и я заправлю все генераторы на борту по рыночной цене.
trader-surplus-greeting = Без резких движений, и мы поладим. Хотите вооружиться?
trader-surplus-farewell = Не направляйте это на меня на выходе.
trader-surplus-response-shop = Всё отслужило, почти всё работает. Смотрите.
trader-surplus-response-who = Интенданты уходят на пенсию. Склады закрываются. Кто-то должен всё это забрать.
trader-curios-greeting = А, покупатель с чувством прекрасного. Прошу, входите.
trader-curios-farewell = Берегите это. Или перепродайте, я не спрошу.
trader-curios-response-shop = У каждой вещи своя история. Я даже расскажу правдивую — за отдельную плату.
trader-curios-response-who = В основном наследство. Люди здесь умирают и оставляют чудесные вещи.
trader-medic-greeting = Вид у вас, будто из войны вернулись. Что нужно?
trader-medic-farewell = Постарайтесь вернуться целым.
trader-medic-response-shop = Запечатано, не просрочено и дешевле, чем умереть. Смотрите.
trader-medic-response-who = Скупаю излишки у клиник, которые заказывают слишком много. Вы удивитесь.
trader-shipwright-greeting = Осторожнее с кабелями. Ищете что-то с двигателем?
trader-shipwright-farewell = Закрепите как следует. Вакуум второго шанса не даёт.
trader-shipwright-response-shop = Двигатели, маневровые, гироскопы и платы к ним. Всё снято с настоящих стапелей.
trader-shipwright-response-who = Я оснащаю корпуса. Здесь верфь сама приезжает к клиенту.
trader-fence-greeting = Спокойно. Здесь никто не спрашивает, откуда что взялось, и я попрошу вас о том же.
trader-fence-farewell = Вы меня не видели, я вас не видел. Честно?
trader-fence-response-shop = То, что упало с чужих кораблей. Смотрите и говорите потише.
trader-fence-response-who = Я перемещаю товар. Где он был вчера — никого не касается, а меня меньше всех.
trader-armourer-greeting = Руки прочь от ящиков, пока не заплатили. Что собираетесь ставить?
trader-armourer-farewell = Крепите к тому, что выдержит отдачу. За пробоины в корпусе деньги не возвращаю.
trader-armourer-response-shop = Пушки, которых нет ни в одном каталоге, точки крепления под них и снаряды. По одной пушке каждого вида, так что не тяните.
trader-armourer-response-who = Верфи строят с запасом, флоты списывают, и кто-то должен это вывезти. Это я.
trader-systems-greeting = Добро пожаловать на борт. Щиты, двигатели, оснащение — то, что верфь вам не продаст.
trader-systems-farewell = Проложите кабели как следует. Не хотелось бы услышать, что вы его потеряли на первом прыжке.
trader-systems-response-shop = Генераторы щитов, двигатели, маневровые и платы ко всему этому. В этот рейс — по одному каждого.
trader-systems-response-who = У меня есть знакомые на верфях, которые не продают частникам. Они знают, что я плачу вперёд.
trader-repair-no-vehicle = Не вижу вашей машины. Поставьте её у входа.
trader-repair-fine = С { $vehicle } нет ничего, что я мог бы починить.
trader-repair-quote = { $vehicle }, полный ремонт: { $cost }.
trader-repair-done = { $vehicle } готова к работе.
trader-devour-start = { $trader } склоняется над { $target } и начинает есть.

# StarHorizon: ключи, на которые ссылается код, но которых не было в локализации
wg-trader-used-preparing = Минутку, готовлю документы на это судно. Повторите покупку через пару секунд.
wg-trader-used-preparing-busy = Я ещё готовлю предыдущий заказ. Подождите немного.

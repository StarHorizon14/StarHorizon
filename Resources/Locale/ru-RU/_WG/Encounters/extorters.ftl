wg-encounter-name-extorter-light = Сборщик пошлины Рейверов { $designation }
wg-encounter-name-extorter-medium = Катер-сборщик Рейверов { $designation }
wg-encounter-name-extorter-heavy = Канонерка-сборщик Рейверов { $designation }
wg-bounty-title-extorter-light = Сборщик пошлины
wg-bounty-title-extorter-medium = Катер-сборщик
wg-bounty-title-extorter-heavy = Канонерка-сборщик
wg-bounty-desc-extorter-light = { $ship } — маленький корабль Рейверов с зелёным экипажем. Останавливает корабли ради пошлины и берёт на абордаж тех, кто не платит. Каждая уплаченная пошлина добавляется сюда. Выплата, когда экипаж мёртв или корабль уничтожен.
wg-bounty-desc-extorter-medium = { $ship } — вооружённый катер Рейверов с опытным экипажем. Останавливает корабли ради пошлины и берёт на абордаж тех, кто не платит. Каждая уплаченная пошлина добавляется сюда. Выплата, когда экипаж мёртв или корабль уничтожен.
wg-bounty-desc-extorter-heavy = { $ship } — канонерка Рейверов с ветеранским экипажем. Останавливает корабли ради пошлины и берёт на абордаж тех, кто не платит. Каждая уплаченная пошлина добавляется сюда. Выплата, когда экипаж мёртв или корабль уничтожен.
# Говорится по каналу вызова, когда корабль ответил. $ship — останавливаемый корабль.
wg-encounter-extort-demand-1 =
    { $ship }, это пошлина Рейверов. { $toll } { $toll ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    } — и летите дальше.
wg-encounter-extort-demand-2 =
    { $ship }. Вы в нашем пространстве. Платите { $toll } { $toll ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }, или мы идём на абордаж.
wg-encounter-extort-demand-3 =
    Ложитесь в дрейф, { $ship }. Пошлина — { $toll } { $toll ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }. Платите, или мы поднимаемся на борт.
wg-encounter-extort-option-pay =
    Заплатить { $toll } { $toll ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }
wg-encounter-extort-option-refuse = Отказаться
wg-encounter-extort-paid-1 = Заплачено. Вы свободны. Летите.
wg-encounter-extort-paid-2 = Хорошо. С вами мы закончили.
wg-encounter-extort-paid-3 = Умно. Не попадайтесь нам на пути.
wg-encounter-extort-short-1 =
    У вас нет { $toll } { $toll ->
        [one] кредита
       *[other] кредитов
    }. Тогда возьмём из трюма.
wg-encounter-extort-short-2 = На счету не хватает. Мы поднимаемся на борт.
wg-encounter-extort-short-3 = Нет денег — нет прохода. Готовьтесь к абордажу.
wg-encounter-extort-refused-1 = Неверный ответ. Готовьтесь к абордажу.
wg-encounter-extort-refused-2 = Тогда возьмём сами. Поднимаемся на борт.
wg-encounter-extort-refused-3 = Ваш выбор. Идём на абордаж.
wg-encounter-extort-timeout-1 = Время вышло. Поднимаемся на борт.
wg-encounter-extort-timeout-2 = Слишком медленно. Готовьтесь к абордажу.
wg-encounter-extort-timeout-3 = Молчание — это «нет». Идём на абордаж.
# Говорится в общем радиоканале, когда вызов не может дозвониться до корабля рядом: нет запитанной консоли,
# корабль идёт без огней или линия занята.
wg-encounter-extort-dead-1 = { $ship }, ваша линия мертва. Ответьте на вызов, или мы вас абордируем.
wg-encounter-extort-dead-2 = { $ship }, мы не можем до вас дозваться. Ответьте, или будет абордаж.
wg-encounter-extort-dead-3 = { $ship }, прятаться от вызова бесполезно. Отвечайте.
# Говорится в общем радиоканале после последнего неотвеченного вызова, так как открытого канала нет.
wg-encounter-extort-silent-1 = { $ship }, три вызова и ни одного ответа. Поднимаемся на борт.
wg-encounter-extort-silent-2 = { $ship }, у вас был шанс поговорить. Готовьтесь к абордажу.
wg-encounter-extort-silent-3 = На { $ship } никого нет дома? Сами посмотрим. Абордаж.
# Окно энкаунтеров админа и wg_encounter list.
wg-encounter-extort-status-roam = бродит
wg-encounter-extort-status-close = сближается с { $ship }
wg-encounter-extort-status-hail = вызывает { $ship } (попытка { $attempt })
wg-encounter-extort-status-demand = ждёт ответа от { $ship }
wg-encounter-extort-status-board = берёт на абордаж { $ship }
wg-encounter-extort-status-nobody = нет корабля
wg-encounter-admin-state-detail = { $state }, { $detail }
wg-encounter-admin-state-pool = { $state }, пул { $pool }

wg-encounter-name-abductor-light = Корабль-похититель Рейверов
wg-encounter-name-abductor-medium = Работорговец Рейверов
wg-bounty-title-abductor-light = Корабль-похититель Рейверов
wg-bounty-desc-abductor-light = Экипаж { $ship }, разыскивается за похищение. Выплата, когда экипаж мёртв или корабль уничтожен.
wg-bounty-title-abductor-medium = Работорговец Рейверов
wg-bounty-desc-abductor-medium = Экипаж { $ship }, разыскивается за похищение. Выплата, когда экипаж мёртв или корабль уничтожен.
# Объявляется на весь сектор, когда кого-то похищают.
wg-encounter-abduct-sender = Управление движением сектора
wg-encounter-abduct-taken =
    { $name } похищен кораблём { $ship }. Рейверы требуют { $ransom } { $ransom ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }. На корабль выписан ордер.
# Сообщается пленнику.
wg-encounter-abduct-prisoner-told =
    Вас держат ради выкупа. Нажмите ПКМ по креслу, чтобы заплатить { $ransom } { $ransom ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }.
wg-encounter-abduct-prisoner-short =
    У вас нет { $ransom } { $ransom ->
        [one] кредита
       *[other] кредитов
    }.
wg-encounter-abduct-released-paid = Заплачено. Рейверы возвращают вас на борт.
wg-encounter-abduct-released-free = Рейверам надоело ждать, и они отправляют вас обратно.
wg-encounter-abduct-verb-pay =
    Заплатить выкуп ({ $ransom } { $ransom ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    })
wg-encounter-abduct-handover-told = Выкуп заплачен. Двери открыты. За вами кто-то летит, чтобы пристыковаться и забрать.
# На массовом сканере для корабля, который кого-то держит.
wg-encounter-abduct-iff-label = ЗАЛОЖНИК НА БОРТУ - { $name }
# Говорится по вызову тому, кто ответит на корабле пленника.
wg-encounter-abduct-demand =
    У нас { $name }. { $ransom } { $ransom ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    } — и он вернётся домой целым.
wg-encounter-abduct-handover = Заплачено. Стыкуйтесь и забирайте { $name }. Никто на борту вас не тронет. У вас { $minutes } мин.
wg-encounter-abduct-short =
    У вас нет { $ransom } { $ransom ->
        [one] кредита
       *[other] кредитов
    }. Перезвоните, когда будут.
wg-encounter-abduct-refused = Ваш выбор. Он остаётся здесь.
wg-encounter-abduct-option-pay =
    Заплатить { $ransom } { $ransom ->
        [one] кредит
        [few] кредита
       *[other] кредитов
    }
wg-encounter-abduct-option-refuse = Отказаться
# Окно энкаунтеров админа и wg_encounter list.
wg-encounter-abduct-status-close = сближается с { $ship }
wg-encounter-abduct-status-dock = стыкуется с { $ship }
wg-encounter-abduct-status-grab = забирает кого-то с { $ship }
wg-encounter-abduct-status-ransom = держит { $name } ради выкупа
wg-encounter-abduct-status-handover = выкуп получен, ждёт, пока заберут пленника
wg-encounter-admin-order-abduct-unreachable = Этот корабль стоит у станции или скрыт.
wg-encounter-admin-order-abduct-nobody = На этом корабле некого забрать.

drydock-ui-title = Сухой док
drydock-ui-no-ship = Нет корабля
drydock-ui-repairs = Ремонт
drydock-ui-deploying = Развёртывание
drydock-ui-refits = Модернизация
drydock-ui-refit-maxed = Модернизирован полностью
drydock-ui-refit-no-parts = Нет деталей
drydock-ui-refit-busy = Док занят
drydock-ui-booking-title = Услуги дока
drydock-ui-booked = Док { $berth } забронирован. Следуйте по зелёным огням и замрите.
drydock-ui-cancel-booking = Отменить бронь
drydock-ui-power-none = У кранов нет питания
drydock-ui-cranes-blocked =
    { $count ->
        [one] Заблокирован { $count } кран
        [few] Заблокировано { $count } крана
       *[other] Заблокировано { $count } кранов
    }. Освободите дорожки манипуляторов.
drydock-ui-no-cranes = Краны не подключены. Подключите их мультитулом.
drydock-ui-plot = Планшет дока
drydock-ui-status = Состояние дока
drydock-ui-berth = Док
drydock-ui-booking = Бронь
drydock-ui-vessel = Судно
drydock-ui-count-tiles = Корпус
drydock-ui-count-parts = Детали
drydock-ui-count-damage = Повреждения
drydock-ui-quote = Смета
drydock-ui-supplies = Запасы
drydock-ui-supplies-materials = Материалы
drydock-ui-supplies-parts = Детали
drydock-ui-supplies-chemicals = Химикаты
drydock-ui-supply-count = ×{ $count }
drydock-ui-supply-volume = { $amount } ед.
drydock-ui-eta = Осталось
drydock-ui-expires = Истекает
drydock-ui-credits = { $price } тлр
drydock-ui-clock = { $minutes }:{ $seconds }
drydock-ui-berth-lights = Огни дока
drydock-ui-repair-key = Ремонт
drydock-ui-book-repair-key = Забронировать ремонт
drydock-ui-salvage = Разборка
drydock-ui-break-key = Разобрать корпус
drydock-ui-break-confirm = Подтвердить: разобрать корпус
drydock-ui-refit-key = Модернизация { $mark }
drydock-ui-book-refit-key = Забронировать модернизацию { $mark }
drydock-ui-refit-mark = до Мк { $mark }
drydock-ui-refit-cost = Стоимость
drydock-ui-refit-units = установлено: { $parts }
drydock-gauge-progress = Работа
drydock-gauge-power = Питание кранов
drydock-lamp-vessel = Судно
drydock-lamp-cranes = Краны
drydock-lamp-lanes = Дорожки
drydock-lamp-power = Питание
drydock-lamp-work = Работа
drydock-lamp-lights = Огни
drydock-lamp-unavailable = Нет дока для отчёта.
drydock-lamp-vessel-in = В доке стоит корабль.
drydock-lamp-vessel-none = Док пуст.
drydock-lamp-vessel-booked = Для вашего корабля забронирован док.
drydock-lamp-vessel-unbooked = Док не забронирован.
drydock-lamp-cranes-linked = Краны подключены к этой консоли.
drydock-lamp-cranes-none = Краны не подключены. Подключите их мультитулом.
drydock-lamp-lanes-clear = Дорожки манипуляторов всех кранов свободны.
drydock-lamp-lanes-some = Дорожки некоторых кранов заблокированы; эти краны не работают.
drydock-lamp-lanes-blocked = Дорожки манипуляторов всех кранов заблокированы.
drydock-lamp-power-good = Краны получают полное питание.
drydock-lamp-power-low = Кранам не хватает питания, они работают медленнее.
drydock-lamp-power-none = Краны встали из-за нехватки питания.
drydock-lamp-work-idle = Работ не ведётся.
drydock-lamp-work-deploying = Краны разворачиваются над кораблём.
drydock-lamp-work-active = Краны работают над кораблём.
drydock-lamp-lights-on = Направляющие огни дока включены.
drydock-lamp-lights-off = Направляющие огни дока выключены.
drydock-plot-berth = Док { $berth }
drydock-plot-meters = { $meters } м
drydock-plot-no-cranes = Краны не подключены
drydock-plot-no-berth = Док не назначен
drydock-plot-awaiting = Ожидание судна
drydock-plot-inbound = Следуйте в док { $berth }
drydock-plot-deploying = Краны разворачиваются
drydock-plot-working = Работа идёт: { $percent }%
drydock-plot-breaking = Разборка корпуса: { $percent }%
drydock-plot-sound = Корпус цел
drydock-plot-surveyed =
    Осмотр: { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    }
drydock-upgrade-thrusters = Двигатели
drydock-upgrade-gyroscopes = Гироскопы
drydock-upgrade-power = Энергосистемы
drydock-upgrade-landing-thrusters = Атмосферные двигатели
drydock-upgrade-landing-thrusters-mark = для атмосферы
drydock-upgrade-landing-thrusters-lamp = АТМО
drydock-upgrade-durasteel = Дюрасталевая обшивка
drydock-upgrade-durasteel-mark = с дюрасталью
drydock-upgrade-durasteel-lamp = ДЮРА
drydock-console-materials-none = нет
drydock-console-material-amount = { $name } { $sheets }
drydock-console-part-amount = { $name } ×{ $count }
drydock-ui-clean-drift = Очистить от Дрейфа ({ $price } тлр)
drydock-console-no-drift = Этот корпус не пропитан Дрейфом.
drydock-console-drift-cleaned = Корпус очищен от Дрейфа за { $price } тлр.

## Ship modules

drydock-ui-modules = Корабельные модули
drydock-ui-modules-empty = ПУСТО
drydock-ui-modules-slot =
    СЛОТ { $slot }
    { $module }
drydock-ui-modules-drawer = Модульный отсек
drydock-ui-modules-drawer-slot = УСТАНОВКА В СЛОТ { $slot }
drydock-ui-modules-close = Закрыть
drydock-ui-modules-remove = Освободить слот (бесплатно)
drydock-ui-modules-fit = Установить в слот { $slot }
drydock-ui-modules-book = Забронировать установку в слот { $slot }
drydock-ui-modules-fitted = Установлен
drydock-ui-modules-fitted-elsewhere = Установлен в слоте { $slot }
drydock-ui-modules-free = Установка бесплатна.
drydock-ui-modules-kit-needed = Нужно исследование: { $technology }. Для установки принесите на борт { $kit }.
drydock-ui-modules-kit-aboard = Исследование: { $technology }. { $kit } на борту.
drydock-ui-modules-slot-taken = Сначала освободите слот { $slot }

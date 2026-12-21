drydock-console-no-ship = В доке нет корабля.
drydock-console-reserved = Док { $berth } зарезервирован за кораблём «{ $ship }».
drydock-console-busy = Сухой док занят.
drydock-console-own-grid = Краны не могут работать с кораблём, на котором установлены.
drydock-console-ship-moving = Сначала остановите корабль.
drydock-console-nothing-to-repair = Чинить нечего.
drydock-console-insufficient-funds = Недостаточно средств: нужно { $price } кр.
drydock-console-no-bank-account = Банковский счёт не найден.
drydock-console-no-character = Данные персонажа не найдены.
drydock-console-transaction-failed = Транзакция не удалась.
drydock-console-started =
    Ремонт начат: { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    } за { $price } кр.
drydock-console-voucher-used =
    Ремонт начат: { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    }, оплачен вашим ремонтным ваучером.
drydock-console-refit-started =
    Модернизация начата: { $count ->
        [one] { $count } машина
        [few] { $count } машины
       *[other] { $count } машин
    }.
drydock-console-unknown-refit = Неизвестная модернизация.
drydock-console-no-parts = Нет деталей для модернизации.
drydock-console-refit-maxed = Модернизирован полностью.
drydock-console-finished = Работы над «{ $ship }» завершены.
drydock-console-finished-skipped =
    Работы над «{ $ship }» завершены. { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    } вне досягаемости кранов, возврат: { $refund } кр.
drydock-console-aborted = Корабль покинул док. Возврат за незавершённые работы: { $refund } кр.
drydock-console-aborted-power = Краны потеряли питание. Возврат за незавершённые работы: { $refund } кр.
drydock-console-no-power = У кранов нет питания.
drydock-console-cranes-blocked = Манипуляторы кранов заблокированы.
drydock-console-crane-busy = Этот кран уже работает для другой консоли.
drydock-console-insufficient-materials = Не хватает материалов: недостаёт { $missing }.
drydock-console-started-materials =
    Работы начаты: { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    }, оплачены из хранимых материалов.
drydock-console-finished-skipped-materials =
    Работы над «{ $ship }» завершены. { $count ->
        [one] { $count } элемент
        [few] { $count } элемента
       *[other] { $count } элементов
    } вне досягаемости кранов. Материалы возвращены: { $refund }.
drydock-console-aborted-materials = Корабль покинул док. Материалы за незавершённые работы возвращены: { $refund }.
drydock-console-aborted-power-materials = Краны потеряли питание. Материалы за незавершённые работы возвращены: { $refund }.
drydock-berth-lights-no-berth = Нет дока, который можно подсветить.
drydock-console-break-unavailable = Эта консоль не умеет разбирать корпуса.
drydock-console-break-station = Станции и аванпосты разбирать нельзя.
drydock-console-break-indestructible = Этот корпус слишком прочен для кранов.
drydock-console-break-event = Гриды блюспейс-событий и их обломки разбирать нельзя.
drydock-console-break-own-faction = Этот корпус летает под флагом вашей фракции. Разобрать его может только другая фракция.
drydock-console-nothing-to-break = Разбирать нечего.
drydock-console-break-started =
    Разборка «{ $ship }»: { $count ->
        [one] { $count } плитка
        [few] { $count } плитки
       *[other] { $count } плиток
    }.
drydock-console-break-finished = «{ $ship }» разобран. Получено: { $yield }.
drydock-console-break-finished-skipped =
    Разборка «{ $ship }» завершена. Уцелело: { $count ->
        [one] { $count } плитка
        [few] { $count } плитки
       *[other] { $count } плиток
    }. Получено: { $yield }.
drydock-console-break-aborted = Корабль покинул док. Разборка остановлена. Получено: { $yield }.
drydock-console-break-aborted-power = Краны потеряли питание. Разборка остановлена. Получено: { $yield }.
drydock-salvaged-flatpack-name = { $name } (демонтирован) в плоской упаковке
drydock-salvaged-flatpack-description = { $name }, снятый с разобранного корпуса. Распаковывается повреждённым.
drydock-voucher-examine-ship = Выдан кораблю [color=yellow]{ $ship }[/color]. Ремонтирует только этот корабль.
drydock-voucher-issued-popup = БЕСПЛАТНЫЙ РЕМОНТ ПОЛУЧЕН!
drydock-voucher-issued-holder = [font size=16][bold]БЕСПЛАТНЫЙ РЕМОНТ ПОЛУЧЕН![/bold][/font] Кораблю «{ $ship }» полагается один полный ремонт в сухом доке Наковальни за счёт заведения. Ваучер у вас в руках: держите его при себе, когда краны начнут работу.
drydock-voucher-issued-crew = [font size=16][bold]БЕСПЛАТНЫЙ РЕМОНТ ПОЛУЧЕН![/bold][/font] Кораблю «{ $ship }» полагается один полный ремонт в сухом доке Наковальни за счёт заведения. Ваучер у { $holder }.
drydock-module-already-fitted = Этот модуль уже стоит в этом слоте.
drydock-module-fitted-elsewhere = Этот модуль уже установлен в слоте { $slot }; на корабле может быть по одному каждого.
drydock-module-slot-taken = В слоте { $slot } уже есть модуль; сначала освободите его.
drydock-module-needs-kit = Для этого модуля на борту корабля нужен { $kit }.
drydock-module-not-owner = Освобождать слоты модулей может только владелец судового документа.
drydock-module-removed = Модуль «{ $module }» снят из слота { $slot }.
drydock-port-name-crane-sender = Связь с кранами дока
drydock-port-description-crane-sender = Связывает краны, обслуживающие док этой консоли.
drydock-port-name-crane-receiver = Связь с консолью дока
drydock-port-description-crane-receiver = Связывает консоль дока, чей док обслуживает этот кран.
drydock-console-locked = Этот док заблокирован. Им управляют с терминала дока.
drydock-console-locked-notice = Док заблокирован: управление с терминала дока.

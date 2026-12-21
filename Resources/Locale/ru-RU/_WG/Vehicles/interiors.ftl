# Вход в технику и выход из неё.
rmc-vehicle-enter-locked = Техника заперта.
rmc-vehicle-enter-use-doorway = Для входа нужно использовать дверной проём.
rmc-vehicle-enter-busy = Там уже кто-то входит.
rmc-vehicle-enter-passenger-full = Внутри нет места для новых пассажиров.
rmc-vehicle-enter-pulled-full = Внутри нет места для того, кого вы тащите.
rmc-vehicle-exit-busy = Этим выходом уже кто-то пользуется.
rmc-vehicle-exit-blocked = Выход заблокирован.
rmc-vehicle-look-inside = Заглянуть внутрь
wg-vehicle-viewport-driving = С вашего места уже есть обзор наружу.
wg-vehicle-demolition-warning = На корпусе тикает подрывной заряд! Выходите!
# Замок.
rmc-vehicle-lock-not-driver = Чтобы запереть или отпереть технику, нужно сидеть на месте водителя.
rmc-vehicle-lock-broken-attempt = Технику нельзя запереть, пока не починен сломанный замок.
rmc-vehicle-lock-frame-destroyed = Технику нельзя запереть, пока её рама разрушена.
rmc-vehicle-lock-set-locked = Двери техники заперты.
rmc-vehicle-lock-set-unlocked = Двери техники отперты.
rmc-vehicle-lock-broken-success = Вы ломаете замок техники.
rmc-vehicle-lock-repaired = Вы чините замок техники.
# Ключи.
rmc-vehicle-key-name = ключ от техники
rmc-vehicle-key-name-copy = дубликат ключа от техники
rmc-vehicle-key-name-specific = ключ от { $vehicle }
rmc-vehicle-key-name-copy-specific = дубликат ключа от { $vehicle }
rmc-vehicle-key-bind-success = Вы привязываете ключ к технике.
rmc-vehicle-key-copy-success = Вы копируете ключ от техники.
rmc-vehicle-key-copy-invalid = Этот ключ нельзя скопировать.
rmc-vehicle-key-copy-requires-source = Сначала нужно скопировать существующий ключ от техники.
rmc-vehicle-key-unbound = Ключ не привязан ни к какой технике.
rmc-vehicle-key-invalid = Ключ не подходит к этой технике.
wg-vehicle-key-blank-locked = Замок не примет новый ключ, пока техника заперта.
rmc-vehicle-key-examine-blank = [color=lightblue]Эту заготовку ключа можно привязать к технике, применив её на технике.[/color]
rmc-vehicle-key-examine-duplicator = [color=lightblue]Этой заготовкой ключа можно скопировать существующий ключ, применив её на нём.[/color]
rmc-vehicle-key-examine-bound = [color=lightblue]Этот ключ привязан к замку техники.[/color]
# Консольная команда, переключающая наложение дверных проёмов (только админы).
cmd-rmc_vehicle_entries-desc = Переключает наложение дверных проёмов техники: где можно войти, куда попадают входящие и метки выходов.
cmd-rmc_vehicle_entries-help = Использование: { $command }
# Названия сущностей.
ent-ActionVehicleToggleView = Переключить вид
    .desc = Переключение между видом изнутри и снаружи.
ent-ActionVehicleLock = Переключить замок техники
    .desc = Запирает или отпирает входные двери техники.
ent-RMCVehicleKey = ключ от техники
    .desc = Ключ от техники, выточенный под конкретный замок.
ent-RMCVehicleKeyBlank = заготовка ключа от техники
    .desc = Незапрограммированный ключ, который можно привязать к технике.
ent-RMCVehicleKeyDuplicator = заготовка для дубликата ключа от техники
    .desc = Заготовка ключа, предназначенная для копирования существующего ключа от техники.
ent-VehicleExitArea = метка выхода из техники
    .desc = Кликабельная метка выхода из техники.
ent-RMCSeatDriver = кресло водителя
    .desc = Специально сконструированное кресло для водителя.

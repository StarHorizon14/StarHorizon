## Страница создания судов в Shipmaster

wg-vessel-spawn-search = Поиск по названию, ID или классу...
wg-vessel-spawn-size-label = Размер:{ " " }
wg-vessel-spawn-category-label = Категория:{ " " }
wg-vessel-spawn-owner-label = Владелец:{ " " }
wg-vessel-spawn-owner-none = Нет
wg-vessel-spawn-name-placeholder = Название корабля (необязательно)
wg-vessel-spawn-none = Нет
wg-vessel-spawn-button = Создать
wg-vessel-spawn-count = Показано { $shown } из { $total } судов
wg-vessel-spawn-none-selected = Судно не выбрано
wg-vessel-spawn-tooltip-none = Выберите судно, чтобы создать его.
wg-vessel-spawn-tooltip-denied = У вас нет прав на создание судов.
wg-vessel-spawn-detail-id = ID
wg-vessel-spawn-detail-category = Категория
wg-vessel-spawn-detail-classes = Классы
wg-vessel-spawn-detail-size = Размер
wg-vessel-spawn-detail-engines = Двигатели
wg-vessel-spawn-detail-price = Цена
wg-vessel-spawn-detail-grid = Грид
wg-vessel-spawn-grid-value = { $width } x { $height } (плиток: { $count })
# Фильтр категорий и заголовки сгруппированного списка
wg-vessel-spawn-category-all = Все
wg-vessel-spawn-category-Salvage = Утилизация
wg-vessel-spawn-category-Science = Наука
wg-vessel-spawn-category-CargoEngineering = Грузы и инженерия
wg-vessel-spawn-category-Medical = Медицина
wg-vessel-spawn-category-Civilian = Гражданские и сервис
wg-vessel-spawn-category-Expedition = Экспедиции
wg-vessel-spawn-category-Escort = Преследование и эскорт
wg-vessel-spawn-category-Security = Охрана
wg-vessel-spawn-category-Military = Военные
wg-vessel-spawn-category-Antagonist = Антагонисты
wg-vessel-spawn-category-Other = Прочее
wg-vessel-spawn-category-AdminOnly = Только для админов

## Команда spawnvessel

cmd-spawnvessel-desc = Создаёт грид прототипа судна в вашей текущей позиции вместе со слотами должностей для позднего входа, при желании регистрируя его на игрока (на его учётную запись и на ID-карту при нём как судовой документ) и давая название.
cmd-spawnvessel-help = Использование: { $command } <ID судна> [имя владельца или - если нет] [название корабля] [preset:<название>, пресет управляемого корабля для применения]
cmd-spawnvessel-hint = <ID судна>
cmd-spawnvessel-owner-hint = [имя владельца или - если нет]
cmd-spawnvessel-name-hint = [название корабля]
cmd-spawnvessel-name-too-long = Название корабля — не более { $max } символов.
cmd-spawnvessel-invalid-args = Ожидается один или два аргумента.
cmd-spawnvessel-no-entity = Для создания судна нужна сущность в мире.
cmd-spawnvessel-no-map = Вы не находитесь на карте.
cmd-spawnvessel-unknown-vessel = Нет прототипа судна с ID «{ $id }».
cmd-spawnvessel-failed = Не удалось создать судно «{ $id }». Проверьте журнал сервера.
cmd-spawnvessel-success = Создано: { $name } (сущность { $uid }).
cmd-spawnvessel-owner-not-found = Нет подключённого игрока с именем «{ $name }».
cmd-spawnvessel-owner-no-entity = У { $name } нет тела, которое могло бы держать ID-карту.
cmd-spawnvessel-owner-ghost = { $name } — призрак, а ID-карта призрака не сохраняется.
cmd-spawnvessel-owner-no-id = У { $name } нет при себе ID-карты.
cmd-spawnvessel-owner-has-deed = ID-карта { $name } уже содержит судовой документ.
cmd-spawnvessel-owner-assigned = Судовой документ выдан { $name }, корабль зарегистрирован на его учётную запись.
cmd-spawnvessel-owner-registered = Зарегистрировано на учётную запись { $name } без карты-документа: { $reason } Доступ следует за ним в любое тело.
cmd-spawnvessel-owner-failed = Не удалось выдать судовой документ { $name }.

# StarHorizon: ключи, на которые ссылается код, но которых не было в локализации
cmd-renamevessel-failed = Судно создано, но переименовать его не удалось.

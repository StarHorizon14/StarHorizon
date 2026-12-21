# Админ: опрос добровольцев для тестов


## Команда testdummies

cmd-testdummies-desc = Открывает окно подопытных: спрашивает игроков, согласны ли они участвовать в тесте, и показывает, кто согласился. "testdummies list" выводит список.
cmd-testdummies-help = Использование: testdummies [list]
cmd-testdummies-hint = [list]

## Меню администратора

wg-test-dummy-button = Подопытные

## Окно администратора

wg-test-dummy-title = Подопытные
wg-test-dummy-section-request = Запрос
wg-test-dummy-description-placeholder = Что вы хотите протестировать (необязательно, видно игрокам)
wg-test-dummy-duration = Окно висит
wg-test-dummy-duration-hint = секунд (0 = пока не ответят)
wg-test-dummy-section-audience = Спросить игроков, которые...
wg-test-dummy-audience-owns-ship = Владеют кораблём
wg-test-dummy-audience-in-space = Находятся в космосе (не в FTL, не в экспедиции и не в технике)
wg-test-dummy-audience-in-body = Играют за персонажа (не призраки и не в лобби)
wg-test-dummy-audience-skip-admins = Не являются админами
wg-test-dummy-send = Спросить
wg-test-dummy-end = Завершить опрос
wg-test-dummy-section-list = Ответы
wg-test-dummy-summary =
    Согласились: { $in }, отказались: { $out }, { $active ->
        [true] ещё думают
       *[false] не ответили
    }: { $pending }
wg-test-dummy-list-empty = Пока никого не спрашивали.
wg-test-dummy-row-as = за { $character }
wg-test-dummy-row-ship = ({ $ship })
wg-test-dummy-row-disconnected = - отключён
wg-test-dummy-answer-pending = Нет ответа
wg-test-dummy-answer-opted-in = Согласен
wg-test-dummy-answer-opted-out = Отказался

## Строка статуса и список в консоли

wg-test-dummy-status-sent = Опрошено игроков: { $count }.
wg-test-dummy-status-ended = Опрос завершён.
wg-test-dummy-error-too-long = Описание слишком длинное.
wg-test-dummy-error-bad-duration = Время должно быть от 0 до 1800 секунд.
wg-test-dummy-error-nobody = Ни один подключённый игрок не подходит под условия.
wg-test-dummy-list-line = [{ $answer }] { $entry }

## Админ-чат

wg-test-dummy-opted-in = { $player } согласился стать подопытным.
wg-test-dummy-opted-out = { $player } отказался быть подопытным.

## Окно у игрока

wg-test-dummy-chip-title = Нужны подопытные
wg-test-dummy-chip-countdown = { $seconds } с
wg-test-dummy-chip-text = Администратор хочет кое-что протестировать на добровольцах: [bold]{ $description }[/bold]. Участвуете?
wg-test-dummy-chip-text-plain = Администратор хочет кое-что протестировать на добровольцах. Участвуете?
wg-test-dummy-chip-disclaimer = [color=#c08a2a]Что-то может сломаться, погибнуть или исчезнуть. Возвратов и компенсаций не будет.[/color]
wg-test-dummy-chip-yes = Да, тестируйте на мне
wg-test-dummy-chip-no = Нет, спасибо

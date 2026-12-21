## Игры, в которые NPC играют на ставку (Content.Server/_WG/Minigames).

wg-minigame-name-orepiles = Кучки руды
wg-minigame-name-liarsdice = Кости лжеца
wg-minigame-name-lockbox = Ящик с замком
wg-minigame-name-higherlower = Выше или ниже
wg-minigame-name-memory = Память
wg-minigame-name-riddles = Загадки
wg-minigame-difficulty-easy = простой стол
wg-minigame-difficulty-normal = обычный стол
wg-minigame-difficulty-hard = высокий стол

## Предложение

wg-minigame-offer = { $game }, { $difficulty }. Ставка: { $stake }. Выигрыш: { $prize }. Играем?
wg-minigame-offer-ladder = { $game }, { $difficulty }. Ставка: { $stake }. Полный заход приносит { $prize }; заберёте раньше — получите меньше. Играем?
wg-minigame-declined = Как знаешь.
wg-minigame-cooldown =
    Свой выигрыш ты у меня уже взял. Возвращайся через { $minutes ->
        [one] минуту
        [few] { $minutes } минуты
       *[other] { $minutes } минут
    }.
wg-minigame-house-broke = Сегодня я выплатил всё, что мог. Попробуй завтра.
wg-minigame-begin = Давай сыграем.
wg-minigame-reward-item =
    { $count ->
        [one] { $item }
       *[other] { $count }× { $item }
    }

## Окно

wg-minigame-window-title = Игра
wg-minigame-window-header = { $game }, { $difficulty }
wg-minigame-window-stakes = Ставка: { $stake }. Приз: { $prize }.
wg-minigame-window-won = Вы выиграли.
wg-minigame-window-lost = Вы проиграли.
wg-minigame-window-thinking = Соперник думает...
wg-minigame-line-start = Ваш ход.

## Кучки руды

wg-minigame-ore-rules = По очереди берите от 1 до 3 кусков руды. Кто возьмёт последний, проигрывает.
wg-minigame-ore-take = Взять { $count }
wg-minigame-ore-pile = Осталось руды: { $pile }
wg-minigame-ore-start = На столе руды: { $pile }. Вы ходите первым.
wg-minigame-ore-player-took = Вы взяли { $count }. Осталось: { $pile }.
wg-minigame-ore-npc-took = Соперник взял { $count }. Осталось: { $pile }.
wg-minigame-ore-player-last = Вы взяли последний кусок.
wg-minigame-ore-npc-last = Соперник был вынужден взять последний кусок.

## Кости лжеца

wg-minigame-dice-rules = Назовите, сколько костей на столе показывают данную грань, или объявите последнюю ставку ложью.
wg-minigame-dice-bid = Ставка
wg-minigame-dice-call = Лжец!
wg-minigame-dice-pick = { $count } × { $face }
wg-minigame-dice-round = Раунд { $round } из { $rounds }
wg-minigame-dice-yours = Ваши кости: { $dice }
wg-minigame-dice-theirs = Кости соперника: { $count } под стаканом
wg-minigame-dice-theirs-shown = Кости соперника в прошлом раунде: { $dice }
wg-minigame-dice-no-bid = Ставок ещё не было. Начинаете вы.
wg-minigame-dice-your-bid = Ваша ставка: { $count } × { $face }
wg-minigame-dice-their-bid = Ставка соперника: { $count } × { $face }
wg-minigame-dice-start = По пять костей, без джокеров. Выиграйте подряд раундов: { $rounds }.
wg-minigame-dice-player-bid = Вы ставите { $count } × { $face }.
wg-minigame-dice-npc-bid = Соперник ставит { $count } × { $face }.
wg-minigame-dice-player-called-wrong = Вы объявили ложь. Было { $count } × { $face }. Ставка устояла.
wg-minigame-dice-npc-called-right = Соперник объявил ложь. Было всего { $count } × { $face }.
wg-minigame-dice-player-called-right = Вы объявили ложь. Было всего { $count } × { $face }.
wg-minigame-dice-npc-called-wrong = Соперник объявил ложь. Было { $count } × { $face }. Ваша ставка устояла.
wg-minigame-dice-round-won = Раунд за вами: было { $count } × { $face }. Выиграно { $won } из { $rounds }. Новые кости.

## Ящик с замком

wg-minigame-lock-rules = Угадайте код. Попадания: верная цифра на верном месте. Рядом: верная цифра не на своём месте.
wg-minigame-lock-placeholder = Код
wg-minigame-lock-try = Попробовать
wg-minigame-lock-tries =
    { $left ->
        [one] Осталась 1 попытка
        [few] Осталось { $left } попытки
       *[other] Осталось { $left } попыток
    }
wg-minigame-lock-code = Код был { $code }.
wg-minigame-lock-guess = { $code }: попаданий { $hits }, рядом { $near }
wg-minigame-lock-start = Код из цифр: { $digits }. Попыток: { $tries }.
wg-minigame-lock-feedback = Попаданий { $hits }, рядом { $near }. Осталось: { $left }.
wg-minigame-lock-open = Замок щёлкает и открывается с попытки { $tries }.
wg-minigame-lock-jammed = Замок заклинило. Код был { $code }.

## Выше или ниже

wg-minigame-cards-rules = Угадайте, будет ли следующая карта выше или ниже. Ничья — проигрыш. Забрать выигрыш можно после любого верного ответа.
wg-minigame-cards-higher = Выше
wg-minigame-cards-lower = Ниже
wg-minigame-cards-cash-out = Забрать
wg-minigame-cards-card = { $rank } { $suit }
wg-minigame-cards-run = Заход { $streak } из { $max }. Следующий верный ответ даст { $next }×.
wg-minigame-cards-run-top = Заход { $streak }. Вершина лестницы.
wg-minigame-cards-start = Поднимитесь по лестнице до { $top }×. Колода свежая перед каждой картой.
wg-minigame-cards-right = Верно. Заход { $streak }, стоит { $multiple }×.
wg-minigame-cards-wrong = Неверно.
wg-minigame-cards-tie = Ранг тот же. Ничья проигрывает.
wg-minigame-cards-cashed = Вы забираете выигрыш при { $multiple }×.
wg-minigame-cards-top = Вершина лестницы: { $multiple }×.
wg-minigame-cards-rank-1 = Двойка
wg-minigame-cards-rank-2 = Тройка
wg-minigame-cards-rank-3 = Четвёрка
wg-minigame-cards-rank-4 = Пятёрка
wg-minigame-cards-rank-5 = Шестёрка
wg-minigame-cards-rank-6 = Семёрка
wg-minigame-cards-rank-7 = Восьмёрка
wg-minigame-cards-rank-8 = Девятка
wg-minigame-cards-rank-9 = Десятка
wg-minigame-cards-rank-10 = Валет
wg-minigame-cards-rank-11 = Дама
wg-minigame-cards-rank-12 = Король
wg-minigame-cards-rank-13 = Туз
wg-minigame-cards-suit-0 = червей
wg-minigame-cards-suit-1 = бубен
wg-minigame-cards-suit-2 = треф
wg-minigame-cards-suit-3 = пик

## Память

wg-minigame-memory-rules = Следите, как загораются панели, затем нажмите их в том же порядке.
wg-minigame-memory-progress = Нажато { $entered } из { $length }. Дойдите до { $target }, чтобы победить.
wg-minigame-memory-start = Дойдите до последовательности из { $length }.
wg-minigame-memory-next = Верно. Теперь { $length } из { $target }.
wg-minigame-memory-wrong = Не та панель. Вы дошли до { $reached }.
wg-minigame-memory-won = Всё верно.

## Загадки

wg-minigame-riddle-number = Загадка { $number } из { $total }
wg-minigame-riddle-start = Ответьте верно на загадок подряд: { $count }.
wg-minigame-riddle-right = Верно. Осталось: { $left }.
wg-minigame-riddle-wrong = Неверно.
wg-minigame-riddle-won = Всё верно.

## Ведущие

wg-minigame-prompt-rules = Как это работает?
wg-minigame-dealer-greeting = Присаживайся. Карты, кости или ящик с замком?
wg-minigame-dealer-farewell = Приходи, когда повезёт.
wg-minigame-dealer-prompt-cards = Раздай мне «Выше или ниже».
wg-minigame-dealer-response-cards = Свежая колода перед каждой картой.
wg-minigame-dealer-prompt-dice = Кости лжеца.
wg-minigame-dealer-response-dice = Тряси стакан.
wg-minigame-dealer-prompt-lock = Я вскрою твой ящик.
wg-minigame-dealer-response-lock = Четыре цифры. Попыток немного.
wg-minigame-dealer-response-rules = Клади ставку на стойку или покажи удостоверение. Выиграешь — я заплачу в несколько раз больше. Выиграл раз — подождёшь, прежде чем я сыграю с тобой снова.
wg-minigame-sage-greeting = А, гость. Любишь головоломки?
wg-minigame-sage-farewell = Подумай над этим.
wg-minigame-sage-prompt-riddles = Загадай свои загадки.
wg-minigame-sage-response-riddles = Три подряд, и никаких догадок наугад.
wg-minigame-sage-prompt-memory = Игра на память.
wg-minigame-sage-response-memory = Смотри внимательно.
wg-minigame-sage-prompt-ore = Кучки руды, высокие ставки.
wg-minigame-sage-response-ore = В этом меня никто не обыгрывает. Можешь попробовать.
wg-minigame-sage-response-rules = Ставка на стойку или твоё удостоверение. Выиграешь — я хорошо заплачу. Проиграешь — я оставлю ставку себе.
wg-minigame-gambler-greeting = Эй, друг. Есть пара кредитов? Сделаем интереснее.
wg-minigame-gambler-farewell = Увидимся в пути.
wg-minigame-gambler-prompt-ore = Кучки руды.
wg-minigame-gambler-response-ore = Кто возьмёт последнюю, проиграл. Легко, да?
wg-minigame-gambler-prompt-dice = Кости лжеца.
wg-minigame-gambler-response-dice = Только не ври мне.
wg-minigame-gambler-prompt-cards = Выше или ниже.
wg-minigame-gambler-response-cards = Вот твоя первая карта.
wg-minigame-gambler-response-rules = Наличные на стол или твоё удостоверение. Плачу три к одному. Только не выигрывай слишком часто.
wg-minigame-miner-greeting = Хм. Так глубоко гости бывают нечасто. Играешь?
wg-minigame-miner-farewell = Следи за потолком.
wg-minigame-miner-prompt-ore-easy = Дружеская партия в кучки руды.
wg-minigame-miner-response-ore-easy = Поддамся. Выиграешь — золото и серебро.
wg-minigame-miner-prompt-dice = Кости лжеца на алмазы.
wg-minigame-miner-response-dice = В банке алмазы и уран.
wg-minigame-miner-prompt-ore-hard = Кучки руды. Твоя лучшая игра.
wg-minigame-miner-response-ore-hard = Обыграешь — алмазный бур твой. Не обыграешь.
wg-minigame-miner-response-rules = Ставка наличными, на ящике или со счёта. Деньгами не плачу. Плачу рудой и лучшим буром, какой ты держал в руках.

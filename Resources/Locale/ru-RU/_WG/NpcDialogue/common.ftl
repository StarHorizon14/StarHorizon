# Реплики, к которым корабль энкаунтера прибегает, если у его собственного голоса на этот момент ничего нет.
# $intruder — другое судно, $ship — свой корпус, $distance — метры между ними.

# Первые слова судну в зоне, по состоянию корабля. Корабль в плохом состоянии не угрожает.
wg-npc-voice-warn-wary-1 = { $intruder }, вы в { $distance } метрах у нас по носу. Мы видим ваши орудия. Отведите их и проходите мимо.
wg-npc-voice-warn-wary-2 = { $intruder }, драки здесь никто не хочет. Отворачивайте, и так и останется.
wg-npc-voice-warn-hurt-1 = { $intruder }, у нас и так тяжёлый день. Не добавляйте. Отворачивайте.
wg-npc-voice-warn-hurt-2 = { $intruder }, держитесь подальше. Мы всё ещё вооружены.
wg-npc-voice-warn-desperate-1 = { $intruder }, пожалуйста, держите дистанцию. Нам не нужны проблемы.
wg-npc-voice-warn-desperate-2 = { $intruder }, мы не в том состоянии. Просто летите дальше.
wg-npc-voice-warn-broken-1 = { $intruder }, мы обездвижены. Здесь для вас ничего нет.
wg-npc-voice-warn-broken-2 = { $intruder }, не подходите. Мы едва держим воздух.
# Второе и последнее предупреждение — только от корабля, который может его подкрепить.
wg-npc-voice-final-1 = { $intruder }, это последнее предупреждение. Отворачивайте немедленно.
wg-npc-voice-final-2 = Последний раз, { $intruder }. Увеличьте дистанцию, или мы открываем огонь.
wg-npc-voice-final-3 = { $intruder }, вам сказали дважды. Третьего раза не будет.
# Открытие огня с повреждениями или тяжёлыми повреждениями.
wg-npc-voice-attack-hurt-1 = { $intruder } не отступает. Ладно. Всем, что есть.
wg-npc-voice-attack-hurt-2 = Нас подбили, но мы ещё не закончили. Огонь по { $intruder }.
wg-npc-voice-attack-desperate-1 = Они идут за нами. Огонь по { $intruder }, огонь по всему!
wg-npc-voice-attack-desperate-2 = От { $intruder } не уйти. Стреляйте!
# Другое судно выстрелило первым.
wg-npc-voice-fired-1 = { $intruder } открыл по нам огонь! Ответный огонь!
wg-npc-voice-fired-2 = Под огнём { $intruder }. Огонь без ограничений!
wg-npc-voice-fired-3 = { $intruder } выстрелил первым. Пусть пожалеет.
# Что сторона помнит о судне, говорится один раз.
wg-npc-voice-recall-returned-1 = Опять { $intruder }. Вам сказали не приближаться.
wg-npc-voice-recall-returned-2 = Уже вернулись, { $intruder }? Вы не слушаете.
wg-npc-voice-recall-fled-1 = { $intruder }. В прошлый раз вы сбежали. Бегите снова.
wg-npc-voice-recall-fled-2 = Смотрите, кто вернулся. { $intruder }, в прошлый раз вы очень спешили.
wg-npc-voice-recall-killed-1 = { $intruder }, вы убили наших людей. Отсюда вы не уйдёте.
wg-npc-voice-recall-killed-2 = Это тот корабль, что уничтожил одного из наших. { $intruder } никто не отпустит.
# Как идёт бой — говорится, когда становится хуже.
wg-npc-voice-hurt-1 = Попадание. Продолжать огонь!
wg-npc-voice-hurt-2 = Небольшая пробоина. Не отпускать { $intruder }.
wg-npc-voice-hurt-3 = Это было больно. { $intruder } вооружён лучше, чем казалось.
wg-npc-voice-desperate-1 = Долго мы так не выдержим. Выходим из боя, выходим!
wg-npc-voice-desperate-2 = { $intruder }, хватит! Мы всё, отпустите нас!
wg-npc-voice-desperate-3 = Половина экипажа выбыла. Уводите нас отсюда.
wg-npc-voice-flee-1 = Вся энергия на двигатели. Уходим.
wg-npc-voice-flee-2 = Бежим! Уводите нас от { $intruder }!
wg-npc-voice-laststand-1 = Выхода нет. Тогда заберём { $intruder } с собой.
wg-npc-voice-laststand-2 = Нам конец. Пусть дорого заплатят.
wg-npc-voice-laststand-3 = Никто не сдаётся. Стрелять, пока не погаснут орудия.
wg-npc-voice-gloat-1 = { $intruder } теряет атмосферу. Не ослаблять давление.
wg-npc-voice-gloat-2 = Они разваливаются. Добить { $intruder }.
# Сдача: сначала по радио, затем вызовом победителю.
wg-npc-voice-surrender-1 = Говорит { $ship }. Мы сдаёмся. Прекратить огонь, прекратить огонь! Наши орудия молчат.
wg-npc-voice-surrender-2 = { $intruder }, говорит { $ship }. Мы сдаёмся. Не стреляйте, мы прекращаем сопротивление.
wg-npc-voice-surrender-hail-1 = { $intruder }, говорит { $ship }. Мы всё. Экипаж прекращает сопротивление, орудия молчат. Примете нашу сдачу?
wg-npc-voice-surrender-hail-2 = Говорит { $ship }. Вы победили. Мы не будем мешать абордажу. Принимаете?
wg-npc-voice-surrender-accepted-1 = Понял. Держим позицию. Поднимайтесь на борт, когда захотите.
wg-npc-voice-surrender-accepted-2 = Спасибо. Никто на борту не будет сопротивляться.
wg-npc-voice-surrender-refused-1 = Тогда погибнем в бою. Всем вернуться к орудиям!
wg-npc-voice-surrender-refused-2 = Пощады не будет? Да будет так. Огонь!
wg-npc-voice-surrender-betrayed-1 = Они стреляют по сдавшемуся кораблю! Все в бой!
wg-npc-voice-surrender-betrayed-2 = { $intruder } стреляет по нашему белому флагу. Заберём их с собой!
wg-npc-surrender-option-accept = Принять их сдачу
wg-npc-surrender-option-refuse = Отказать

# WOLFGATE(Wolfmed)
wolfmed-sedation-warn-1 = Вас клонит в сон, тело тяжелеет.
wolfmed-sedation-warn-2 = Дыхание замедляется. Ещё одна доза может его остановить.
wolfmed-sedation-warn-3 = Вы едва удерживаетесь в сознании.
reagent-name-wolfmed-naloxone = налоксон
reagent-desc-wolfmed-naloxone = Антагонист опиоидов. Снимает передозировку обезболивающим и возвращает пациенту дыхание. Заканчивается раньше, чем само обезболивающее.
reagent-effect-guidebook-wolfmed-reverse-sedation =
    { $chance ->
        [1] Снимает
       *[other] может снять
    } { $amount }% седации за единицу и сдерживает её, пока действует.
wolfmed-restart-no-head = { CAPITALIZE($target) } гудит: нет головы. Перезапуск отклонён.
wolfmed-restart-no-core = { CAPITALIZE($target) } гудит: нет позитронного ядра. Перезапуск отклонён.
wolfmed-restart-core-destroyed = { CAPITALIZE($target) } гудит: ядро разрушено. Сначала нужна операция по ремонту ядра.
wolfmed-restart-no-pump = { CAPITALIZE($target) } гудит: нет насоса охлаждения. Перезапуск отклонён.
wolfmed-restart-no-power = { CAPITALIZE($target) } гудит: нет питания. Зарядите или замените батарею.
health-analyzer-wound-brain-dead-core = [color=#d63c2c]ОТКАЗ ЯДРА[/color] - ядро разрушено. Операция по ремонту ядра, затем кнопка перезапуска.
alerts-wolfmed-cant-breathe-air-name = Нечем дышать: нет воздуха
alerts-wolfmed-cant-breathe-air-desc = В лёгкие не попадает пригодный воздух. Найдите его или включите подачу из баллона.
alerts-wolfmed-cant-breathe-lungs-name = Нечем дышать: нет лёгких
alerts-wolfmed-cant-breathe-lungs-desc = У вас нет работающих лёгких. Нужны новые; ИВЛ, автодок или СЛР помогут выиграть время.
wolfmed-card-blockers = Встать мешает ещё: { $blockers }.
wolfmed-card-cpr = Вам делают СЛР.
wolfmed-card-examined = Вас осматривает врач.
wolfmed-card-bar = Сколько ещё выдержит мозг
wolfmed-card-countdown = ОЧНЁТЕСЬ ЧЕРЕЗ { $seconds } С
wolfmed-card-countdown-none = ОЧНЁТЕСЬ ЧЕРЕЗ: ∞
wolfmed-card-breathing-depressed = Дыхание замедлено
wolfmed-card-breathing-gasping = Не хватает воздуха
wolfmed-card-breathing-none = Дыхания нет
wolfmed-card-breathing-laboured = Дыхание затруднено
wolfmed-card-blood-low = Крови мало
wolfmed-card-blood-weak = Крови очень мало
wolfmed-card-blood-critical = Крови критически мало
wolfmed-play-dead-start = Вы замираете и притворяетесь трупом.
wolfmed-play-dead-stop = Вы перестаёте притворяться трупом.
wolfmed-check-yourself-popup = Вы осматриваете себя.
wolfmed-dormant-dialog-title = Подождать призраком?
wolfmed-dormant-dialog-text = Ваше тело пока стабильно ({ $cause }). Оно останется на месте. Если вас разбудят или починят, вам предложат вернуться. Если телу станет хуже, вы об этом узнаете.
wolfmed-dormant-dialog-accept = Ждать призраком
wolfmed-dormant-dialog-deny = Остаться
wolfmed-dormant-worse = Вашему телу становится хуже: { $route }. Вы можете вернуться в него сейчас.
wolfmed-dormant-route-bleeding = кровотечение
wolfmed-dormant-route-internalbleeding = внутреннее кровотечение
wolfmed-dormant-route-burnfluid = ожоги теряют жидкость
wolfmed-dormant-route-arrest = ваше сердце остановилось
wolfmed-dormant-route-airway = вы задыхаетесь
wolfmed-dormant-route-lungs = ваши лёгкие отказывают
wolfmed-dormant-route-circulation = мозгу не хватает крови
wolfmed-dormant-route-sepsis = сепсис
wolfmed-dormant-route-sedation = передозировка угнетает дыхание
wolfmed-dormant-route-tissueloss = мозгу не хватает кислорода
wolfmed-dormant-route-vacuum = вы в вакууме без скафандра
wolfmed-vacuum-exposed = Вакуум! Без скафандра вы потеряете сознание через несколько секунд.
wolfmed-dormant-route-sepsisorgans = сепсис разрушает органы
wolfmed-cpr-refused = { CAPITALIZE($entity) }: нет системы кровообращения, массаж бесполезен. Попробуйте что-то другое!
wolfmed-cpr-start-compressions = Вы начинаете СЛР без вдохов, только массаж сердца: { $target }. Это менее эффективно.
wolfmed-cpr-start-compressions-patient = { CAPITALIZE($user) } начинает делать вам массаж сердца.

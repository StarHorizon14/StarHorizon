# WOLFGATE(Wolfmed)
wolfmed-wound-name-graze = ссадина
wolfmed-wound-name-gunshot = огнестрельная рана
wolfmed-wound-name-lodged-round = застрявшая пуля
wolfmed-wound-name-shrapnel = осколочная рана
wolfmed-embedded-removal-start = { CAPITALIZE($user) } начинает что-то выковыривать. Пациент: { $target }.
wolfmed-embedded-removal-start-self = { CAPITALIZE($user) } начинает что-то выковыривать из собственного тела.
wolfmed-embedded-removal-success = Что-то выходит наружу.
wolfmed-embedded-removal-partial = Что-то выходит наружу. Внутри осталось: { $count }.
health-analyzer-wound-embedded-short = застрявшие предметы: { $count }
wolfmed-wound-name-arterial-bleed = артериальное кровотечение
wolfmed-wound-name-tendon-cut = рассечённое сухожилие
wolfmed-wound-name-avulsion = рваный отрыв тканей
wolfmed-wound-name-claw-laceration = рана от когтей
wolfmed-tourniquet-nowhere-to-tie = Здесь не на чем затянуть жгут.
wolfmed-wound-name-crush-injury = размозжение
wolfmed-wound-name-concussion = сотрясение мозга
wolfmed-wound-name-dislocation = вывих сустава
wolfmed-wound-name-organ-contusion = ушиб органа
wolfmed-relocate-verb = Вправить сустав
wolfmed-relocate-start = { CAPITALIZE($user) } начинает вправлять сустав. Пациент: { $target }.
wolfmed-relocate-start-self = { CAPITALIZE($user) } стискивает зубы и берётся за собственный сустав.
wolfmed-relocate-success = Сустав встаёт на место с тошнотворным хрустом.
wolfmed-wound-name-charring = обугленные ткани
wolfmed-wound-name-frostbite = обморожение
wolfmed-wound-name-chemical-burn = химический ожог
wolfmed-wound-name-internal-burn = внутренние ожоги
wolfmed-cauterize-verb = Прижечь рану
wolfmed-cauterize-start = { CAPITALIZE($user) } прижимает { $tool } к ране. Пациент: { $target }.
wolfmed-cauterize-start-self = { CAPITALIZE($user) } прижимает { $tool } к собственной ране.
wolfmed-cauterize-success = Рана закрывается с шипением и запахом жареного.
wolfmed-cauterize-nothing = Здесь ничего не кровоточит, прижигать нечего.
wolfmed-chemical-burn-washed = Остатки вещества смываются.
reagent-effect-guidebook-wash-chemical-burns =
    { $chance ->
        [1] Смывает
       *[other] может смыть
    } едкие остатки с обожжённых тканей
wolfmed-wound-name-necrosis = некроз тканей
wolfmed-wound-stage-necrotic = с омертвением
wolfmed-wound-cleaned = Антисептик щиплет.
wolfmed-necrosis-warning = Что-то в вашей конечности похолодело и онемело.
wolfmed-necrosis-dead = Плоть здесь омертвела.
wolfmed-severed-limb-fresh = [color=green]{ CAPITALIZE($target) }: ещё свежий вид.[/color]
wolfmed-severed-limb-somewhat-fresh = [color=yellow]{ CAPITALIZE($target) }: относительно свежий вид.[/color]
wolfmed-severed-limb-stale = [color=orange]{ CAPITALIZE($target) }: не слишком свежий вид.[/color]
wolfmed-severed-limb-necrotic = [color=red]{ CAPITALIZE($target) }: ткани мертвы.[/color]
wolfmed-tourniquet-loosen-verb = Ослабить жгут
wolfmed-tourniquet-loosened = Жгут снят, и кровотечение начинается снова.
wolfmed-tourniquet-loosened-safe = Жгут снят. Под ним больше ничего не кровоточит.
wolfmed-tourniquet-loosen-part-holding = { CAPITALIZE($part) } (ещё сдерживает кровотечение)
wolfmed-tourniquet-loosen-part-safe = { CAPITALIZE($part) } (кровь остановлена, можно снимать)
wolfmed-tourniquet-loosen-holding-tip = Рана под этим жгутом закровоточит, как только его снимут. Сначала закройте её.
wolfmed-tourniquet-loosen-safe-tip = Под этим жгутом ничего не кровоточит. Снимите его, пока конечность не начала отмирать.
wolfmed-tourniquet-slipped = Самодельный жгут сбит! Часть тела: { $part }.
health-analyzer-wound-infection-local = инфекция: местная
health-analyzer-wound-infection-spreading = инфекция: распространяется
health-analyzer-wound-infection-septic = инфекция: септическая
health-analyzer-wound-necrotic-short = НЕКРОЗ
health-analyzer-wound-necrosis-risk-short = кровоснабжение нарушено
health-analyzer-wound-sepsis = [color=#d63c2c]СЕПСИС[/color] - системная инфекция { $percent }%
alerts-wolfmed-sepsis-name = { $severity ->
        [1] Септический шок
       *[other] Сепсис
    }
alerts-wolfmed-sepsis-desc = { $severity ->
        [1] Септический шок. Инфекция отключает ваше тело; без антибиотиков прямо сейчас она разрушит органы.
       *[other] Инфекция попала в кровь. Вам нужны антибиотики, и нужны были уже давно.
    }
wolfmed-cause-septicshock = септический шок
wolfmed-cause-septicshock-title-out = Без сознания: септический шок
wolfmed-cause-septicshock-symptom = Серая липкая кожа и жар. Инфекция в вашей крови.
wolfmed-cause-septicshock-help-out = Вы очнётесь, когда антибиотики (космоциллин) отбросят сепсис. Без лечения он разрушит органы.
wolfmed-cause-septicshock-help-out-blocked = Чтобы очнуться, нужны антибиотики и лечение остального.
wolfmed-cause-septicshock-out = Волна холодного пота, и комната исчезает.
wolfmed-cause-septicshock-wake = Вы приходите в себя, дрожа и обливаясь потом.
wolfmed-vitals-cause-septicshock = септический шок
alerts-wolfmed-out-septicshock-name = Без сознания: септический шок
alerts-wolfmed-out-septicshock-desc = Инфекция в вашей крови. Вы очнётесь, когда её отбросят антибиотики; без лечения она разрушит органы.
reagent-name-spaceacillin = космоциллин
reagent-desc-spaceacillin = Антибиотик широкого спектра. Очищает заражённую рану и вытаскивает пациента из сепсиса; большая доза ядовита сама по себе.
reagent-effect-guidebook-clean-wounds =
    { $chance ->
        [1] Очищает
       *[other] может очистить
    } открытые раны, предотвращая заражение
reagent-effect-guidebook-treat-infection =
    { $chance ->
        [1] Устраняет
       *[other] может устранить
    } инфекцию в ранах и в крови
wolfmed-wound-name-dent = вмятина
wolfmed-wound-name-breach = пробоина корпуса
wolfmed-wound-name-short-circuit = короткое замыкание
wolfmed-wound-name-servo-damage = повреждение сервопривода
wolfmed-wound-name-overheating = перегрев
wolfmed-wound-stage-warm = лёгкой степени
wolfmed-wound-stage-hot = сильной степени
wolfmed-wound-stage-overheated = критической степени
wolfmed-overheating-doused = С корпуса с шипением сходит пар.
health-analyzer-wound-overheating-short = перегрев
reagent-effect-guidebook-cool-overheating =
    { $chance ->
        [1] Охлаждает
       *[other] может охладить
    } перегретый корпус
reagent-effect-guidebook-mend-brain =
    { $chance ->
        [1] Восстанавливает
       *[other] может восстановить
    } { $amount } здоровья повреждённому, но работающему мозгу
reagent-effect-guidebook-mend-eyes =
    { $chance ->
        [1] Восстанавливает
       *[other] может восстановить
    } { $amount } здоровья повреждённым, но работающим глазам
reagent-effect-guidebook-mend-organs =
    { $chance ->
        [1] Восстанавливает
       *[other] может восстановить
    } { $amount } здоровья каждому повреждённому, но работающему живому органу, кроме мозга
wolfmed-splint-start = { CAPITALIZE($user) } накладывает шину. Пациент: { $target }.
wolfmed-splint-start-self = { CAPITALIZE($user) } накладывает шину на собственную конечность.
wolfmed-splint-success = Конечность зафиксирована. Кость больше не смещается.
wolfmed-splint-no-part = Сначала выберите конечность на кукле прицеливания.
wolfmed-splint-wrong-part = На эту часть тела шину не наложить.
wolfmed-splint-no-fracture = Здесь нет перелома.
wolfmed-splint-too-slight = Трещина слишком мала, шине нечего фиксировать.
wolfmed-splint-already-treated = Эта кость уже вправлена.
wolfmed-wound-category-cut = порезы
wolfmed-wound-category-puncture = колотые раны
wolfmed-wound-category-ballistic = огнестрельные раны
wolfmed-wound-category-blunt = ушибы
wolfmed-wound-category-burn = ожоги
wolfmed-wound-category-internal = внутренние травмы
wolfmed-wound-category-infection = инфекции
wolfmed-wound-category-mechanical = повреждения корпуса
wolfmed-wound-category-other = прочее
health-analyzer-wound-category-chip = { $category }: { $count }
health-analyzer-wound-no-findings = Ран не обнаружено.
health-analyzer-wound-no-findings-filtered = Не обнаружено: { $category }.
wolfmed-wound-name-evisceration = выпадение внутренностей
wolfmed-wound-name-chassis-breach = разрыв корпуса
wolfmed-evisceration-popup = { CAPITALIZE($target) }: живот распорот, внутренности вываливаются наружу!
wolfmed-chassis-breach-popup = { CAPITALIZE($target) }: обшивка торса разорвана, внутренности вываливаются наружу!
health-analyzer-wound-cardiac-arrest = [color=#d63c2c]ОСТАНОВКА СЕРДЦА[/color] - пульса нет
health-analyzer-wound-cardiac-arrest-timed = [color=#d63c2c]ОСТАНОВКА СЕРДЦА[/color] - пульса нет, смерть мозга примерно через { $minutes }:{ $seconds }
health-analyzer-wound-brain-dead = [color=#d63c2c]МОЗГ РАЗРУШЕН[/color] - нет ни мозговой активности, ни пульса. Разряд вернёт пациента с тяжёлой травмой мозга; после этого мозг нужно лечить.
health-analyzer-wound-brain-activity = мозговая активность { $activity }%, насыщение кислородом { $oxygen }%
health-analyzer-wound-brain-trauma = Травма мозга после восстановления, осталось примерно { $minutes } мин.: нечёткое зрение и заикание. Ускорить это нельзя.
health-analyzer-wound-brain-damage = повреждение мозга, цело { $activity }% тканей, насыщение кислородом { $oxygen }%. Операция на мозге, как только пациент задышит.
health-analyzer-wound-brain-damage-critical = КРИТИЧЕСКОЕ повреждение мозга, цело { $activity }% тканей, насыщение кислородом { $oxygen }%. Операция на мозге немедленно.
health-analyzer-wound-brain-activity-core = целостность ядра { $activity }%
health-analyzer-wound-brain-damage-core = повреждение ядра, целостность { $activity }%. Нужна операция по ремонту ядра.
health-analyzer-wound-brain-damage-critical-core = КРИТИЧЕСКОЕ повреждение ядра, целостность { $activity }%. Операция по ремонту ядра немедленно, затем кнопка перезапуска.
health-analyzer-wound-shutdown = [color=#d63c2c]ОТКЛЮЧЕНИЕ[/color] - нет питания или насоса
wolfmed-overheat-popup = { $name }: схемы перегреваются!
health-analyzer-wound-sepsis-organs = [color=#d63c2c]СЕПСИС[/color] - системная инфекция { $percent }%, разрушает органы
health-analyzer-wound-septic-shock = [color=#d63c2c]СЕПТИЧЕСКИЙ ШОК[/color] - системная инфекция { $percent }%
health-analyzer-wound-septic-shock-organs = [color=#d63c2c]СЕПТИЧЕСКИЙ ШОК[/color] - системная инфекция { $percent }%, разрушает органы
health-analyzer-part-infection-local-short = ткани: местная
health-analyzer-part-infection-spreading-short = ткани: распространяется
health-analyzer-part-infection-septic-short = ткани: септическая
health-analyzer-part-infection-local = инфекция тканей: местная
health-analyzer-part-infection-spreading = инфекция тканей: распространяется
health-analyzer-part-infection-septic = инфекция тканей: септическая
wolfmed-fracture-grip-arm = рука
wolfmed-fracture-grip-hand = кисть
wolfmed-fracture-grip-self = Сломанная { $limb } подводит, и вы роняете { $item }!
wolfmed-fracture-grip-others = { CAPITALIZE($user) } морщится от боли и роняет { $item }.

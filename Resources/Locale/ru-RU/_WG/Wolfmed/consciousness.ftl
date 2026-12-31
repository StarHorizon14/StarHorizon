# WOLFGATE(Wolfmed)
alerts-wolfmed-downed-name = Не встать
alerts-wolfmed-downed-desc = Вы на полу. Можно ползти, говорить и пользоваться тем, что при вас.
wolfmed-pain-relief-tier-none = нет
wolfmed-pain-relief-tier-weak = слабое
wolfmed-pain-relief-tier-strong = сильное
wolfmed-pain-relief-tier-stimulant = стимулятор
wolfmed-pain-relief-tier-emergency = экстренное
reagent-effect-guidebook-wolfmed-pain-relief =
    { $chance ->
        [1] Облегчает
       *[other] может облегчить
    } боль (уровень: { $tier }), снимая { $strength } боли. Ничего не лечит.
health-analyzer-wound-pain-relief = Обезболивание: { $tier }, осталось { $seconds } с. Только глушит боль, ничего не лечит.
health-analyzer-wound-sedation = Седация { $percent }%. Выше 60% дыхание угнетается.
health-analyzer-wound-banner-pain-relief = Обезболивание
health-analyzer-wound-banner-sedation = Седация
reagent-name-wolfmed-analgesic = анальгетик
reagent-desc-wolfmed-analgesic = Простое обезболивающее. Хватит, чтобы раненый снова встал на ноги, но не чтобы удержать его в сознании.
reagent-name-wolfmed-opiate = опиат
reagent-desc-wolfmed-opiate = Тяжёлое обезболивающее. С ним пациент уйдёт с поля боя на сломанной ноге, но перестанет дышать, если не остановиться вовремя.
reagent-name-wolfmed-stim = стимулятор
reagent-desc-wolfmed-stim = Тридцать секунд на ногах в долг у следующих тридцати. Крови и воздуха не добавляет.
wolfmed-condition-title-up = На ногах
wolfmed-condition-title-dead = Смерть
wolfmed-condition-title-downed = Не встать: { $cause }
wolfmed-condition-title-out = Без сознания: { $cause }
wolfmed-condition-cause-unknown = что-то ещё
wolfmed-condition-cause-with-source = { $cause } ({ $source })
wolfmed-condition-source-unknown = причина неизвестна
wolfmed-condition-blockers = Также: { $blockers }.
wolfmed-condition-chat = [color=#d9b38c]{ $message }[/color]
wolfmed-condition-down = Вы падаете.
wolfmed-condition-out = Всё погружается во тьму.
wolfmed-condition-wake = Вы приходите в себя.
wolfmed-condition-wake-up = Вы приходите в себя и встаёте.
wolfmed-condition-stand = Вы поднимаетесь.
wolfmed-condition-heart-restart = Ваше сердце снова бьётся.
wolfmed-condition-heart-restart-still = Ваше сердце снова бьётся. Встать мешает: { $cause }. { $help }
wolfmed-condition-adrenaline-start = Адреналин: какое-то время вы ползёте быстрее.
wolfmed-condition-adrenaline-end = Адреналин отступает.
wolfmed-painkiller-takes-hold-weak = Обезболивающее притупляет боль.
wolfmed-painkiller-takes-hold-strong = Опиат начинает действовать.
wolfmed-painkiller-takes-hold-stimulant = Стимулятор начинает действовать.
wolfmed-painkiller-takes-hold-emergency = Стимулятор ударяет в голову. У вас есть считаные секунды на ногах.
wolfmed-painkiller-fading = Действие сильного обезболивающего проходит.
wolfmed-painkiller-worn-off = Действие обезболивающего прошло.
wolfmed-cause-pain = боль
wolfmed-cause-pain-symptom = Боль прижала вас к полу.
wolfmed-cause-pain-help = Обезболивающее вернёт подвижность, если не мешает что-то ещё. Раны останутся.
wolfmed-cause-pain-help-mechanical = Сенсоры перегружены. Каркасу нужны сварка и кабель; обезболивающее не действует.
wolfmed-cause-pain-down = Боль валит вас с ног.
wolfmed-cause-pain-wake = Вы приходите в себя, но боль не ушла.
wolfmed-cause-pain-stand = Боль отступает. Вы встаёте.
wolfmed-cause-pain-faint = болевой обморок
wolfmed-cause-pain-faint-title = Обморок: боль
wolfmed-cause-pain-faint-symptom = Боль лишила вас сознания.
wolfmed-cause-pain-faint-help = Вы очнётесь через несколько секунд.
wolfmed-cause-pain-faint-help-timed = Вы очнётесь через { $seconds } с.
wolfmed-cause-pain-faint-help-blocked = Боль отступит за секунды; вас удерживает что-то ещё.
wolfmed-cause-pain-faint-out = От боли вы теряете сознание.
wolfmed-cause-blood = кровопотеря
wolfmed-cause-blood-symptom = Голова кружится, вам холодно.
wolfmed-cause-blood-help = Остановите кровотечение. Вам нужна кровь, а не обезболивающее.
wolfmed-cause-blood-help-out = Вы очнётесь, когда кровь восстановится, если кровотечение остановлено.
wolfmed-cause-blood-help-out-blocked = Нужна кровь и лечение остального.
wolfmed-cause-blood-down = Голова кружится, и вы оседаете на пол.
wolfmed-cause-blood-out = Всё становится серым.
wolfmed-cause-blood-wake = Вы приходите в себя, вам холодно, сил нет.
wolfmed-cause-blood-stand = Вы достаточно окрепли, чтобы встать.
wolfmed-cause-oil = низкое давление гидравлики
wolfmed-cause-oil-title-out = Отключение: низкое давление гидравлики
wolfmed-cause-oil-symptom = Давление гидравлики низкое. Каркас не может стоять.
wolfmed-cause-oil-help = Заварите пробоину и долейте гидравлическую жидкость.
wolfmed-cause-oil-help-out = Заварите пробоину и долейте гидравлическую жидкость.
wolfmed-cause-oil-help-out-blocked = Заварите пробоину и долейте гидравлическую жидкость. Корпусу мешает и что-то ещё.
wolfmed-cause-oil-down = Давление гидравлики падает. Каркас проседает.
wolfmed-cause-oil-out = Давление гидравлики потеряно. Отключение.
wolfmed-cause-oil-wake = Давление восстановлено. Системы включены.
wolfmed-cause-oil-stand = Давление держится. Вы встаёте.
wolfmed-cause-hypoxia = нет кислорода
wolfmed-cause-hypoxia-title-downed = Не хватает воздуха
wolfmed-cause-hypoxia-source-airway = нет воздуха
wolfmed-cause-hypoxia-source-lungs = лёгкие отказывают
wolfmed-cause-hypoxia-source-circulation = слабое кровообращение
wolfmed-cause-hypoxia-source-sepsis = сепсис
wolfmed-cause-hypoxia-source-sedation = дыхание замедлено
wolfmed-cause-hypoxia-source-vacuum = вакуум
wolfmed-cause-hypoxia-symptom = Вы не можете вдохнуть.
wolfmed-cause-hypoxia-help = Доберитесь до воздуха. Устраните то, что лишает вас кислорода.
wolfmed-cause-hypoxia-help-out = Нужен воздух или дыхательный баллон и устранение причины.
wolfmed-cause-hypoxia-down = Вам не хватает воздуха, вы оседаете на пол.
wolfmed-cause-hypoxia-out = Поле зрения сужается в точку.
wolfmed-cause-hypoxia-wake = Вы приходите в себя, хватая воздух ртом.
wolfmed-cause-hypoxia-stand = Дыхание выравнивается.
wolfmed-cause-sedation = передозировка
wolfmed-cause-sedation-title-downed = Сонливость
wolfmed-cause-sedation-symptom = Обезболивающее замедляет вас.
wolfmed-cause-sedation-help = Пройдёт со временем; налоксон снимет сразу. Ещё одна доза сделает хуже.
wolfmed-cause-sedation-help-out = Передозировка. Дыхание замедлено. Поможет налоксон или время.
wolfmed-cause-sedation-down = Веки тяжелеют, и вы оседаете.
wolfmed-cause-sedation-out = Обезболивающее утягивает вас в темноту.
wolfmed-cause-sedation-wake = Вы приходите в себя, в голове муть.
wolfmed-cause-sedation-stand = Сонливость отступает.
wolfmed-cause-legs = ноги
wolfmed-cause-legs-symptom = Ноги вас не держат.
wolfmed-cause-legs-help = Наложите шину или вылечите ногу. Вы можете ползти.
wolfmed-cause-legs-down = Ноги подкашиваются.
wolfmed-cause-legs-stand = Ноги снова вас держат.
wolfmed-cause-crash = откат после стимулятора
wolfmed-cause-crash-symptom = Действие стимулятора закончилось.
wolfmed-cause-crash-help = Пройдёт за секунды, если не мешает что-то ещё.
wolfmed-cause-crash-down = Стимулятор отпускает. Ноги подкашиваются.
wolfmed-cause-crash-stand = Откат проходит.
wolfmed-cause-arrest = остановка сердца
wolfmed-cause-arrest-title = Остановка сердца: { $source }
wolfmed-cause-arrest-source-blood = кровопотеря
wolfmed-cause-arrest-source-oxygen = нет кислорода
wolfmed-cause-arrest-source-heart = отказ сердца
wolfmed-cause-arrest-source-sepsis = сепсис
wolfmed-cause-arrest-source-shock = шок
wolfmed-cause-arrest-source-other = причина неизвестна
wolfmed-cause-arrest-symptom = Ваше сердце остановилось.
wolfmed-cause-arrest-help-out = Нужен дефибриллятор. Без СЛР мозг начнёт страдать примерно через минуту. Вы можете сдаться.
wolfmed-cause-arrest-out = Ваше сердце останавливается.
wolfmed-cause-shutdown = отключение
wolfmed-cause-shutdown-title = Отключение: { $source }
wolfmed-cause-shutdown-source-power = нет питания
wolfmed-cause-shutdown-source-pump = насос охлаждения не работает
wolfmed-cause-shutdown-source-fluid = нет давления гидравлики
wolfmed-cause-shutdown-symptom = Системы отключены. Без насоса или жидкости ядро медленно выгорает; пустая батарея сама по себе не вредит.
wolfmed-cause-shutdown-help-out = Вас вернёт заряженная батарея, рабочий насос или гидравлическая жидкость, если не мешает что-то ещё. Вы можете сдаться.
wolfmed-cause-shutdown-out = Питание потеряно. Отключение.
wolfmed-cause-shutdown-wake = Системы включены.
wolfmed-cause-other = что-то ещё
alerts-wolfmed-downed-pain-name = Не встать: боль
alerts-wolfmed-downed-pain-desc = Боль прижала вас к полу. Ползите и лечитесь. Обезболивающее вернёт подвижность.
alerts-wolfmed-downed-frame-name = Не встать: повреждение каркаса
alerts-wolfmed-downed-frame-desc = Сенсоры перегружены. Каркас не держит. Подвижность вернут сварка и кабель.
alerts-wolfmed-faint-pain-name = Обморок: боль
alerts-wolfmed-faint-pain-desc = Вы без сознания от боли. Пройдёт за несколько секунд.
alerts-wolfmed-downed-blood-name = Не встать: кровопотеря
alerts-wolfmed-downed-blood-desc = Голова кружится, вам холодно. Остановите кровотечение. Вам нужна кровь.
alerts-wolfmed-out-blood-name = Без сознания: кровопотеря
alerts-wolfmed-out-blood-desc = Вы очнётесь, когда кровь восстановится, если кровотечение остановлено.
alerts-wolfmed-downed-oil-name = Не встать: низкое давление гидравлики
alerts-wolfmed-downed-oil-desc = Давление гидравлики низкое. Заварите пробоину и долейте жидкость.
alerts-wolfmed-out-oil-name = Отключение: низкое давление гидравлики
alerts-wolfmed-out-oil-desc = Вы отключились из-за потери давления гидравлики. Включитесь, когда оно вернётся.
alerts-wolfmed-downed-hypoxia-name = Не хватает воздуха
alerts-wolfmed-downed-hypoxia-desc = Не хватает кислорода. Доберитесь до воздуха.
alerts-wolfmed-out-hypoxia-name = Без сознания: нет кислорода
alerts-wolfmed-out-hypoxia-desc = Вам нужен воздух или дыхательный баллон.
alerts-wolfmed-downed-sedation-name = Сонливость
alerts-wolfmed-downed-sedation-desc = Обезболивающее замедляет вас. Пройдёт со временем.
alerts-wolfmed-out-sedation-name = Без сознания: передозировка
alerts-wolfmed-out-sedation-desc = Передозировка. Дыхание замедлено. Поможет налоксон или время.
alerts-wolfmed-downed-legs-name = Не встать: ноги
alerts-wolfmed-downed-legs-desc = Ноги вас не держат. Нужна шина или лечение. Вы можете ползти.
alerts-wolfmed-downed-crash-name = Не встать: откат после стимулятора
alerts-wolfmed-downed-crash-desc = Откат после стимулятора. Пройдёт за несколько секунд.
alerts-wolfmed-out-arrest-name = Остановка сердца
alerts-wolfmed-out-arrest-desc = Сердце остановилось. Нужен дефибриллятор. Без СЛР мозг начнёт страдать примерно через минуту. Вы можете сдаться.
alerts-wolfmed-out-shutdown-name = Отключение
alerts-wolfmed-out-shutdown-desc = Системы отключены. Хуже не становится. Вас вернёт заряженная батарея или рабочий насос.
wolfmed-call-for-help-title = Позвать на помощь
wolfmed-call-for-help-prompt = Крикнуть (пусто = «{ $default }»)
wolfmed-call-for-help-default = Помогите! Мне не встать!
wolfmed-call-for-help-cooldown = Вы только что звали. Подождите.
wolfmed-limb-penalty-hands = Ваши руки ранены, всё занимает больше времени.
wolfmed-limb-penalty-hands-burn = Ваши руки сильно обожжены, всё занимает больше времени.
wolfmed-limb-penalty-legs = Ваши ноги ранены, вы двигаетесь медленно.
wolfmed-limb-penalty-legs-burn = Ваши ноги сильно обожжены, вы двигаетесь медленно.
wolfmed-downed-cant-climb = Вы не можете залезть, пока не встанете.
alerts-wolfmed-pain-name = Боль
alerts-wolfmed-pain-desc = { $severity ->
        [0] Слабая боль.
        [1] Слабая боль.
        [2] Сильная боль.
        [3] Сильная боль.
        [4] Ужасная боль.
        [5] Ужасная боль.
        [6] Агония. Ещё немного, и вы упадёте.
        [7] Агония на той грани, за которой вы упадёте.
        [8] Боль свалила вас с ног. Ползите или ждите, пока отступит.
       *[other] Вы потеряли сознание от боли. Пройдёт за несколько секунд.
    }
alerts-wolfmed-pain-mechanical-name = Перегрузка сенсоров
alerts-wolfmed-pain-mechanical-desc = { $severity ->
        [0] Незначительные сигналы неисправности.
        [1] Незначительные сигналы неисправности.
        [2] Сигналы неисправности.
        [3] Сигналы неисправности.
        [4] Сильные сигналы неисправности.
        [5] Сильные сигналы неисправности.
        [6] Сенсоры почти перегружены. Ещё немного, и вы упадёте.
        [7] Сенсоры перегружены на той грани, за которой вы упадёте.
        [8] Сенсоры перегружены: вы упали. Поможет ремонт.
       *[other] Перегрузка сенсоров вызвала перезагрузку. Вы включитесь через несколько секунд.
    }
wolfmed-grab-resist-self = Вы пытаетесь вырваться из хватки { $puller }!
wolfmed-grab-resist-others = { CAPITALIZE($user) } пытается вырваться из хватки { $puller }!
wolfmed-grab-resist-fail = Вы не можете вырваться!
wolfmed-grab-resist-free = { CAPITALIZE($user) } вырывается из хватки { $puller }!
wolfmed-grab-resist-held = { CAPITALIZE($puller) } крепко держит вас. Вам не вырваться!

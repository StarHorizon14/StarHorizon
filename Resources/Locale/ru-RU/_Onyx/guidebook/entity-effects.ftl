# WOLFGATE(Wolfmed)
reagent-effect-guidebook-suppress-pain =
    { $chance ->
        [1] Подавляет
        *[other] может подавить
    } боль на { NATURALFIXED($amount, 2) } и ускоряет её естественное угасание вплоть до { NATURALFIXED($recoveryMultiplier, 2) } раз. Повторные дозы складываются; эффект проходит за { NATURALFIXED($duration, 2) } сек.
reagent-effect-guidebook-mend-fractures =
    { $chance ->
        [1] Снижает
        *[other] может снизить
    } тяжесть подходящих переломов на { NATURALFIXED($amount, 2) } за такт метаболизма. Виды: { $wounds }. Степени: от «{ $minimumGrade }» до «{ $maximumGrade }» включительно.
reagent-effect-guidebook-all-fractures = все переломы
fracture-grade-hairline = трещина
fracture-grade-simple = без смещения
fracture-grade-displaced = со смещением
fracture-grade-comminuted = оскольчатый

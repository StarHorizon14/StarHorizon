# Вкладка «Визор» редактора персонажа. Для КПБ это вкладка «Экран», и $kind равен screen.
wg-visor-tab = { $kind ->
    [screen] Экран
    *[visor] Визор
}
wg-visor-own = { $kind ->
    [screen] Сделать свой экран
    *[visor] Сделать свой визор
}
wg-visor-own-tooltip = { $kind ->
    [screen] Заменяет черту с экраном. Снимите галочку, чтобы вернуть черту.
    *[visor] Заменяет черту с визором. Снимите галочку, чтобы вернуть черту.
}
# Для рас без черты с визором, которым его даёт синтетическое тело.
wg-visor-own-tooltip-bare = Закрывает глаза и рот и ложится поверх морды. Снимите галочку, чтобы вернуть своё лицо.
wg-visor-note = { $kind ->
    [screen] Выберите ниже настроение, чтобы увидеть и изменить его лицо. Персонаж на превью показывает то же настроение. Перезагрузка, низкий заряд и отключение показываются поверх любого из них. Шлемы и плащи скрывают экран.
    *[visor] Выберите ниже настроение, чтобы увидеть и изменить его лицо. Персонаж на превью показывает то же настроение. Маски, шлемы и плащи скрывают визор.
}
wg-visor-note-body = { $kind ->
    [screen] У собственного тела нет экрана. В студии персонажа выберите часть, которая служит экраном, и отметьте «Это экран». До тех пор изменения просто сохраняются.
    *[visor] У собственного тела нет визора. В студии персонажа выберите часть, которая служит визором, и отметьте «Это визор». До тех пор изменения просто сохраняются.
}
wg-visor-note-head = У этой головы нет экрана. Выберите голову-монитор в чертах, в разделе «Шасси», и экран появится на ней. До тех пор изменения просто сохраняются.
wg-visor-drawn = { $kind ->
    [screen] Нарисован в студии персонажа. Контуром служит рисунок части с экраном с каждой стороны.
    *[visor] Нарисован в студии персонажа. Контуром экрана служит рисунок части с визором с каждой стороны.
}
wg-visor-open-studio = Открыть студию персонажа
wg-visor-open-studio-tooltip = { $kind ->
    [screen] Нарисовать, подвинуть или растянуть часть собственного тела, которая служит экраном.
    *[visor] Нарисовать, подвинуть или растянуть часть собственного тела, которая служит визором.
}
wg-visor-window = { $kind ->
    [screen] Экран
    *[visor] Визор
}

# Визор собственного тела в студии персонажа.
wg-visor-part = { $kind ->
    [screen] Экран
    *[visor] Визор
}
wg-visor-studio = { $kind ->
    [screen] Это экран
    *[visor] Это визор
}
wg-visor-studio-tooltip = { $kind ->
    [screen] Рисунок этой части станет контуром экрана. Лица видны только внутри него. У тела один экран.
    *[visor] Рисунок этой части станет контуром экрана визора. Лица видны только внутри него. У тела один визор.
}
wg-visor-studio-reason-kind = { $kind ->
    [screen] Экраном может быть только украшение.
    *[visor] Визором может быть только украшение.
}
wg-visor-studio-reason-merge = { $kind ->
    [screen] Эта часть служит экраном. Чтобы объединить её, снимите галочку «Это экран».
    *[visor] Эта часть служит визором. Чтобы объединить её, снимите галочку «Это визор».
}
wg-visor-studio-edit = Настроить лица и экран
wg-visor-studio-edit-tooltip = { $kind ->
    [screen] Открывает редактор экрана рядом со студией. Изменения видны на фигурах.
    *[visor] Открывает редактор визора рядом со студией. Изменения видны на фигурах.
}
wg-visor-studio-chip = { $kind ->
    [screen] Экран
    *[visor] Визор
}
wg-body-rig-error-visors = У тела больше одного визора или экрана.
wg-body-rig-error-visor-kind = Визором или экраном может быть только украшение.
wg-visor-reset = Начать заново
wg-visor-reset-warning = Это сотрёт форму, экран и все сделанные вами лица.
wg-visor-percent = { $value }%
wg-visor-degrees = { $value }°

# Настроения, которых нет в круге.
wg-visor-mood-rest = Покой
wg-visor-mood-laugh = Смех
wg-visor-mood-cry = Плач
wg-visor-mood-scream = Крик
wg-visor-mood-growl = Рычание
wg-visor-mood-sleep = Сон
wg-visor-mood-dark = Отключение

# Карточка лица.
wg-visor-face = Лицо: { $mood }
wg-visor-face-own = Ваше собственное лицо.
wg-visor-face-like = Пока вы его не измените, берётся лицо «{ $mood }».
wg-visor-face-default = Стандартное лицо.
wg-visor-face-reset = Сбросить это лицо
wg-visor-face-reset-tooltip = Вернуть стандартное лицо этого настроения.
wg-visor-copy-from = Скопировать лицо
wg-visor-copy = Скопировать сюда
wg-visor-copy-tooltip = Заменить это лицо выбранным.
wg-visor-part-0 = Глаза
wg-visor-part-1 = Рот
wg-visor-part-2 = Деталь 1
wg-visor-part-3 = Деталь 2
wg-visor-pair = Пара
wg-visor-even = Обе стороны одинаковые
wg-visor-part-glow = Светится в темноте
wg-visor-first = Левая фигура
wg-visor-second = Правая фигура
wg-visor-size = Размер
wg-visor-spacing = Расстояние
wg-visor-part-side = Влево или вправо
wg-visor-part-drop = Вверх или вниз
wg-visor-turn = Поворот
wg-visor-part-color = Свой цвет этой детали
wg-visor-face-screen = Свой цвет экрана для этого настроения
wg-visor-face-idle = Своя анимация для этого настроения
wg-visor-face-idle-tooltip = Без неё экран движется так же, как в покое.

# Карточка формы.
wg-visor-shape = Форма
wg-visor-shape-reset = Сбросить форму
wg-visor-width = Ширина
wg-visor-height = Высота
wg-visor-wrap = Огибание головы
wg-visor-side = Влево или вправо
wg-visor-drop = Вверх или вниз
wg-visor-tilt = Наклон
wg-visor-curve = Изгиб

# Карточка экрана.
wg-visor-screen = Экран
wg-visor-screen-reset = Сбросить экран
wg-visor-material = Материал
wg-visor-material-tooltip = Из чего сделан экран. Насколько это заметно, задаёт блеск.
wg-visor-material-glass = Стекло
wg-visor-material-nanites = Наниты
wg-visor-material-tube = Старый кинескоп
wg-visor-material-matrix = Ламповая матрица
wg-visor-material-hologram = Голограмма
wg-visor-screen-color = Цвет экрана
wg-visor-face-color = Цвет лица
wg-visor-mood-colors = Настроения меняют цвет лица
wg-visor-rim-color = Цвет ободка
wg-visor-rim = Ободок
wg-visor-shine = Блеск
wg-visor-scanlines = Строки развёртки
wg-visor-pixel = Размер пикселя
wg-visor-blink = Моргает
wg-visor-glow = Светится весь экран
wg-visor-idle = Анимация
wg-visor-idle-tooltip = У тех, кто включил уменьшение движения, ничего не двигается и не моргает.
wg-visor-idle-none = Неподвижно
wg-visor-idle-breathe = Тускнеет и разгорается
wg-visor-idle-bob = Покачивается вверх-вниз
wg-visor-idle-sway = Покачивается из стороны в сторону
wg-visor-idle-scan = Сверху вниз бежит линия
wg-visor-speed = Скорость
wg-visor-speed-1 = Медленно
wg-visor-speed-2 = Обычно
wg-visor-speed-3 = Быстро
wg-visor-strength = Сила
wg-visor-strength-1 = Слабо
wg-visor-strength-2 = Обычно
wg-visor-strength-3 = Сильно

# Контуры.
wg-visor-outline-classic = Классический
wg-visor-outline-oval = Овал
wg-visor-outline-block = Блок
wg-visor-outline-wedge = Клин
wg-visor-outline-crest = Гребень
wg-visor-outline-goggles = Очки
wg-visor-outline-slit = Щель
wg-visor-outline-hourglass = Песочные часы
wg-visor-outline-fork = Вилка
wg-visor-outline-brow = Бровь
wg-visor-outline-tube = Скруглённый кинескоп
wg-visor-outline-letterbox = Широкая полоса

# Фигуры.
wg-visor-glyph-none = Ничего
wg-visor-glyph-round = Круглая
wg-visor-glyph-oval = Овальная
wg-visor-glyph-tall = Высокая
wg-visor-glyph-wide = Широкая
wg-visor-glyph-square = Квадрат
wg-visor-glyph-diamond = Ромб
wg-visor-glyph-ring = Кольцо
wg-visor-glyph-dot = Точка
wg-visor-glyph-line = Черта
wg-visor-glyph-upright = Вертикальная черта
wg-visor-glyph-arcup = Дуга вверх
wg-visor-glyph-arcdown = Дуга вниз
wg-visor-glyph-angled = Скошенная
wg-visor-glyph-sleepy = Сонная
wg-visor-glyph-half = Полукруг
wg-visor-glyph-squint = Прищур
wg-visor-glyph-cross = Крестик
wg-visor-glyph-plus = Плюс
wg-visor-glyph-heart = Сердце
wg-visor-glyph-star = Звезда
wg-visor-glyph-spiral = Спираль
wg-visor-glyph-smile = Улыбка
wg-visor-glyph-frown = Хмурый рот
wg-visor-glyph-flat = Прямая линия
wg-visor-glyph-open = Открытый рот
wg-visor-glyph-grin = Ухмылка
wg-visor-glyph-fangs = Клыки
wg-visor-glyph-cat = Кошачий рот
wg-visor-glyph-wobble = Волна
wg-visor-glyph-zigzag = Зигзаг
wg-visor-glyph-dots = Точки
wg-visor-glyph-blush = Румянец
wg-visor-glyph-drop = Капля
wg-visor-glyph-sparkle = Искра
wg-visor-glyph-bolt = Молния
wg-visor-glyph-exclaim = Восклицательный знак
wg-visor-glyph-question = Вопросительный знак
wg-visor-glyph-note = Нота
wg-visor-glyph-brow = Бровь
wg-visor-glyph-chevron = Шеврон
wg-visor-glyph-bars = Полосы
wg-visor-glyph-moon = Луна
wg-visor-glyph-doze = Z
wg-visor-glyph-whiskers = Усы
wg-visor-glyph-signal = Сигнал
wg-visor-glyph-triangle = Треугольник
wg-visor-glyph-prompt = Приглашение ввода
wg-visor-glyph-cursor = Курсор
wg-visor-glyph-hourglass = Песочные часы
wg-visor-glyph-battery = Батарея
wg-visor-glyph-power = Знак питания
wg-visor-glyph-trace = Кардиограмма
wg-visor-glyph-static = Помехи

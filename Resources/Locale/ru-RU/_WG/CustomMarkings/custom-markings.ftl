# WG-PORT(CustomMarkings): только то, что показывает студия персонажа.
wg-custom-marking-tile-tooltip = { $name } ({ $placement })
wg-custom-marking-tile-new-tooltip = Нарисовать новую черту.
wg-custom-marking-default-name = Своя черта
wg-custom-marking-library-delete-confirm = Точно?
wg-custom-marking-library-all-characters = Для всех персонажей
wg-custom-marking-reason-loading = Загрузка...
wg-custom-marking-reason-worn-full = Персонаж носит черт: { $max }. Это предел. Сначала снимите одну.
wg-custom-marking-reason-unsaved-character = Сначала сохраните персонажа. Тогда черту можно будет оставить только ему.
wg-custom-marking-editor-group-draw = Рисование
wg-custom-marking-editor-group-facing = Сторона
wg-custom-marking-editor-undo = Отменить (Ctrl+Z)
wg-custom-marking-editor-redo = Вернуть (Ctrl+Y)
wg-custom-marking-editor-symmetry = Симметрия (M): рисовать сразу на обеих половинах тела.
wg-custom-marking-editor-side-mirror = Зеркало сторон (S): рисовать сразу на обоих видах сбоку. На втором рисунок отражён.
wg-custom-marking-editor-nudge = Сдвинуть { $layer ->
    [erase] стёртую область
   *[drawing] рисунок
} с этой стороны на один пиксель { $direction ->
    [left] влево
    [right] вправо
    [up] вверх
   *[down] вниз
}.
wg-custom-marking-editor-flip = Отразить { $layer ->
    [erase] стёртую область
   *[drawing] рисунок
} с этой стороны слева направо.
wg-custom-marking-editor-mirror = Скопировать { $layer ->
    [erase] стёртую область
   *[drawing] рисунок
} на другой вид сбоку, зеркально.
wg-custom-marking-editor-clear = { $layer ->
    [erase] Вернуть тело с этой стороны.
    [glow] Убрать свечение с этой стороны.
   *[drawing] Очистить эту сторону.
}
wg-custom-marking-editor-glow-moves = Свечение двигается вместе с пикселями. Двигайте рисунок.
wg-custom-marking-editor-mirror-sides = Доступно только для видов сбоку.
wg-custom-marking-editor-show-hair-tooltip = Показать или скрыть на холсте волосы и бороду. У персонажа они останутся.
wg-custom-marking-editor-opacity = Непрозрачность
wg-custom-marking-editor-opacity-tooltip = Непрозрачность в процентах: от 5 до 100.
wg-custom-marking-editor-colour-skin = Цвет кожи персонажа
wg-custom-marking-editor-colour-hair = Цвет волос персонажа
wg-custom-marking-editor-colour-facial-hair = Цвет бороды персонажа
wg-custom-marking-editor-colour-eyes = Цвет глаз персонажа
wg-custom-marking-editor-used-colours-none = Здесь появятся цвета, которыми вы рисуете.
wg-custom-marking-editor-used-colour = { $hex }, непрозрачность { $opacity }%
wg-custom-marking-editor-placement = Размещение
wg-custom-marking-editor-frames = Кадры
wg-custom-marking-editor-frame-count = { $frame } из { $frames }
wg-custom-marking-editor-frame-strip = Щёлкните по кадру, чтобы рисовать на нём. Перетащите кадр, чтобы передвинуть. Клавиши [ и ] выбирают соседний кадр.
wg-custom-marking-editor-frame-seconds = { $seconds } с
wg-custom-marking-editor-frame-add = Добавить после этого кадра его копию. Черта с двумя и более кадрами анимирована.
wg-custom-marking-editor-frame-remove = Удалить этот кадр.
wg-custom-marking-editor-frame-play = Проиграть кадры (пробел).
wg-custom-marking-editor-frame-reverse = Поставить кадры в обратном порядке.
wg-custom-marking-editor-frame-time-all = Задать время этого кадра всем кадрам.
wg-custom-marking-editor-frame-ping-pong = После последнего кадра играть кадры в обратном порядке. Нужно не меньше трёх кадров.
wg-custom-marking-editor-frame-needs-two = Нужно не меньше двух кадров.
wg-custom-marking-editor-frame-max = У черты может быть не больше { $max } кадров.
wg-custom-marking-editor-onion-skin = Прошлый кадр
wg-custom-marking-editor-onion-skin-tooltip = Показывать бледную копию предыдущего кадра.
wg-custom-marking-editor-frame-time = Секунды
wg-custom-marking-editor-frame-time-tooltip = Сколько секунд показывается этот кадр: от { $min } до { $max }.
wg-custom-marking-editor-erase-too-much = Стёрто слишком много. Не меньше { $percent }% тела должно остаться или быть закрыто рисунком.
wg-custom-marking-editor-reach = Рисовать можно на теле, на других его чертах и не дальше { $margin } пикселей от них. Линия показывает границу.
wg-custom-marking-layer-drawing = Рисунок
wg-custom-marking-layer-drawing-tooltip = Рисовать черту (1).
wg-custom-marking-layer-erase = Стереть тело
wg-custom-marking-layer-erase-tooltip = Скрыть тело под чертой (2). Не меньше { $percent }% тела должно остаться или быть закрыто рисунком.
wg-custom-marking-layer-glow = Свечение
wg-custom-marking-layer-glow-tooltip = Заставить пиксели рисунка светиться (3). Они остаются яркими в темноте и светятся, даже если сменить их цвет.
wg-custom-marking-editor-canvas-large = Холст 64
wg-custom-marking-editor-canvas-large-tooltip = Вкл.: рисовать на всём холсте 64 пикселя своего тела. Выкл.: рисовать в рамке человека 32 пикселя. Рисунок остаётся на том же месте тела. Черта на 64 пикселя видна только на своём теле на 64 пикселя.
wg-custom-marking-tool-pencil = { $layer ->
    [erase] Карандаш (B): стирает тело
    [glow] Карандаш (B): заставляет пиксели светиться
   *[drawing] Карандаш (B): рисует
}
wg-custom-marking-tool-eraser = { $layer ->
    [erase] Ластик (E): возвращает тело
    [glow] Ластик (E): убирает свечение
   *[drawing] Ластик (E): очищает пиксели
}
wg-custom-marking-tool-fill = { $layer ->
    [glow] Заливка (F): заставляет светиться область одного цвета
   *[other] Заливка (F): меняет цвет области одного цвета
}
wg-custom-marking-tool-fill-erase = На этом слое заливка не работает.
wg-custom-marking-tool-picker = Пипетка (I): берёт цвет пикселя рисунка или тела
wg-custom-marking-hint-pencil = { $layer ->
    [erase] Левая кнопка: стереть тело. Правая: вернуть.
    [glow] Левая кнопка: добавить свечение. Правая: убрать.
   *[drawing] Левая кнопка: рисовать. Правая: очистить.
}
wg-custom-marking-hint-eraser = { $layer ->
    [erase] Левая кнопка: вернуть тело.
    [glow] Левая кнопка: убрать свечение.
   *[drawing] Левая кнопка: очистить пиксели.
}
wg-custom-marking-hint-fill = { $layer ->
    [glow] Левая кнопка: добавить свечение области одного цвета. Правая: убрать.
   *[other] Левая кнопка: залить область одного цвета. Правая: очистить её.
}
wg-custom-marking-hint-picker = Щёлкните по пикселю, чтобы взять его цвет.
wg-custom-marking-hint-keys = Shift+щелчок: линия. Alt+щелчок: взять цвет. - и =: размер кисти.
wg-custom-marking-facing-south = Спереди
wg-custom-marking-facing-north = Сзади
wg-custom-marking-facing-east = Вправо
wg-custom-marking-facing-west = Влево
wg-custom-marking-placement-behind = За телом
wg-custom-marking-placement-behind-hint = Рисунок позади тела, но перед хвостом или крыльями. Если одежда скрывает хвост, она скрывает и рисунок на нём.
wg-custom-marking-placement-behind-short = За телом
wg-custom-marking-placement-skin = На коже
wg-custom-marking-placement-skin-hint = Рисунок на теле, под бельём и одеждой. Кисти и ступни его закрывают. Чтобы рисовать на них, выберите «На кистях и ступнях».
wg-custom-marking-placement-skin-short = Под одеждой
wg-custom-marking-placement-hands = На кистях и ступнях
wg-custom-marking-placement-hands-hint = Рисунок на кистях и ступнях, под перчатками и обувью. На остальном теле он виден поверх униформы.
wg-custom-marking-placement-hands-short = На кистях и ступнях
wg-custom-marking-placement-hair = На волосах
wg-custom-marking-placement-hair-hint = Рисунок на голове, волосах и ушах, под шапками и масками. Головной убор, скрывающий волосы, скрывает и рисунок.
wg-custom-marking-placement-hair-short = Скрыт головным убором
wg-custom-marking-placement-front = Поверх одежды
wg-custom-marking-placement-front-hint = Рисунок перед телом и всей одеждой. Подходит для хвоста на виде сзади. Если одежда скрывает хвост, она скрывает и рисунок на нём.
wg-custom-marking-placement-front-short = Поверх всего
wg-custom-marking-placement-undergarmenttop = Бельё (верх)
wg-custom-marking-placement-undergarmenttop-hint = Рисунок служит майкой под одеждой.
wg-custom-marking-placement-undergarmenttop-short = Слой майки
wg-custom-marking-placement-undergarmentbottom = Бельё (низ)
wg-custom-marking-placement-undergarmentbottom-hint = Рисунок служит нижним бельём под одеждой.
wg-custom-marking-placement-undergarmentbottom-short = Слой белья
wg-custom-marking-error-cooldown = Слишком быстро. Подождите и попробуйте снова.
wg-custom-marking-error-failed = Сервер не сохранил черту. Попробуйте снова.
wg-custom-marking-error-import = Нужен PNG 64x64 или 32x32 либо сохранённый файл черты.
wg-custom-marking-close-title = Несохранённые изменения
wg-custom-marking-close-text = Есть несохранённые изменения. Если сохранить их, персонаж их наденет.
wg-custom-marking-close-save = Сохранить
wg-custom-marking-close-discard = Закрыть без сохранения
wg-custom-marking-close-keep = Продолжить

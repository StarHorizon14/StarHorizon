## 3D-вид (SS12): окно настроек и вкладка в настройках игры
ui-options-tab-3d = 3D
ui-options-header-3d = 3D-вид
ui-options-function-toggle3d-view = Переключить 3D / 2D
ui-options-function-toggle3d-camera-mode = Первое / третье лицо
ui-options-function-render3d-free-cursor = Освободить мышь (удерживать)

ui-options-3d-use-3d = Использовать 3D-вид
ui-options-3d-use-3d-tooltip = Сервер может включать 3D-вид принудительно, пока вы живы.
ui-options-3d-fov = Поле зрения:
ui-options-3d-sensitivity = Чувствительность мыши:
ui-options-3d-render-scale = Масштаб отрисовки:
ui-options-3d-invert-y = Инвертировать вертикальный обзор
ui-options-3d-crosshair-names = Показывать имена под прицелом
ui-options-3d-first-person = Начинать от первого лица

render3d-settings-title = Настройки 3D-вида
render3d-settings-general = Общее
render3d-settings-view = Обзор
render3d-settings-keys = Клавиши
render3d-settings-use-3d = Использовать 3D-вид
render3d-settings-first-person = Начинать от первого лица
render3d-settings-fov = Поле зрения
render3d-settings-wall-height = Высота стен
render3d-settings-sensitivity = Чувствительность мыши
render3d-settings-render-scale = Масштаб отрисовки
render3d-settings-invert-y = Инвертировать вертикальный обзор
render3d-settings-crosshair-names = Показывать имена под прицелом
render3d-settings-point-list = Показывать список того, на что я смотрю
render3d-pointlist-title = Под прицелом
render3d-pointlist-nothing = ничего
render3d-pointlist-more = и ещё { $count }
render3d-pointlist-target = Цель: { $name } (нажмите ещё раз, чтобы использовать)
render3d-pointlist-hint-toggle = { $key } — показать / скрыть
render3d-pointlist-hint-choose = Вверх / Вниз, затем { $select }: выбрать; ещё раз { $select }: использовать
render3d-pointlist-hint-choose-click = или зажмите { $key } и щёлкните по строке
render3d-settings-minimap = Показывать миникарту
render3d-settings-minimap-rotate = Миникарта поворачивается вместе с камерой
render3d-settings-minimap-size = Размер миникарты
render3d-settings-minimap-range = Радиус миникарты (тайлы)
render3d-settings-press-key = Нажмите клавишу... (Esc — отмена)
render3d-settings-unbound = Не назначено
render3d-key-toggle-view = Переключить 3D / 2D
render3d-key-toggle-camera = Первое / третье лицо
render3d-key-free-cursor = Освободить мышь (удерживать)
render3d-key-open-settings = Открыть эти настройки
render3d-key-minimap = Миникарта (вкл / выкл)
render3d-key-minimap-size = Размер миникарты (малая / большая)
render3d-key-point-list = Список того, на что я смотрю (вкл / выкл)
render3d-key-point-list-up = Список: вверх
render3d-key-point-list-down = Список: вниз
render3d-key-point-list-select = Список: выбрать, ещё раз — использовать

render3d-quality-lowered = Качество графики снижено до { $level ->
        [low] низкого
        [medium] среднего
        [high] высокого
       *[other] { $level }
    } из-за низкой частоты кадров. Изменить можно в настройках 3D (O).
render3d-quality-scale = Масштаб отрисовки снижен до { $scale } из-за низкой частоты кадров. Изменить можно в настройках 3D (O).
render3d-quality-measuring = Запуск на максимальной графике. Частота кадров измеряется, и если она окажется слишком низкой, графика снизится сама.
render3d-quality-restored = Снова максимальная графика (в прошлый раз она была снижена автоматически). Частота кадров измеряется заново.

render3d-settings-graphics = Графика
render3d-settings-quality = Пресет качества
render3d-settings-supersample = Сглаживание (суперсэмплинг)
render3d-settings-quality-low = Низкое
render3d-settings-quality-medium = Среднее
render3d-settings-quality-high = Высокое
render3d-settings-quality-custom = Своё
render3d-settings-auto-quality = Снижать качество автоматически, если тормозит
render3d-fx-bloom = Свечение вокруг ламп и экранов
render3d-fx-fxaa = Сглаживание зубчатых краёв
render3d-fx-ao = Мягкие тени в углах и под предметами
render3d-fx-surface = Затенение стен, пола и потолка
render3d-fx-ambient = Слабый свет там, где не видно (без чёрных дыр)
render3d-fx-shadows = Тени под персонажами и предметами
render3d-fx-outline = Обводка персонажей и предметов
render3d-fx-sharp = Более чёткие и стабильные спрайты
render3d-fx-grade = Цветокоррекция и виньетка
render3d-fx-haze = Дымка вдали
render3d-fx-sky = Звёзды и туманность в космосе
render3d-fx-fixtures = Светящиеся настенные лампы
render3d-fx-glass = Прозрачное стекло в окнах и решётках
render3d-fx-head-bob = Покачивание головы при ходьбе
render3d-fx-flashlight = Луч фонарика туда, куда смотрите
render3d-fx-motion = Движение камеры: шаги, покачивание, крен
render3d-fx-grain = Плёночное зерно
render3d-fx-door-slide = Двери открываются сдвигом створок
render3d-fx-size-thickness = Толщина по размеру, спрайт с двух сторон
render3d-fx-item-lift = Предметы на полу: приподняты, с тенью и обводкой
render3d-fx-item-lean = Предметы на полу: наклон к камере
render3d-fx-item-surface = Предметы лежат на столах, стеллажах и кроватях и не прячутся в них
render3d-fx-item-spread = Предметы в одной куче немного раздвигаются
render3d-fx-item-thick = Предметы на полу: объём
render3d-fx-item-fixed = Предметы на полу: постоянный наклон, не поворачиваются к камере
render3d-fx-object-fixed = Мебель и машины: неподвижны и смотрят туда, куда повёрнуты
render3d-fx-char-lean = Персонажи: лёгкий наклон назад
render3d-fx-char-thick = Персонажи: объём
render3d-fx-object-lean = Объекты и машины: лёгкий наклон назад
render3d-fx-object-thick = Объекты и машины: объём
render3d-settings-shapes = Форма предметов
render3d-settings-thickness-layers = Детализация объёма (слои)

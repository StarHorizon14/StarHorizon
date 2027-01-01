# Производители шасси: особенность каждого комплекта и её цена.
wg-ipc-maker-bishop = Bishop Cybernetics
wg-ipc-maker-bishop-desc = Рабочие фонари в запястьях. Пока они горят, они тратят вполовину столько же заряда, сколько само шасси. Тело из плоти вместо этого быстрее проголодается.
wg-ipc-maker-hephaestus = Hephaestus Industries
wg-ipc-maker-hephaestus-desc = Ящики и шкафы не замедляют вас, когда вы их тащите. Работа ручным инструментом идёт на четверть дольше.
wg-ipc-maker-wardtakahashi = Ward-Takahashi
wg-ipc-maker-wardtakahashi-desc = Если вторая конечность пары на месте, оторванная рука или кисть сразу садится крепко и не требует ремонта. Ставить её вдвое дольше.
wg-ipc-maker-zenghu = Zeng-Hu Pharmaceuticals
wg-ipc-maker-zenghu-desc = Ваши руки чувствуют пульс и раны под одеждой. Чтобы их оторвать, нужно на четверть меньше урона.
wg-ipc-maker-morpheus = Morpheus Cyberkinetics
wg-ipc-maker-morpheus-desc = Вы тратите на пятую часть меньше заряда. Батарея внутри вас заряжается вдвое дольше, чем бы её ни заряжали.
wg-ipc-maker-shellguard = Shellguard Munitions
wg-ipc-maker-shellguard-desc = Потоки воздуха и столкновения не сбивают вас с ног. Ваши шаги громкие.
wg-ipc-maker-xion = Xion Manufacturing Group
wg-ipc-maker-xion-desc = Ваши стопы держатся за обшивку без магнитных ботинок. При этом вы ходите медленно.

# Установка комплекта.
wg-ipc-maker-start = Вы начинаете ставить комплект. Это займёт две минуты, стойте на месте.
wg-ipc-maker-fitted = Комплект { $maker } установлен. { $habit }
wg-ipc-maker-refuse-not-ipc = Комплект рассчитан на КПБ и тех, у кого синтетическое тело.
wg-ipc-maker-refuse-flesh = Комплект ставится только на машинные конечности, а ваши из плоти.
wg-ipc-maker-refuse-chassis-only = Телу из плоти комплект этого производителя ничего не даёт.
wg-ipc-maker-refuse-custom = Комплект не подходит к собственному телу.
wg-ipc-maker-refuse-missing = Сначала нужна вся пара конечностей.
wg-ipc-maker-refuse-hardware = Комплект ставится только на обычные машинные конечности, без другой начинки.
wg-ipc-maker-refuse-same = Этот комплект уже стоит.
wg-ipc-maker-part-examine = Установлен комплект { $maker }.
wg-ipc-maker-lamp-flat = Не хватает питания для фонарей.

# Руки Zeng-Hu.
wg-ipc-touch-verb = Прощупать пульс и раны
wg-ipc-touch-verb-desc = Ощупать руками за 3 секунды, хоть в одежде, хоть без. Анализатор здоровья скажет больше.
wg-ipc-touch-start = { CAPITALIZE(THE($user)) } ощупывает вас в поисках ран.
wg-ipc-touch-title = [bold]Вы ощупываете: { THE($target) }.[/bold]
wg-ipc-touch-no-wounds = Ран вы не находите.
wg-ipc-touch-part = [color=#9fd3e0]{ $part }:[/color] { $findings }
wg-ipc-touch-pulse-strong = Пульс сильный.
wg-ipc-touch-pulse-irregular = Пульс неровный.
wg-ipc-touch-pulse-weak = Пульс слабый и частый.
wg-ipc-touch-pulse-faint = Пульс едва прощупывается.
wg-ipc-touch-pulse-none = Пульса нет.
wg-ipc-touch-pump = Пульса нет, только гудит насос.
wg-ipc-touch-pump-none = Пульса нет, и насос стоит.

# Предметы и действия.
ent-WGIpcMakerKitBishop = комплект рук Bishop
    .desc = Пара рук от Bishop Cybernetics с рабочими фонарями в запястьях. Ставится на машинные руки самим владельцем.
ent-WGIpcMakerKitHephaestus = комплект рук Hephaestus
    .desc = Пара рук от Hephaestus Industries, созданных таскать грузы. Ставится на машинные руки самим владельцем.
ent-WGIpcMakerKitWardTakahashi = комплект рук Ward-Takahashi
    .desc = Пара рук от Ward-Takahashi с запирающимися муфтами. Ставится на машинные руки самим владельцем.
ent-WGIpcMakerKitZengHu = комплект рук Zeng-Hu
    .desc = Пара рук от Zeng-Hu Pharmaceuticals с чуткими кончиками пальцев. Ставится на машинные руки самим владельцем.
ent-WGIpcMakerKitMorpheus = комплект ног Morpheus
    .desc = Пара ног от Morpheus Cyberkinetics с экономными приводами. Ставится на машинные ноги самим владельцем.
ent-WGIpcMakerKitShellguard = комплект ног Shellguard
    .desc = Пара ног от Shellguard Munitions, таких же тяжёлых, как на вид. Ставится на машинные ноги самим владельцем.
ent-WGIpcMakerKitXion = комплект ног Xion
    .desc = Пара ног от Xion Manufacturing Group с магнитами в стопах. Ставится на машинные ноги самим владельцем.
ent-WGIpcWristLamps = фонари в запястьях
ent-WGActionIpcGrip = Сцепление с обшивкой
    .desc = Зацепиться стопами за обшивку или отпустить её. Вы держитесь на ногах без гравитации, но ходите медленно.
ent-WGActionIpcLamp = Фонари в запястьях
    .desc = Включить или выключить фонари в запястьях. Пока горят, они расходуют энергию.

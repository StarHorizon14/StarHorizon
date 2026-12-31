# WOLFGATE(EnergyShield): перевод энергетических щитов и МОД-скафандра «Эгида».

personal-shield-examine-up = Щит [color=#00AAFF]поднят[/color], заряд [color=#00AAFF]{ $percent }%[/color].
personal-shield-examine-spinup = Щит [color=orange]разворачивается[/color].
personal-shield-examine-broken = Щит [color=red]рассыпается[/color].
personal-shield-examine-offline = Щит [color=red]перезапускается[/color]. Осталось секунд: { $seconds }.
personal-shield-examine-down = Щит [color=darkgray]опущен[/color].
personal-shield-toggle-fractured = Щит перезапускается. Осталось секунд: { $seconds }.
personal-shield-toggle-not-equipped = Щит нужно надеть, прежде чем включать.

wg-energy-shield-already-running = У вас уже работает другой энергощит. Сначала выключите его.
wg-energy-shield-lockout = Ваш прошлый щит только что пробили. Другой можно включить через { $seconds } с.
wg-energy-shield-collapse-self = Ваш энергощит пробит!
wg-energy-shield-collapse-others = Энергощит { $wearer } пробит!

wg-energy-shield-examine-ranged = Останавливает [color=lightblue]пули, лучи и брошенные предметы[/color]. Лазеры и разряды тратят больше заряда.
wg-energy-shield-examine-stamina = Останавливает [color=lightblue]оглушающие выстрелы[/color].
wg-energy-shield-examine-melee = [color=orange]Не останавливает[/color] клинки, дубинки и кулаки.
wg-energy-shield-examine-charge = При каждом включении он [color=yellow]пуст[/color] и заполняется примерно за { $seconds } с.
wg-energy-shield-examine-emp = ЭМИ [color=red]пробивает[/color] его.
wg-energy-shield-examine-emp-hardened = После ЭМИ сохраняет [color=yellow]{ $percent }%[/color] заряда.
wg-energy-shield-examine-slow = Пока он включён, владелец движется на [color=yellow]{ $percent }%[/color] медленнее.

ent-ActionActivatePersonalShield = Энергощит
    .desc = Поднять или опустить энергощит скафандра. Он включается пустым и постепенно заполняется.
ent-ModsuitModuleBuiltinAegisShield = встроенный энергощит
    .desc = Световой излучатель в блоке управления «Эгиды». Загерметизируйте скафандр, затем включите щит действием или альт-кликом по блоку. Щит останавливает выстрелы и брошенные предметы, но не удары в ближнем бою.

ent-WGAsfClothingModsuitAegis = блок управления МОД-скафандра «Эгида»
    .desc = Полевой МОД-скафандр со световым излучателем в блоке управления. Загерметизируйте скафандр, затем включите щит действием или альт-кликом по блоку: он поглощает огонь, пока его не пробьют.
ent-WGAsfClothingModsuitAegisPowerCell = { ent-WGAsfClothingModsuitAegis }
    .desc = { ent-WGAsfClothingModsuitAegis.desc }
    .suffix = Батарея высокой ёмкости
ent-WGAsfClothingModsuitHelmetAegis = шлем МОД-скафандра «Эгида»
    .desc = Серый бронированный шлем. Визор светится, пока работает излучатель.
ent-WGAsfClothingModsuitGauntletsAegis = перчатки МОД-скафандра «Эгида»
    .desc = Бронированные перчатки МОД-скафандра.
ent-WGAsfClothingModsuitChestplateAegis = нагрудник МОД-скафандра «Эгида»
    .desc = Серый бронированный нагрудник с фиолетовыми световыми швами.
ent-WGAsfClothingModsuitBootsAegis = ботинки МОД-скафандра «Эгида»
    .desc = Герметичные бронированные ботинки с магнитными захватами, которые держат даже вне корпуса.

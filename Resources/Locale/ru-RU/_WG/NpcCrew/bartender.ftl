wg-crew-role-bartender = Бармен
ent-WGMobCrewBartender = бармен
    .desc = Протирает один и тот же стакан всякий раз, когда на него смотришь.

## Меню. Ключевые слова через запятую, совпадают целыми словами; побеждает самое длинное совпадение.
## Русские и английские варианты, чтобы заказ понимался на обоих языках.

wg-bartender-drink-beer = пиво
wg-bartender-drink-beer-keywords = пиво, пива, пивка, пивко, кружку пива, кружка пива, лагер, beer, beers, a pint, pint, lager
wg-bartender-drink-ale = эль
wg-bartender-drink-ale-keywords = эль, эля, кружку эля, кружка эля, ale, ales, a pint of ale, pint of ale
wg-bartender-drink-wine = вино
wg-bartender-drink-wine-keywords = вино, вина, винца, бокал вина, красное вино, красного вина, wine, glass of wine, red wine, vino
wg-bartender-drink-whiskey = виски
wg-bartender-drink-whiskey-keywords = виски, вискарь, вискаря, скотч, бурбон, whiskey, whisky, whiskeys, scotch, bourbon
wg-bartender-drink-gin-tonic = джин-тоник
wg-bartender-drink-gin-tonic-keywords = джин-тоник, джин тоник, джин с тоником, джина, джин, gin and tonic, gin & tonic, gin tonic, g&t, g & t, gin
wg-bartender-drink-whiskey-cola = виски-кола
wg-bartender-drink-whiskey-cola-keywords = виски-кола, виски кола, виски колу, виски с колой, whiskey cola, whisky cola, whiskey and cola, whisky and cola, whiskey coke, jack and coke
wg-bartender-drink-cuba-libre = куба либре
wg-bartender-drink-cuba-libre-keywords = куба либре, ром с колой, ром кола, ром колу, ром, рома, cuba libre, rum and cola, rum and coke, rum cola, rum
wg-bartender-drink-tequila-sunrise = текила санрайз
wg-bartender-drink-tequila-sunrise-keywords = текила санрайз, текилу санрайз, текила, текилу, текилы, tequila sunrise, tequila
wg-bartender-drink-black-russian = чёрный русский
wg-bartender-drink-black-russian-keywords = чёрный русский, черный русский, чёрного русского, черного русского, black russian
wg-bartender-drink-cola = кола
wg-bartender-drink-cola-keywords = кола, колу, колы, газировку, газировка, лимонад, что-нибудь безалкогольное, безалкогольное, cola, coke, soda, something soft

## Что говорит посетитель. Через запятую, совпадение целыми словами.

wg-bartender-order-cues = пожалуйста, можно, можно мне, дай, дайте, налей, налейте, плесни, мне, хочу, я буду, буду, возьму, я возьму, ещё, еще, ещё одну, еще одну, повтори, сделай, сделайте, please, can i get, could i get, can i have, could i have, i'll have, i'll take, i'd like, i would like, give me, pour me, get me, i want, i'll get, another, one more, make me
wg-bartender-address-cues = бармен, бармена, бармену, трактирщик, выпить, выпивку, что-нибудь выпить, bartender, barkeep, barman, barmaid, barkeeper, a drink, something to drink
wg-bartender-menu-cues = меню, что есть, что у вас есть, что у тебя есть, что наливаешь, что наливаете, что можешь сделать, что на розлив, какие напитки, напитки, карта напитков, menu, what do you have, what have you got, what've you got, what you got, what do you serve, what can you make, what's on tap, what's on, drinks list, what drinks, any drinks

## Что говорит он.

wg-bartender-ack-1 = { $drink }, сейчас будет.
wg-bartender-ack-2 = Уже наливаю: { $drink }.
wg-bartender-ack-3 = Без проблем. { $drink }.
wg-bartender-ack-queued =
    { $drink }, { $name }. { $ahead ->
        [one] Перед вами один.
       *[other] Перед вами: { $ahead }.
    }
wg-bartender-serve-1 = Ваш напиток: { $drink }, { $name }.
wg-bartender-serve-2 = { $drink }. Приятного.
wg-bartender-serve-3 = Держите, { $name }: { $drink }. Осторожно, стекло.
wg-bartender-menu = Сегодня наливаю: { $menu }.
wg-bartender-menu-separator = { ", " }
wg-bartender-unknown = Такое не сделаю, извините. Могу налить: { $menu }.
wg-bartender-out = Сегодня не будет, извините: { $drink } закончилось.
wg-bartender-ran-out = Бутылка опустела на середине, { $drink } не вышло. Извините.
wg-bartender-no-glass = Чистых стаканов нет. Дайте минутку.
wg-bartender-busy = Тут очередь, { $name }. Минутку.
wg-bartender-one-at-a-time = Сначала дождитесь того, что уже заказали, { $name }.
wg-bartender-refuse = Тебе не наливаю.
wg-bartender-give-up = Не смог донести до вас: { $drink }. Закажите ещё раз.
wg-bartender-spilled = Ваш заказ пропал, извините: { $drink }. Закажите ещё раз.

## Его действия.

wg-bartender-verb-order = Заказать напиток
wg-bartender-verb-menu = Спросить меню

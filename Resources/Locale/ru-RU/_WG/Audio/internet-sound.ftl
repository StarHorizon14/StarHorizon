# звук из интернета от администрации


## Радио у игроков

wg-internet-sound-popup-title = Радио администрации
wg-internet-sound-popup-played = Включил: { $admin }
wg-internet-sound-popup-played-stealth = Сейчас играет
wg-internet-sound-popup-loading = Настройка... (от { $admin })
wg-internet-sound-popup-loading-stealth = Настройка...
wg-internet-sound-popup-volume = Громкость
wg-internet-sound-popup-stop = Заглушить

## Окно администратора

wg-admin-tab-internet-sound = Звук из интернета
wg-internet-sound-admin-title = Звук из интернета
wg-internet-sound-admin-info = Проигрывает ссылку на YouTube, SoundCloud и т.п. всем подключённым игрокам.
wg-internet-sound-admin-url = https://...
wg-internet-sound-admin-play = Играть
wg-internet-sound-admin-stealth-play = Играть анонимно
wg-internet-sound-admin-stealth-play-tooltip = Никто, включая других админов, не увидит, кто включил звук. В админ-логах вы всё равно будете указаны.
wg-internet-sound-admin-stealth-requester = безымянный админ
wg-internet-sound-admin-stop = Остановить для всех
wg-internet-sound-admin-pa = Через громкую связь корабля
wg-internet-sound-admin-grid = ID грида
wg-internet-sound-admin-pa-hint = Трек играет из динамиков корабля.
wg-internet-sound-admin-need-grid = Укажите ID грида корабля.

## Сообщения о состоянии

wg-internet-sound-server-name = Сервер
wg-internet-sound-disabled = Звук из интернета отключён на этом сервере.
wg-internet-sound-invalid-url = Нужна HTTPS-ссылка на стандартном порту (443).
wg-internet-sound-fetching = Загрузка { $url }...
wg-internet-sound-sending = Отправка «{ $title }» ({ $size } МБ) игрокам: { $count }. Начнётся, когда он будет у всех.
wg-internet-sound-playing = Играет «{ $title }» для всех.
wg-internet-sound-playing-pa = Играет «{ $title }» через громкую связь { $ship }.
wg-internet-sound-stopped = Звук из интернета остановлен для всех.
wg-internet-sound-busy = «{ $title }» ещё играет. Остановите его, прежде чем включать другое.
wg-internet-sound-busy-fetching = Звук ещё загружается. Остановите его, прежде чем включать другое.
wg-internet-sound-busy-sending = «{ $title }» ещё отправляется. Остановите его, прежде чем включать другое.
wg-internet-sound-no-ship = Это не корабль, или его уже нет.
wg-internet-sound-no-source = Динамика больше нет.
wg-internet-sound-error-playlist-empty = Не удалось прочитать плейлист. { $detail }
wg-internet-sound-no-speakers = На { $ship } нет работающих динамиков громкой связи.
wg-internet-sound-too-many = Уже играет слишком много звуков. Дождитесь окончания одного из них.
wg-internet-sound-admin-entry = «{ $title }» от { $admin }
wg-internet-sound-admin-entry-pa = { $ship }: «{ $title }» от { $admin }
wg-internet-sound-admin-fetching = Загрузка звука...
wg-internet-sound-admin-sending = Отправка звука игрокам...
wg-internet-sound-admin-idle = Ничего не играет.
wg-internet-sound-error-ytdlp-missing = yt-dlp не найден ({ $detail }). Установите его или задайте wg.internet_sound.ytdlp_path.
wg-internet-sound-error-ffmpeg-missing = ffmpeg не найден ({ $detail }). Установите его или задайте wg.internet_sound.ffmpeg_path.
wg-internet-sound-error-download = yt-dlp не смог загрузить ссылку: { $detail }
wg-internet-sound-error-download-too-large = Загрузка превысила лимит в { $detail } МБ.
wg-internet-sound-error-host = { $detail } — частный, локальный или неразрешимый адрес, это запрещено.
wg-internet-sound-error-https = Ссылка и все адреса загрузки должны быть HTTPS на порту 443. Незашифрованные перенаправления и потоки запрещены.
wg-internet-sound-error-rejected = Это прямая трансляция или запись длиннее { $detail } секунд.
wg-internet-sound-error-transcode = ffmpeg не смог сконвертировать звук: { $detail }. Нужна поддержка libvorbis.
wg-internet-sound-error-too-large = Сконвертированный звук весит { $detail } МБ, это больше лимита.
wg-internet-sound-error-unplayable = Звук после конвертации в формате, который игра не воспроизводит. Смотрите лог сервера.
wg-internet-sound-error-timeout = Загрузка заняла слишком много времени и была отменена.
wg-internet-sound-error-unknown = Что-то пошло не так при загрузке звука. Смотрите лог сервера.

## Команды

cmd-playinternetsound-desc = Проигрывает ссылку, поддерживаемую yt-dlp (YouTube, SoundCloud и др.), всем подключённым игрокам.
cmd-playinternetsound-help =
    Использование: { $command } <ссылка> [stealth]
    С stealth true никому не показывается, кто включил звук; это видно только в админ-логах.
cmd-playinternetsound-hint = <ссылка>
cmd-playinternetsound-hint-stealth = [stealth]
cmd-playinternetsound-invalid-args = Ожидается ссылка и необязательный флаг stealth.
cmd-playinternetsound-invalid-stealth = { $value } — это не true и не false.
cmd-playinternetsoundpa-desc = Проигрывает ссылку через громкую связь корабля.
cmd-playinternetsoundpa-help = Использование: { $command } <грид> <ссылка> [stealth]
cmd-playinternetsoundpa-hint-grid = <грид>
cmd-playinternetsoundpa-invalid-args = Ожидается ID грида, ссылка и необязательный флаг stealth.
cmd-playinternetsoundpa-invalid-grid = { $grid } — это не грид.
cmd-stopinternetsound-desc = Останавливает текущий звук из интернета для всех.
cmd-stopinternetsound-help = Использование: { $command }

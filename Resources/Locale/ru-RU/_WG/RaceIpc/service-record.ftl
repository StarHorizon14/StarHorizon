# Список последних ремонтов.
wg-ipc-service-list-verb = Журнал обслуживания
wg-ipc-service-list-verb-desc = Последние ремонты этих машинных частей и кто их проводил.
wg-ipc-service-list-title = [bold]Журнал обслуживания[/bold]
wg-ipc-service-list-empty = За эту смену ремонтов не было.
wg-ipc-service-entry = { $time } { $what }, мастер: { $by }
wg-ipc-service-entry-self = сам владелец
wg-ipc-service-entry-mended = Починено: { $subject }
wg-ipc-service-entry-treated = Применено: { $subject }
wg-ipc-service-entry-refitted = Поставлено на место: { $subject }
wg-ipc-service-entry-installed = Установлено: { $subject }
wg-ipc-service-entry-service = Полное обслуживание

# Полное обслуживание и бирка после него.
wg-ipc-service-verb = Провести полное обслуживание
wg-ipc-service-verb-desc = Предложить проверить все машинные части. Занимает 90 секунд, требует 5 кабеля и немного сварочного топлива. Остаётся бирка с вашим именем.
wg-ipc-service-alert-name = Полное обслуживание
wg-ipc-service-alert-desc = Механик предлагает вам полное обслуживание. Нажмите, чтобы согласиться, и стойте 90 секунд на месте с открытым корпусом, а если тело из плоти, то с открытым лицом. С биркой шасси при разгоне греется медленнее, а тело из плоти может чаще снимать показания.

wg-ipc-service-offer-user = Вы предлагаете полное обслуживание: { THE($target) }.
wg-ipc-service-offer-target = { CAPITALIZE(THE($user)) } предлагает вам полное обслуживание. Нажмите на значок, чтобы согласиться.
wg-ipc-service-asked = { CAPITALIZE(THE($target)) } уже получает предложение.
wg-ipc-service-start = { CAPITALIZE(THE($user)) } начинает обслуживание. Стойте на месте.
wg-ipc-service-done-user = Обслуживание закончено, вы оставляете свою бирку: { THE($target) }.
wg-ipc-service-done-target = Обслуживание закончено. Пока бирка свежая, разгон греет вас медленнее.
wg-ipc-service-done-visor = Обслуживание закончено. Пока бирка свежая, между показаниями нужно ждать вдвое меньше.

wg-ipc-service-refuse-self = Это должен сделать кто-то другой.
wg-ipc-service-refuse-closed = Корпус должен быть открыт.
wg-ipc-service-refuse-covered = Лицо должно быть открыто.
wg-ipc-service-refuse-tool = Нужен мультитул в руке.
wg-ipc-service-refuse-far = Слишком далеко.
wg-ipc-service-refuse-supplies = Нужно { $cable } кабеля и сварка, в которой { $fuel } топлива.

wg-ipc-service-tag-examine = На груди бирка обслуживания: [color=#8fd694]{ $by }, { $time }[/color]. Действует ещё около { $minutes } мин.
wg-ipc-service-tag-lost = Удар сбивает бирку обслуживания с вашей груди!

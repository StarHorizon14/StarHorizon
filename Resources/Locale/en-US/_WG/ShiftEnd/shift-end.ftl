## Admin command

cmd-wg_shiftend-desc = Calls an emergency shift end: starts the round-end countdown and gives every player a panel to cash out from anywhere.
cmd-wg_shiftend-help = Usage: wg_shiftend <minutes 1-59> | cancel | status
cmd-wg_shiftend-hint = <minutes> | cancel | status

wg-shift-end-started = Shift end called. The round ends in { $minutes } minutes.
wg-shift-end-cancelled = Shift end called off.
wg-shift-end-status-off = No shift end is called.
wg-shift-end-status-on = A shift end is called. The round ends in about { $minutes } minutes.
wg-shift-end-status-no-countdown = A shift end is called, but the round-end countdown was recalled.
wg-shift-end-error-not-in-round = A shift end can only be called during a round.
wg-shift-end-error-active = A shift end is already called.
wg-shift-end-error-not-active = No shift end is called.
wg-shift-end-error-minutes = Give the countdown in whole minutes, from 1 to 59.

## Admin window

wg-shift-end-admin-button = Shift End
wg-shift-end-admin-title = Emergency shift end
wg-shift-end-admin-help = Starts the round-end countdown and gives every player a panel to sell their ship, bank their cash and go to cryo. Let the countdown run out rather than restarting the round.
wg-shift-end-admin-minutes = Minutes until the round ends
wg-shift-end-admin-start = Call shift end
wg-shift-end-admin-cancel = Call it off

## Announcements

wg-shift-end-announcement = The shift is ending early. The round ends in { $time } { $units }. Use the shift-end panel to sell your ship and bank your cash.
wg-shift-end-announcement-sender = Sector Command
wg-shift-end-cancelled-announcement = The early shift end has been called off.

## Player panel

ent-WGActionShiftEndPanel = Shift-end panel
    .desc = The shift is ending early. Sell your ship and bank your cash from anywhere.

wg-shift-end-title = Shift end
wg-shift-end-intro-early = The shift is ending early.
wg-shift-end-intro-lost = Anything you don't sell or bank is lost when the round ends.
wg-shift-end-countdown = The round ends in { $time }
wg-shift-end-countdown-off = The round-end countdown was recalled.

wg-shift-end-section-ship = Ship
wg-shift-end-no-ship = No ship deed on your ID.
wg-shift-end-ship-quote = { $ship }: the shipyard pays { $amount } into your bank.
wg-shift-end-ship-voucher = { $ship }: given on a voucher, so it goes back for nothing.
wg-shift-end-sell-ship = Sell ship (everyone aboard goes to the station)

wg-shift-end-section-bank = Bank
wg-shift-end-balance = Bank: { $bank }
wg-shift-end-no-bank = No bank account.
wg-shift-end-cash-held = Credits in your hands and pockets: { $amount }
wg-shift-end-deposit = Deposit the credits you carry
wg-shift-end-amount = Amount
wg-shift-end-withdraw = Withdraw

wg-shift-end-section-leave = Leave
wg-shift-end-cryo-note = Whatever you carry stays behind, so sell and bank first.
wg-shift-end-cryo = Go to cryo now

## Results

wg-shift-end-no-shipyard = The station's shipyard can't take ships right now.
wg-shift-end-ship-refused = The shipyard turned the sale down.
wg-shift-end-ship-sold = Ship sold. Everyone aboard was moved to the station.
wg-shift-end-no-cash = You aren't carrying any credits.
wg-shift-end-cryo-not-alive = Only the living can go to cryo.
wg-shift-end-cryo-passenger = Put { $name } down first.
wg-shift-end-cryo-no-pod = No cryo pod is free.
wg-shift-end-contract-reason = the shift is ending early.

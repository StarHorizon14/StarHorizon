"""Runs the _WG tests one method at a time and keeps WOLFGATE_PORT_TESTS.md up to date.

    python Tools/wolfgate_tests/onebyone.py [--list] [--rerun-failed] [Module ...]

Build Content.IntegrationTests (Debug) first. The table is the only record of results: it lists every test, a run
fills in the ones without a result, and new tests appear in it on their own. Run again to carry on.
--rerun-failed forgets the failed results of the picked modules, so they run again after a fix.
To run one test again, set its row back to ⬜.
"""
import os, re, subprocess, sys, time

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE)).replace('\\', '/')
LOG = os.path.join(HERE, 'results', 'last.log')
MD = ROOT + '/WOLFGATE_PORT_TESTS.md'
DLL = ROOT + '/bin/Content.IntegrationTests/Content.IntegrationTests.dll'

ORDER = ['NpcCrew', 'NpcVehicleCrew', 'NpcIntents', 'NpcNav', 'NpcDialogue', 'NpcFacing', 'CrewBarks',
         'Cleaning', 'Cowardice', 'HullBond', 'BattleLoad', 'Hailing', 'Traders', 'ShipCommand',
         'BoardingAction', 'Encounters', 'AiCamp', 'PlanetControl']
AI = set(ORDER)


def compiled(text):
    """The source without the parts left out of the build (#if WG_PORT_<MODULE>): no symbol of that kind is defined."""
    kept, stack = [], []
    for line in text.split('\n'):
        word = line.strip()
        if word.startswith('#if'):
            stack.append(word[3:].strip().startswith('WG_PORT_'))
        elif word.startswith('#else') and stack and stack[-1] is not False:
            stack[-1] = 'else'
        elif word.startswith('#endif') and stack:
            stack.pop()
        if True not in stack:
            kept.append(line)
    return '\n'.join(kept)


def collect():
    base = ROOT + '/Content.IntegrationTests/Tests/_WG'
    mods = {}
    pattern = re.compile(r'^[ \t]*\[(?:Test|TestCase|TestCaseSource)\b.*?\][ \t]*(?:\r?\n[ \t]*(?:\[[^\n]*\]|//[^\n]*))*'
                         r'\r?\n[ \t]*public (?:async )?[\w<>]+ (\w+)\(', re.M)
    for folder, _, files in os.walk(base):
        for name in sorted(files):
            if not name.endswith('.cs'):
                continue
            text = compiled(open(os.path.join(folder, name), encoding='utf-8-sig').read())
            space = re.search(r'^namespace ([\w.]+)', text, re.M)
            if not space:
                continue
            classes = [(m.start(), m[1]) for m in re.finditer(r'^public[^\n]*?\bclass (\w+Tests?)\b', text, re.M)]
            relative = os.path.relpath(folder, base).replace('\\', '/')
            module = 'Общие' if relative == '.' else relative.split('/')[0]
            for match in pattern.finditer(text):
                before = [c for p, c in classes if p < match.start()]
                if not before:
                    continue
                full = f'{space[1]}.{before[-1]}.{match[1]}'
                tests = mods.setdefault(module, [])
                if full not in tests:
                    tests.append(full)
    # The crew role tests come first.
    if 'NpcCrew' in mods:
        roles = ('EveryCrewRoleIsCovered', 'RoleSpawnsAndFights', 'EngineerFuelsAndStarts')
        mods['NpcCrew'].sort(key=lambda t: 0 if t.rsplit('.', 1)[1].startswith(roles) else 1)
    keys = [m for m in ORDER if m in mods] + sorted(m for m in mods if m not in AI)
    return [(m, mods[m]) for m in keys]


def cell(text):
    return text.replace('|', '/').replace('\r', ' ').replace('\n', ' ').replace('<', '‹')


def short(test):
    return test.split('.Tests._WG.', 1)[-1].split('.', 1)[-1]


def read(mods):
    """The results already in the table. A later row of the same test wins."""
    if not os.path.exists(MD):
        return {}
    names = {(module, short(test)): test for module, tests in mods for test in tests}
    state, module = {}, None
    for line in open(MD, encoding='utf-8-sig').read().split('\n'):
        if line.startswith('## '):
            module = line[3:].strip()
            continue
        row = re.match(r'\| (✅|❌) \| ([^|]+) \| *(\d*) *\|(.*)\|\s*$', line)
        if row and (module, row[2].strip()) in names:
            state[names[module, row[2].strip()]] = {
                'ok': row[1] == '✅', 'seconds': int(row[3] or 0), 'error': row[4].strip()}
    return state


def write(mods, state):
    out = ['# Тесты порта Wolfgate', '',
           f'Обновлено: {time.strftime("%Y-%m-%d %H:%M")}. Все тесты `_WG` в одном файле, каждый запускается отдельно. '
           '✅ прошёл, ❌ упал, ⬜ ещё не запускался. Сначала идут тесты ИИ.', '',
           'Запуск из корня репозитория: собрать `dotnet build Content.IntegrationTests/Content.IntegrationTests.csproj '
           '-c Debug -p:WarningLevel=0`, затем `python -u Tools/wolfgate_tests/onebyone.py [Модуль ...]`. '
           'Без модулей идут все тесты без результата; `--rerun-failed` повторяет упавшие. На Linux нужна '
           '`libfreetype6`. Пока идёт прогон, проект не пересобирать.', '',
           '| Раздел | Всего | ✅ | ❌ | ⬜ |', '|---|---|---|---|---|']
    total = [0, 0, 0, 0]
    for module, tests in mods:
        done = [state[t] for t in tests if t in state]
        ok = sum(r['ok'] for r in done)
        row = [len(tests), ok, len(done) - ok, len(tests) - len(done)]
        total = [a + b for a, b in zip(total, row)]
        out.append(f'| {module}{" (ИИ)" if module in AI else ""} | ' + ' | '.join(map(str, row)) + ' |')
    out.append('| **Всего** | ' + ' | '.join(f'**{n}**' for n in total) + ' |')
    for module, tests in mods:
        out += ['', f'## {module}', '', '| | Тест | Время, с | Ошибка |', '|---|---|---|---|']
        for test in tests:
            r = state.get(test)
            if r is None:
                out.append(f'| ⬜ | {short(test)} | | |')
            else:
                out.append(f'| {"✅" if r["ok"] else "❌"} | {short(test)} | {r["seconds"] or ""} | {cell(r["error"])} |')
    with open(MD, 'w', encoding='utf-8', newline='\r\n') as f:
        f.write('\n'.join(out) + '\n')


def run(test, others):
    env = dict(os.environ, DOTNET_gcServer='0', DOTNET_CLI_UI_LANGUAGE='en')
    start = time.time()
    # "~" also takes in the cases of a parameterised test; a method whose name begins another's has to match exactly.
    exact = any(other != test and other.startswith(test) for other in others)
    command = ['dotnet', 'test', DLL, '--filter', f'FullyQualifiedName{"=" if exact else "~"}{test}',
               '--blame-hang-timeout', '10m', '--blame-hang-dump-type', 'none',
               '--logger', 'console;verbosity=normal', '--', 'NUnit.NumberOfTestWorkers=1']
    try:
        output = subprocess.run(command, cwd=ROOT, env=env, capture_output=True, timeout=1800).stdout.decode('utf-8', 'replace')
    except subprocess.TimeoutExpired:
        return {'ok': False, 'seconds': int(time.time() - start), 'error': 'не уложился в 30 минут'}
    open(LOG, 'w', encoding='utf-8').write(output)
    total = re.search(r'(?:Total tests|Всего тестов): (\d+)', output)
    failed = re.search(r'^\s+(?:Failed|Не пройдено): (\d+)', output, re.M)
    error = ''
    if not total or int(total[1]) == 0:
        error = 'тест не найден или не запустился'
    elif failed and int(failed[1]) > 0:
        message = re.search(r'(?:Error Message|Сообщение об ошибке):\s*\n(.*?)\n\s*(?:Stack Trace|Трассировка стека)', output, re.S)
        lines = [l.strip() for l in (message[1] if message else '').split('\n') if l.strip()]
        lines = [l for l in lines if not l.startswith('Multiple failures')]
        error = ' '.join(lines)[:220] or 'без сообщения'
        error = f'{failed[1]} из {total[1]}: {error}'
    elif 'Test Run Aborted' in output or 'Тестовый запуск прерван' in output:
        error = 'прогон прерван (зависание или падение процесса)'
    return {'ok': not error, 'seconds': int(time.time() - start), 'error': error}


def main():
    sys.stdout.reconfigure(encoding='utf-8')
    os.makedirs(os.path.dirname(LOG), exist_ok=True)
    only = [a for a in sys.argv[1:] if not a.startswith('-')]
    mods = collect()
    picked = [(m, t) for m, t in mods if not only or m in only]
    state = read(mods)
    # A test that could not be found is tried again.
    state = {t: r for t, r in state.items() if not r['error'].startswith('тест не найден')}
    if '--rerun-failed' in sys.argv:
        again = {t for _, tests in picked for t in tests}
        state = {t: r for t, r in state.items() if r['ok'] or t not in again}
    write(mods, state)
    if '--list' in sys.argv:
        print({m: len(t) for m, t in picked}, sum(len(t) for _, t in picked))
        return
    for module, tests in picked:
        for index, test in enumerate(tests, 1):
            if test in state:
                continue
            result = run(test, tests)
            # Read again: the table may have been edited or pulled while the test ran.
            state.update(read(mods))
            state[test] = result
            write(mods, state)
            if not result['ok']:
                print(f'FAIL {module} {index}/{len(tests)} {test.rsplit(".", 1)[1]}: {result["error"][:200]}', flush=True)
            elif index % 10 == 0:
                done = [state[t] for t in tests if t in state]
                print(f'PROGRESS {module} {index}/{len(tests)}, упало {sum(not r["ok"] for r in done)}', flush=True)
        done = [state[t] for t in tests if t in state]
        print(f'DONE {module}: прошло {sum(r["ok"] for r in done)} из {len(tests)}', flush=True)
    print('FINISHED', flush=True)


main()

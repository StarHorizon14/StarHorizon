import copy
import logging
import os
import re

from fluent.syntax import ast, FluentSerializer

from inheritance import EntityInheritance
from localeindex import LocaleFile, LocaleIndex
from project import Project


# Работа с отдельными полями сообщения: значением (None) и атрибутами (desc, suffix, ...)
class MessageFields:
    serializer = FluentSerializer()

    @staticmethod
    def get_names(message: ast.Message):
        return ([None] if message.value else []) + [attribute.id.name for attribute in message.attributes]

    @staticmethod
    def get_pattern(message: ast.Message, name):
        if name is None:
            return message.value

        return next((attribute.value for attribute in message.attributes if attribute.id.name == name), None)

    @staticmethod
    def set_pattern(message: ast.Message, name, pattern):
        pattern = copy.deepcopy(pattern)

        if name is None:
            message.value = pattern
            return

        attribute = next((attribute for attribute in message.attributes if attribute.id.name == name), None)

        if attribute:
            attribute.value = pattern
        else:
            message.attributes.append(ast.Attribute(ast.Identifier(name), pattern))

    @classmethod
    def get_text(cls, message, name):
        pattern = cls.get_pattern(message, name)

        return cls.serializer.serialize_entry(ast.Message(ast.Identifier('key'), pattern)) if pattern else None

    @classmethod
    def is_translated(cls, message, name = None, whole = False):
        names = cls.get_names(message) if whole else [name]

        return any(re.search('[а-яёА-ЯЁ]', cls.get_text(message, n) or '') for n in names)

    # Поле состоит только из ссылки на другое сообщение или пустой строки
    @classmethod
    def is_reference(cls, message, name):
        pattern = cls.get_pattern(message, name)

        return pattern is not None and all(
            isinstance(e, ast.Placeable) and (isinstance(e.expression, ast.StringLiteral) or cls.get_reference(e.expression))
            for e in pattern.elements
        )

    # Возвращает (ключ, атрибут) для ссылки на сообщение, иначе None
    @staticmethod
    def get_reference(expression):
        if not isinstance(expression, ast.MessageReference):
            return None

        return expression.id.name, expression.attribute.name if expression.attribute else None


class KeyFinder:
    def __init__(self, project: Project):
        self.en = LocaleIndex(project, project.en_locale_dir_path)
        self.ru = LocaleIndex(project, project.ru_locale_dir_path)
        self.en_files_by_key = self.en.get_files_by_key()
        self.ru_files_by_key = self.ru.get_files_by_key()

    def execute(self):
        for en_file in self.en.files:
            self.process_file(en_file)

        self.remove_invalid_entities()
        self.fix_empty_references()
        self.log_not_exist_en_keys()
        self.ru.save()
        self.remove_the_function()

    def process_file(self, en_file: LocaleFile):
        relative_path = self.en.get_relative_path(en_file.full_path)
        ru_file = self.ru.get_file(relative_path)
        is_new_file = ru_file is None

        if is_new_file:
            ru_file = LocaleFile(en_file.full_path.replace('en-US', 'ru-RU'), en_file.is_generated)

        for idx, entry in enumerate(en_file.resource.body):
            if isinstance(entry, ast.Message):
                self.process_message(idx, entry, en_file, ru_file)

        if is_new_file and ru_file.get_messages():
            # Порядок и комментарии как в английском файле
            body = [ru_file.find(e.id.name) if isinstance(e, ast.Message) else copy.deepcopy(e) for e in en_file.resource.body]
            ru_file.resource.body = [e for e in body if e]
            self.ru.files.append(ru_file)
            self.ru.files_by_path[relative_path] = ru_file
            logging.info(f'Создан файл русской локали {ru_file.full_path}')

    def process_message(self, idx, en_message, en_file: LocaleFile, ru_file: LocaleFile):
        key = en_message.id.name

        # Этот же ключ есть в другом английском файле, поэтому непонятно, какое место верное
        if len(self.en_files_by_key[key]) > 1:
            logging.warning(f'Ключ "{key}" повторяется в английской локали: {", ".join(f.full_path for f in self.en_files_by_key[key])}')
            return

        others = [f for f in self.ru_files_by_key.get(key, []) if f is not ru_file]
        manual_others = [f for f in others if not f.is_generated]

        if manual_others:
            self.keep_manual_translation(key, en_message, ru_file, others, manual_others)
            return

        # Прототип переехал: перевод переносится на новое место
        for other_file in others:
            other_message = other_file.find(key)
            ru_message = ru_file.find(key)

            if ru_message:
                self.merge_translation(ru_message, other_message, en_message)
            else:
                ru_file.insert(idx, other_message)

            ru_file.is_changed = True
            other_file.remove(key)
            logging.info(f'Перенесён ключ: {key}, {other_file.full_path} → {ru_file.full_path}')

        ru_message = ru_file.find(key)

        if not ru_message:
            ru_file.insert(idx, copy.deepcopy(en_message))
            logging.info(f'Добавлен ключ: {key} → {ru_file.full_path}')
            return

        for name in MessageFields.get_names(en_message):
            if name is not None and MessageFields.get_pattern(ru_message, name) is None:
                MessageFields.set_pattern(ru_message, name, MessageFields.get_pattern(en_message, name))
                ru_file.is_changed = True
                logging.info(f'Добавлен атрибут: {key}.{name} → {ru_file.full_path}')

    # Перевод, написанный вручную в другом файле, остаётся на месте, а созданные скриптом копии удаляются
    def keep_manual_translation(self, key, en_message, ru_file, others, manual_others):
        manual_message = manual_others[0].find(key)

        for copy_file in [ru_file] + [f for f in others if f.is_generated]:
            message = copy_file.find(key)

            if not message:
                continue

            if MessageFields.is_translated(message, whole=True):
                # В написанном вручную файле оба перевода разные: решать должен человек
                if not copy_file.is_generated:
                    logging.warning(f'Ключ "{key}" переведён дважды: {copy_file.full_path} и {manual_others[0].full_path}')
                    continue

                if not MessageFields.is_translated(manual_message, whole=True):
                    self.merge_translation(manual_message, message, en_message)
                    manual_others[0].is_changed = True

            copy_file.remove(key)
            logging.info(f'Удалён дубль: {key} из {copy_file.full_path}, перевод в {manual_others[0].full_path}')

    # Берёт перевод из source, если в target его ещё нет
    def merge_translation(self, target, source, en_message):
        for name in MessageFields.get_names(source):
            text = MessageFields.get_text(target, name)
            is_copy = text is None or text == MessageFields.get_text(en_message, name)

            if is_copy or not MessageFields.is_translated(target, name):
                # Ссылка на переведённого родителя лучше английского текста
                is_useful_reference = is_copy and MessageFields.is_reference(source, name) and not MessageFields.is_reference(target, name)

                if not MessageFields.is_translated(source, name) and not is_useful_reference:
                    continue

                MessageFields.set_pattern(target, name, MessageFields.get_pattern(source, name))

    # Записи с кириллицей в ID не читаются ни скриптом, ни движком
    def remove_invalid_entities(self):
        for ru_file in self.ru.files:
            if not ru_file.is_generated:
                continue

            for entry in list(ru_file.resource.body):
                if not isinstance(entry, ast.Junk):
                    continue

                match = re.match(r'ent-([^\s=]+)\s*=', entry.content)

                if match and not EntityInheritance.is_valid_id(match.group(1)):
                    ru_file.resource.body.remove(entry)
                    ru_file.is_changed = True
                    logging.warning(f'Удалена запись с недопустимым ID: {match.group(1)} из {ru_file.full_path}')
                else:
                    logging.warning(f'Ошибка синтаксиса в {ru_file.full_path}: {entry.content.strip().splitlines()[0]}')

    # Если ссылка ведёт на родителя без имени, а в английской локали имя есть, ссылка берётся оттуда
    def fix_empty_references(self):
        en_messages = {m.id.name: m for f in self.en.files for m in f.get_messages()}
        ru_messages = {m.id.name: m for f in self.ru.files for m in f.get_messages()}
        fixes = []

        for ru_file in self.ru.files:
            if not ru_file.is_generated:
                continue

            for ru_message in ru_file.get_messages():
                key = ru_message.id.name
                en_message = en_messages.get(key)

                if not en_message or not key.startswith('ent-'):
                    continue

                for name in (None, 'desc'):
                    if (MessageFields.is_reference(ru_message, name)
                            and MessageFields.get_pattern(en_message, name)
                            and self.is_empty(ru_messages, key, name)
                            and not self.is_empty(en_messages, key, name)):
                        fixes.append((ru_file, ru_message, en_message, name))

        for ru_file, ru_message, en_message, name in fixes:
            if MessageFields.get_text(ru_message, name) == MessageFields.get_text(en_message, name):
                continue

            MessageFields.set_pattern(ru_message, name, MessageFields.get_pattern(en_message, name))
            ru_file.is_changed = True
            logging.info(f'Исправлена пустая ссылка: {ru_message.id.name}{"." + name if name else ""} → {ru_file.full_path}')

    def is_empty(self, messages, key, name, visited = ()):
        if (key, name) in visited or key not in messages:
            return True

        pattern = MessageFields.get_pattern(messages[key], name)

        if not pattern:
            return True

        for element in pattern.elements:
            if isinstance(element, ast.TextElement):
                if element.value.strip():
                    return False
                continue

            expression = element.expression
            reference = MessageFields.get_reference(expression)

            if isinstance(expression, ast.StringLiteral):
                if expression.value.strip():
                    return False
            elif reference:
                if not self.is_empty(messages, *reference, visited + ((key, name),)):
                    return False
            else:
                return False

        return True

    # В русском нет артиклей, а THE() подставляет английский "the".
    # { THE($x) } → { $x }, CAPITALIZE(THE($x)) → CAPITALIZE($x).
    # Правится текст файла, а не AST, чтобы не менять форматирование написанных вручную файлов
    THE_PATTERN = re.compile(r'\bTHE\(\s*(\$[A-Za-z][\w-]*)\s*\)')

    def remove_the_function(self):
        changed_files = 0
        replaced = 0

        for ru_file in self.ru.files:
            if not os.path.isfile(ru_file.full_path):
                continue

            with open(ru_file.full_path, 'r', encoding='utf8', newline='') as file:
                data = file.read()

            new_data, count = self.THE_PATTERN.subn(r'\1', data)

            if not count:
                continue

            with open(ru_file.full_path, 'w', encoding='utf8', newline='') as file:
                file.write(new_data)

            changed_files += 1
            replaced += count
            logging.info(f'Убрано THE(): {count} → {ru_file.full_path}')

        if replaced:
            logging.info(f'Всего убрано THE(): {replaced} в файлах: {changed_files}')

    def log_not_exist_en_keys(self):
        without_prototype = 0

        for ru_file in self.ru.files:
            en_file = self.en.get_file(self.ru.get_relative_path(ru_file.full_path))
            unknown_keys = [key for key in ru_file.get_keys() if key not in self.en_files_by_key]

            if ru_file.is_generated:
                without_prototype += len([key for key in unknown_keys if key.startswith('ent-')])
                unknown_keys = [key for key in unknown_keys if not key.startswith('ent-')]

            if not unknown_keys:
                continue

            if en_file:
                for key in unknown_keys:
                    logging.warning(f'Ключ "{key}" не найден в {en_file.full_path}')
            elif not any(part in ru_file.full_path.lower() for part in ['robust-toolbox', 'corvax', '_horizon']):
                logging.warning(f'Нет английского аналога: {ru_file.full_path} (ключей: {len(unknown_keys)})')

        if without_prototype:
            logging.warning(f'Ключей сущностей без прототипа: {without_prototype}. Скрипт их не удаляет')


######################################## Var definitions ###############################################################

if __name__ == '__main__':
    logging.basicConfig(level = logging.INFO)

    print('Проверка актуальности файлов и ключей ...')
    KeyFinder(Project()).execute()

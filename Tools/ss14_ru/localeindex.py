import os
import typing

from fluent.syntax import ast, FluentParser, FluentSerializer

from file import FluentFile


# Файл локали в разобранном виде. Сохраняется, только если был изменён
class LocaleFile(FluentFile):
    def __init__(self, full_path, is_generated):
        super().__init__(full_path)
        self.is_generated = is_generated
        self.is_changed = False
        self.resource: ast.Resource = self.read_parsed_data() if os.path.isfile(full_path) else ast.Resource([])

    def get_messages(self) -> typing.List[ast.Message]:
        return [entry for entry in self.resource.body if isinstance(entry, ast.Message)]

    def get_keys(self):
        return [message.id.name for message in self.get_messages()]

    def find(self, key):
        return next((message for message in self.get_messages() if message.id.name == key), None)

    def insert(self, index, message):
        self.resource.body.insert(min(index, len(self.resource.body)), message)
        self.is_changed = True

    def remove(self, key):
        self.resource.body = [e for e in self.resource.body if not (isinstance(e, ast.Message) and e.id.name == key)]
        self.is_changed = True

    def save(self):
        if not self.is_changed:
            return

        self.is_changed = False

        # В файле остались только комментарии или ничего: он больше не нужен
        if not any(not isinstance(entry, ast.BaseComment) for entry in self.resource.body):
            if os.path.isfile(self.full_path):
                os.remove(self.full_path)
            return

        self.save_data(FluentSerializer(with_junk=True).serialize(self.resource))


# Все файлы одной локали и поиск по ключам
class LocaleIndex:
    def __init__(self, project, locale_dir_path):
        self.project = project
        self.locale_dir_path = locale_dir_path
        self.files: typing.List[LocaleFile] = []
        self.files_by_path = {}

        for file_path in sorted(project.get_files_paths_by_dir(locale_dir_path, 'ftl')):
            self.add_file(file_path)

    # Windows не различает регистр в путях, поэтому _DV и _dv считаются одной папкой
    @staticmethod
    def normalize(path):
        return os.path.abspath(path).replace('\\', '/').lower()

    def get_relative_path(self, file_path):
        return os.path.relpath(file_path, self.locale_dir_path).replace('\\', '/').lower()

    def add_file(self, file_path) -> LocaleFile:
        locale_file = LocaleFile(file_path, self.project.is_generated_locale_path(file_path))
        self.files.append(locale_file)
        self.files_by_path[self.get_relative_path(file_path)] = locale_file

        return locale_file

    def get_file(self, relative_path) -> typing.Optional[LocaleFile]:
        return self.files_by_path.get(relative_path)

    def get_files_by_key(self) -> typing.Dict[str, typing.List[LocaleFile]]:
        result = {}

        for locale_file in self.files:
            for key in dict.fromkeys(locale_file.get_keys()):
                result.setdefault(key, []).append(locale_file)

        return result

    def get_manual_keys(self):
        return {key for locale_file in self.files if not locale_file.is_generated for key in locale_file.get_keys()}

    def save(self):
        for locale_file in self.files:
            locale_file.save()

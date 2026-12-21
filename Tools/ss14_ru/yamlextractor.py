import os

from file import YAMLFile, FluentFile
from fluentast import FluentSerializedMessage, FluentAstAttributeFactory
from fluentformatter import FluentFormatter
from inheritance import EntityInheritance
from localeindex import LocaleIndex
from project import Project
import logging

######################################### Class defifitions ############################################################
class YAMLExtractor:
    def __init__(self, yaml_files):
        self.yaml_files = yaml_files

    def execute(self):
        elements_by_file = []

        for yaml_file in self.yaml_files:
            yaml_elements = yaml_file.get_elements(yaml_file.parse_data(yaml_file.read_data()))

            if len(yaml_elements):
                elements_by_file.append((yaml_file, yaml_elements))

        # Наследование вычисляется по всем прототипам сразу, т.к. родители лежат в разных файлах
        EntityInheritance([el for _, elements in elements_by_file for el in elements]).apply()

        en_index = LocaleIndex(project, project.en_locale_dir_path)
        manual_keys = en_index.get_manual_keys()
        actual_keys = {}

        for yaml_file, yaml_elements in elements_by_file:
            relative_parent_dir = yaml_file.get_relative_parent_dir(project.prototypes_dir_path).lower()
            en_fluent_file_path = os.path.join(project.en_locale_prototypes_dir_path, relative_parent_dir, f'{yaml_file.get_name()}.ftl')
            elements_to_write = []

            for element in yaml_elements:
                if not EntityInheritance.is_valid_id(element.id):
                    logging.warning(f'Недопустимые символы в ID (возможно, кириллица), локаль не создана: {element.id} в {yaml_file.full_path}')
                    continue

                key = FluentSerializedMessage.get_key(element.id)

                # Ключ уже описан вручную вне ss14-ru, второй раз его создавать нельзя
                if key in manual_keys:
                    actual_keys[key] = None
                    continue

                actual_keys[key] = en_fluent_file_path
                elements_to_write.append(element)

            fluent_file_serialized = self.get_serialized_fluent_from_yaml_elements(elements_to_write)

            if not fluent_file_serialized:
                continue

            self.create_en_fluent_file(en_fluent_file_path, formatter.format_serialized_file_data(fluent_file_serialized))

        self.remove_outdated_en_keys(en_index, actual_keys)

    def get_serialized_fluent_from_yaml_elements(self, yaml_elements):
        fluent_serialized_messages = list(
                map(lambda el: FluentSerializedMessage.from_yaml_element(el.id, el.name, FluentAstAttributeFactory.from_yaml_element(el), el.parent_id, desc_parent_id=el.desc_parent_id), yaml_elements)
            )
        fluent_exist_serialized_messages = list(filter(lambda m: m, fluent_serialized_messages))

        if not len(fluent_exist_serialized_messages):
            return None

        return '\n'.join(fluent_exist_serialized_messages)

    # Русские файлы создаёт keyfinder: ему видно, нет ли уже перевода в другом месте
    def create_en_fluent_file(self, en_fluent_file_path, file_data):
        en_fluent_file = FluentFile(en_fluent_file_path)
        en_fluent_file.save_data(file_data)
        logging.info(f'Актуализирован файл английской локали {en_fluent_file.full_path}')

    # Удаляет ключи, оставшиеся на старом месте после переноса прототипа.
    # Ключи, для которых прототипа больше нет, не трогает
    def remove_outdated_en_keys(self, en_index, actual_keys):
        written_files = {LocaleIndex.normalize(path) for path in actual_keys.values() if path}

        for locale_file in en_index.files:
            # Файлы, записанные в этом запуске, уже актуальны
            if not locale_file.is_generated or LocaleIndex.normalize(locale_file.full_path) in written_files:
                continue

            for key in locale_file.get_keys():
                if key in actual_keys:
                    locale_file.remove(key)
                    logging.info(f'Удалён устаревший ключ: {key} → {locale_file.full_path}')

            locale_file.save()



######################################## Var definitions ###############################################################

logging.basicConfig(level = logging.INFO)
project = Project()
formatter = FluentFormatter()

yaml_files_paths = project.get_files_paths_by_dir(project.prototypes_dir_path, 'yml')
yaml_files = list(map(lambda yaml_file_path: YAMLFile(yaml_file_path), yaml_files_paths))

########################################################################################################################

logging.info(f'Поиск yaml-файлов ...')
YAMLExtractor(yaml_files).execute()

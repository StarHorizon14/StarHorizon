import re


# Определяет, от какого родителя сущность получает имя и описание.
# Порядок как в движке: сначала первый родитель со всеми его предками, затем второй и т.д.
class EntityInheritance:
    def __init__(self, entities):
        self.entities = {entity.id: entity for entity in entities}
        self.cache = {}

    # Fluent допускает в ключах только латиницу, цифры, "_" и "-"
    @staticmethod
    def is_valid_id(entity_id):
        return re.fullmatch(r'[A-Za-z0-9_-]+', entity_id) is not None

    def get_value(self, entity_id, field):
        key = (entity_id, field)

        if key in self.cache:
            return self.cache[key]

        # Защита от циклического наследования
        self.cache[key] = None
        entity = self.entities.get(entity_id)
        value = None

        if entity:
            value = getattr(entity, field)
            if not value:
                value = next((v for v in (self.get_value(p, field) for p in entity.parents) if v), None)

        self.cache[key] = value
        return value

    def resolve(self, entity):
        for field, parent_field in (('name', 'parent_id'), ('description', 'desc_parent_id')):
            parents = [p for p in entity.parents if self.is_valid_id(p)]
            source = next((p for p in entity.parents if self.get_value(p, field)), None)

            if source and not self.is_valid_id(source) and not getattr(entity, field):
                # На такого родителя нельзя сослаться, поэтому подставляется сам текст
                yield field, self.get_value(source, field)
                source = None

            yield parent_field, source if source in parents else (parents[0] if parents else None)

    def apply(self):
        # Сначала всё вычисляется, потом записывается, чтобы изменения не влияли на расчёт
        resolved = [(entity, list(self.resolve(entity))) for entity in self.entities.values()]

        for entity, values in resolved:
            for field, value in values:
                setattr(entity, field, value)

class YAMLEntity:
    def __init__(self, id, name, description, suffix, parent_id = None, desc_parent_id = None):
        self.id = id
        self.name = name
        self.description = description
        self.suffix = suffix
        self.parent_id = parent_id
        # Родитель, от которого наследуется описание. Может отличаться от родителя, дающего имя
        self.desc_parent_id = desc_parent_id

    @property
    def parents(self):
        if not self.parent_id:
            return []

        return self.parent_id if isinstance(self.parent_id, list) else [self.parent_id]


class YAMLElements:
    def __init__(self, items):
        self.elements = list(map(lambda i: self.create_element(i), items))

    def create_element(self, item):
        if not 'id' in item:
            return None

        if item['type'] == 'entity':
            entity = YAMLEntity(item['id'], item['name'] if 'name' in item else None,
                                item['description'] if 'description' in item else None,
                                item['suffix'] if 'suffix' in item else None,
                                item['parent'] if 'parent' in item else None
                                )
            return entity
        else:
            return None

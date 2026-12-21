# Гражданская техника: проблесковые маячки.
cmu-emergency-lights-mode =
    { $mode ->
        [1] Вы включаете проблесковые маячки. (Медленно)
        [2] Вы ускоряете проблесковые маячки. (Средне)
        [3] Вы ускоряете проблесковые маячки. (Быстро)
       *[other] Вы выключаете проблесковые маячки.
    }
# Названия сущностей.
ent-CMUActionVehicleEmergencyLights = Переключить проблесковые маячки
    .desc = Переключает красно-синие проблесковые маячки техники между режимами: выкл., медленно, средне и быстро.
ent-CMUEmergencyLightbarBase = проблесковая балка
    .desc = Красно-синяя проблесковая балка.
ent-CMUEmergencyLightbarSlow = { ent-CMUEmergencyLightbarBase }
    .desc = { ent-CMUEmergencyLightbarBase.desc }
ent-CMUEmergencyLightbarMedium = { ent-CMUEmergencyLightbarBase }
    .desc = { ent-CMUEmergencyLightbarBase.desc }
ent-CMUEmergencyLightbarFast = { ent-CMUEmergencyLightbarBase }
    .desc = { ent-CMUEmergencyLightbarBase.desc }

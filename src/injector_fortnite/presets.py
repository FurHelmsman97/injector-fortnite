"""Named sample presets. Values are examples for the write-up."""

PRESETS = {
    'Loot ESP': 'Fortnite entry called Loot ESP.',
    'ESP': 'Preset ESP on the Fortnite page.',
    'No Recoil 9nw': 'Preset No Recoil 9nw on the Fortnite page.',
}


def names():
    return list(PRESETS)


def get(name):
    return PRESETS[name]
# j386-f0d4

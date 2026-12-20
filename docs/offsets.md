# Palworld Offsets — how to dump your own

`palworld-memory-tweaks` does not ship offsets. Palworld patches break them
every few weeks, so you need to re-dump after each update.

## Recommended flow

1. Launch Palworld, sit in the main menu.
2. Run the bundled `scripts/dump-offsets.ps1` (attaches, walks the UWorld
   chain, prints candidate pointers).
3. Verify the entity count matches the number of pals + players in the
   current lobby.
4. Paste the resulting values into `config/offsets.json`.

## Fields

| Field            | Notes                                              |
|------------------|----------------------------------------------------|
| `UWorld`         | usually the first pointer in the GWorld slot       |
| `PersistentLevel`| UWorld + 0x30 on current builds                    |
| `EntityList`     | ULevel → Actors array                              |
| `EntityCount`    | 4-byte int right before the array                  |
| `RecoilPitch/Yaw`| floats; used by aimbot to snap the camera          |

Do not commit your `offsets.json` — it is gitignored on purpose.
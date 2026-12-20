# Changelog

## 1.1.3

- Prioritize burning red flares and blue marine flares alongside burning torches, with separate reorderable entries in the Fire Starter editor.
- Select the Firestriker before wooden and cardboard matches by default.
- Apply the new priorities without ModSettings and migrate existing priority settings safely.

## 1.1.2

- Add an optional Exclude checkbox for fully read research books. It starts unchecked, and manual selection remains available when checked.

## 1.1.1

- Add green Fully Read and orange Unread / Partially Read labels to the Research Book entries in the Fuel editor.
- Add a reorderable category for unread and partially read research books. It is excluded from automatic selection by default, with manual selection still available.
- Use each book's actual reading progress to pick the correct category. Reset to Defaults restores the new exclusion.

## 1.1.0

- Add an optional Priority Editor with reorderable Fire Starter, Tinder, Fuel, and Accelerant lists and in-game access from Survival Options.
- Add Exclude controls for Birch Bark, Torch fuel, Accelerant, Gunpowder, and Lamp Oil. All five are excluded from automatic selection by default and remain available for manual use.
- Save changes on Confirm, discard drafts on Cancel, and preview the defaults before saving a reset.
- Apply confirmed priorities when a fire panel opens. Keep automatic selection available with built-in defaults when ModSettings is absent.

## 1.0.2

- Guard all four fire-starting material categories against missing lists, empty lists, and invalid indices.
- Preserve valid manual choices and reapply the existing priority rules when a selected item is no longer available.
- Reuse the native None option and leave truly empty carousels to the game.

## 1.0.1

- Apply the existing priorities through the shared fire-starting panel when it opens and rebuilds its material lists.
- Prefer the usable burning torch in the player's hands.
- Preserve available manual starter, tinder, fuel, and accelerant selections during panel refreshes.

## 1.0.0

- Select fire starters, tinder, and fuel by priority when the fire-starting screen opens.
- Use the game's sunlight and tinder requirements to choose usable defaults.
- Keep unread and partially read research books out of automatic fuel selection.
- Default accelerant to None and preserve manual selections when the open screen refreshes.
- Verified in Survival on The Long Dark 2.61 for Steam Windows with MelonLoader 0.7.2.

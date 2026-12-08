# Asset Store packs for RunakRC

The built-in primitive cars and cube buildings are **removed**. Cars and buildings now come from these packs.
(I cannot open the Asset Store from my environment, so I could not check what is inside each one - the
setup tool finds the prefabs for you instead of relying on names I guessed.)

## Packs (add each to "My Assets", then Package Manager > My Assets > Download > Import)
1. https://assetstore.unity.com/packages/3d/vehicles/land/arcade-free-racing-car-161085
2. https://assetstore.unity.com/packages/3d/vehicles/land/realistic-mobile-car-26-demo-305319
3. https://assetstore.unity.com/packages/package/101652
4. https://assetstore.unity.com/packages/package/209444
5. https://assetstore.unity.com/packages/package/88076
6. https://assetstore.unity.com/packages/3d/environments/urban/cartoon-city-free-low-poly-city-3d-models-pack-328170
7. https://assetstore.unity.com/packages/package/314521
8. https://assetstore.unity.com/packages/package/324778
9. https://assetstore.unity.com/packages/3d/vehicles/race-car-package-141690
10. https://assetstore.unity.com/packages/package/353008
11. https://assetstore.unity.com/packages/package/213704
12. https://assetstore.unity.com/packages/package/130064
13. https://assetstore.unity.com/packages/package/20359

Only you can add them (they need your Unity login), so I could not import them myself.

## Steps
1. Open the `unity/` project, import the packs above (if a pack asks to upgrade materials to your render pipeline, we use **Built-in**, so say no / keep Built-in).
2. Menu **RunakRC > Prepare Project**, then **RunakRC > Setup Imported Assets**.
   It scans every prefab you imported, picks 8 car-sized vehicle prefabs (ids `street, muscle, hyper, coupe, hatch, phantom, roadster, apex`)
   and up to 60 building prefabs, and wraps them into `Assets/Resources/Cars` and `Assets/Resources/Buildings`.
3. Press Play. If a car is the wrong model, drop the prefab you want into `Assets/Resources/Cars/<id>.prefab` yourself (it overrides the tool's pick).
4. Any pack that is not cars/buildings (roads, props, characters, audio) is imported but not used yet - tell me what is in them and I will wire them in.

## What the game does with imported models
- Scales each car to its length, drops it on the ground, tints materials whose name contains *body / paint / chassis*, and spins wheel objects found by name (*wheel / tire / rim*).
- Strips scripts, colliders, cameras, audio, lights and rigidbodies from imported prefabs (so RCC or demo scripts cannot fight our controller).
- Buildings are scaled to fit their lot; the city and race tracks get no buildings until Resources/Buildings has some.
- A car with no model shows as a plain grey box and logs a warning naming the missing id.

## Licence warning
Asset Store licences generally forbid publishing the source assets in a **public** repo. Keep this GitHub repo **private**
or add the imported pack folders to `.gitignore` (the CI build then cannot see them). Check each pack's licence for shipping in a published game.
Tell me which you prefer and I will set up the workflow for it.

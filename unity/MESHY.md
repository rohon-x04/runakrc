# Upgrading models with Meshy (meshy-dev/meshy-3d-agent)

The cloud session I work in cannot reach `api.meshy.ai` (blocked by the network allow-list) and the Meshy login needs your browser, so **the models are generated on your side**. This repo is prepared for it:

- `tools/meshy-prompts.json`: one entry per model the game loads (15 sport cars, 3 NPC cars, hero male/female, thug, civilian, katana, 6 rides) with a ready prompt, mobile polygon budget and the exact target path.
- Rides now load `Resources/Rides/<id>` when present (skate, bmx, bike, tank, heli, plane), otherwise the built-in shapes are used. `Setup Imported Assets` copies `Assets/Models/Rides` there.

## How to run it
1. Install the Meshy agent plugin in Claude Code (on a computer with Node 22.12+), and sign in when asked (browser approval, no key to paste in chat).
2. Open this repo in Claude Code and say:
   "Use the Meshy skill to go through unity/tools/meshy-prompts.json. For each item: text-to-3d preview, refine with textures, remesh to the item's polycount, download GLB to the target path. For items with rig=true use A-pose, rigging, and download the rigged character plus walking/running clips. Start with `apex` only, show me the preview, then continue."
3. In Unity: `RunakRC > Setup Imported Assets`, then play. Use TURN CAR 180 in the garage if a car faces backwards.

## Notes
- Generation costs Meshy credits; check your balance first. Do the cars you care about first (apex, hyper, coupe), then characters.
- Characters must be Humanoid-rigged; if the rigging step fails, upload the textured GLB to Mixamo instead.
- Check each result's licence terms on your Meshy plan before publishing the game.

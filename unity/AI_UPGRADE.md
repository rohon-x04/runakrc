# Upgrading RunakRC models with AI tools

Nothing here can run inside the cloud sandbox I (Claude) work in: these tools need a live Unity Editor on your computer, API keys, or a GPU. This file is the plan and the prompt to run it yourself.

| Tool | Use for RunakRC | Needs |
|---|---|---|
| Unity-MCP (IvanMurzak/Unity-MCP) | Lets an AI agent open this project in the Editor, compile, read Console errors, run Setup Imported Assets, take screenshots | Unity 2022.3 on a PC/Mac, MCP client (Claude Code/Cursor). Install: OpenUPM scoped registry `https://package.openupm.com`, scopes `com.ivanmurzak`, `extensions.unity`, package `com.ivanmurzak.unity.mcp` |
| GameFactory-3A (OpenDCAI/GameFactory-3A) | Generate cars/characters/props (Meshy, Hunyuan3D), rig and animate, then import to Unity | Meshy / Hunyuan3D keys or a GPU, a coding agent |
| Scenario skills (scenario-labs/skills) | Consistent anime characters, textures, props via Scenario MCP | Scenario account + key |
| Godot AI | Not useful: this project is Unity only | - |

## Steps
1. Open `unity/` in Unity 2022.3, add Unity-MCP (not added to `manifest.json` on purpose, so CI builds stay unchanged).
2. Run `RunakRC > Prepare Project`, then let the agent fix compile errors (the code was never compiled).
3. Generate assets, name them to match what the game loads:
   - Cars: `Assets/Models/Cars/<id>.glb|fbx` for the 15 drivable SPORT cars: coupe, muscle, roadster, hyper, apex, nova, specter, vortex, inferno, blaze, comet, titan, raptor, eclipse, phoenix (NPC-only traffic cars: street, hatch, phantom; the CC0 traffic vehicles also work)
   - Characters: `Assets/Models/Characters/male.fbx`, `female.fbx`, `hero_<name>.fbx`, `NPC/npc_*.fbx` (Humanoid-rigged)
   - Animations: `Assets/Models/Animations/*.fbx` (names containing idle, walk, run, jump, fall, slash, dash, swing, glide, climb, hit, punch)
   - Weapon: `Assets/Models/Weapons/katana.fbx`
4. Run `RunakRC > Setup Imported Assets`.
5. Check licences of every generated or downloaded asset and record them in `CREDITS.md`.

## Prompt to give your agent (with Unity-MCP connected)
"Open the RunakRC Unity project. Compile and fix all errors. Run RunakRC > Setup Imported Assets. For each car id in Core.cs generate a realistic car model (GameFactory-3A / Meshy), save it to Assets/Models/Cars/<id>.glb, set yaw if it faces the wrong way, enter Play Mode, screenshot the garage and the open world, and report what looks wrong."

## Real-vehicle GLBs with the Car Image plugin (best fit for "real-life cars")
The Car Image plugin (skill `car-3d`) makes a textured GLB of a real make/model/year in any paint colour, and is meant for game assets. The flow is: look the vehicle up (free), confirm the credit price (about 100 credits per model, free again for the same car and colour), create it, wait, download the GLB.
1. Connect the Car Image MCP server (it was not connected in the session I worked in, so I could not call it).
2. Pick one real car per slot, for example a real coupe for `coupe`, a real hypercar for `apex`, and so on; save each file as `Assets/Models/Cars/<id>.glb` (ids in the list above).
3. Run `RunakRC > Setup Imported Assets`.
4. Before publishing, read the plugin's licence terms (the `car-image-support` skill answers commercial-licence questions). Real brand cars in a public game may also need trademark clearance, so keep the original-design Meshy cars as a fallback.

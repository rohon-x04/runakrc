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

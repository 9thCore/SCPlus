## lib64

This directory contains the required assemblies (from the <b>Scenario Creator</b>) to build the x64 build of the mod, <b>which must be sourced externally</b>.

In no particular order:  
- `BepInEx.dll`
- `Assembly-CSharp_publicized.dll` (*)
- `UnityEngine.CoreModule.dll`
- `UnityEngine.dll`
- `UnityEngine.PhysicsModule.dll`

(*) This assembly **cannot** be found natively. It has to be generated from the game's assemblies through the [BepInEx-Publicizer](https://github.com/elliotttate/Bepinex-Tools/releases/tag/1.0.1-Publicizer) tool. This is done such that accessing private fields and methods is as simple as accessing them directly, instead of going through reflection or Harmony's AccessTools.
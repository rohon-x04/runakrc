# Models

Drop `.glb` files here and list them in `manifest.json`. Anything missing falls back to the built-in procedural models.

```json
{
  "cars": { "0": "street-tuner.glb", "1": "muscle-gt.glb" },
  "buildings": ["building1.glb", "building2.glb"],
  "credits": ["\"Model name\" by Author (CC BY 4.0) - https://sketchfab.com/..."]
}
```

Car keys are the car index in the garage: 0 Street Tuner, 1 Muscle GT, 2 Hyper Concept, 3 Drift Coupe, 4 Rally Hatch, 5 Phantom GT, 6 Roadster S, 7 Apex Zero.
Cars are auto-rotated to face forward, scaled to the car length and put on the ground. Body paint changes apply to materials named like body/paint.
Only use models whose license allows it, and add the credit line for CC BY models.

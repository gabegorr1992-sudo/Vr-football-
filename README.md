# Gridiron VR

## Architecture (Assets/Gridiron)
Core (settings, game state, saves) · VR (rig, hands, body) · Football (ball, throwing, catching)
Field (field, stadium) · Players (models, animation) · AI (offense, defense)
Rules (clock, downs, scoring, penalties) · Modes (career, exhibition, practice)
UI · Audio · Editor · Art · Scenes
Folders are added when their system is built. Rules and AI must not depend on UI or VR.

## Stages
1 Architecture, 2 VR controller (this drop) -> 3 QB hands/body -> 4 football and throwing ->
5 field/stadium -> 6 offense -> 7 defense -> 8 AI -> 9 modes -> 10 career ->
11 locker room/training -> 12 models/animation -> 13 audio -> 14 optimization

## Assets you will need later
Rigged football player (humanoid rig, 2-3 body types), helmet/pads/uniform meshes,
rigged first-person arms and gloves, football model, mocap set (run, cut, throw, catch,
block, tackle), stadium kit, crowd, audio. Buy or license these; code cannot replace them.

## Setup
1. Install Unity Hub, then Unity 6 LTS with Android Build Support (SDK, NDK, OpenJDK).
2. New project: Universal 3D template.
3. Package Manager: install Input System and OpenXR Plugin. Accept the input restart.
4. Copy this Assets/Gridiron folder into your project's Assets folder.
5. File > Build Profiles: switch to Android.
6. Project Settings > XR Plug-in Management, Android tab: tick OpenXR.
   Under OpenXR: enable Meta Quest Support, add Oculus Touch Controller Profile.
   Run Project Validation and fix what it lists.
7. Player settings: Scripting Backend IL2CPP, Target Architectures ARM64.
8. Menu Gridiron > Build Milestone 1 Test Scene.
9. Headset in developer mode, connected by USB: add the scene to the build list, Build And Run.
   Build And Run produces the APK.

## Test (all must pass)
[ ] Head and both gloves track   [ ] Left stick moves where you look
[ ] Left stick click sprints     [ ] Right stick snap turns 30 degrees
[ ] Eye height feels right       [ ] No Console errors, steady frame rate
Seated mode: tick Seated on Player Rig, press B to recalibrate.

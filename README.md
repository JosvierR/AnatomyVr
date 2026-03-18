# Anatomy AR Tutor

A polished, production-quality mobile AR anatomy education app built in **Unity 2022 LTS** with **AR Foundation**. Students point their phone at a printed marker and see a 3D organ appear — with guided lessons, free exploration, and an interactive quiz.

---

## ✨ Features

| Feature | Description |
|---|---|
| **AR Marker Tracking** | AR Foundation image tracking — place a printed marker, organ appears anchored in real space |
| **Guided Lesson Mode** | Step-by-step walkthrough of organ anatomy with highlighted parts and explanations |
| **Free Exploration Mode** | Rotate the organ, tap parts to inspect them, floating info cards |
| **Quiz Mode** | Tap-to-identify quiz with score tracking and immediate feedback |
| **Session Results** | Summary of steps completed and quiz score with encouragement |
| **Modular Content System** | ScriptableObject-driven — add new organs without rewriting any code |
| **Premium UI/UX** | Glassmorphism cards, cyan accent, smooth fade/slide transitions |

---

## 🗂 Project Structure

```
Assets/
└── _Project/
    ├── Art/               # Icons, Images, Textures
    ├── Audio/             # Ambient, Narration, SFX (future)
    ├── Materials/         # Shared materials
    ├── Models/
    │   └── Heart/         # Heart 3D model + part GameObjects
    ├── Prefabs/
    │   ├── AR/            # AR session prefabs
    │   ├── Heart/         # Heart organ prefab
    │   └── UI/            # Reusable UI prefabs (OrganCard, FloatingLabel)
    ├── Scenes/
    │   ├── Boot.unity
    │   ├── Home.unity
    │   ├── OrganSelection.unity
    │   ├── ARLearningScene.unity
    │   └── Results.unity
    ├── Scripts/
    │   ├── AR/            # ARSessionManager, OrganSpawner, ARLearningSceneController, ARSceneWiring
    │   ├── Anatomy/       # PartHighlighter, GuidedLessonController, PartSelector, OrganRotationController
    │   ├── Core/          # AppStateManager, SceneLoader, SessionContext, BootController
    │   ├── Data/          # ScriptableObject definitions (OrganData, AnatomyPartData, etc.)
    │   ├── Quiz/          # QuizController
    │   ├── UI/            # All UI screen controllers + UITheme + UIAnimator
    │   └── Utilities/     # ARFloatingLabel, ARLabelManager
    ├── ScriptableObjects/
    │   └── Heart/         # Heart organ + all 6 anatomy part assets
    ├── UI/                # Fonts, Sprites
    └── VFX/               # Particle effects
```

---

## 🏛 Architecture Overview

```
AppStateManager (singleton)  ─→  drives state transitions
SessionContext  (singleton)  ─→  holds selected organ + session results
SceneLoader     (singleton)  ─→  async scene transitions with min splash time

OrganData (ScriptableObject)
  ├── List<AnatomyPartData>     (each organ part)
  ├── List<GuidedStepData>      (lesson sequence)
  └── List<QuizItemData>        (quiz questions)

ARSessionManager  ─→  wraps AR Foundation image tracking events
OrganSpawner      ─→  spawns organ prefab on marker detection
ARSceneWiring     ─→  wires all controllers together after organ spawns

GuidedLessonController  ─→  step-by-step lesson logic
PartHighlighter         ─→  Material-based highlight / pulse / glow
PartSelector            ─→  Raycast tap → AnatomyPartData lookup
OrganRotationController ─→  touch drag with inertia

QuizController    ─→  shuffled questions, answer evaluation, score tracking

UI controllers subscribe to AppStateManager.OnStateChanged to show/hide panels
```

---

## 🚀 Setup Instructions

### Requirements

- Unity **2022.3 LTS** (or newer)
- Packages via Package Manager:
  - `com.unity.xr.arfoundation` ≥ 5.0
  - `com.unity.xr.arcore` (Android) and/or `com.unity.xr.arkit` (iOS)
  - `com.unity.textmeshpro` ≥ 3.0
  - *(Optional)* `com.unity.addressables` for future organ expansion

### Step 1 — Open the Project

1. Clone this repository.
2. Open Unity Hub → **Add project from disk** → select the repo root.
3. Open with Unity 2022.3 LTS.

### Step 2 — Install Packages

In **Window → Package Manager**:

```
AR Foundation      5.x   (com.unity.xr.arfoundation)
AR Core XR Plugin  5.x   (com.unity.xr.arcore)          ← Android
ARKit XR Plugin    5.x   (com.unity.xr.arkit)           ← iOS
TextMeshPro        3.x   (included by default in 2022)
```

### Step 3 — Import a Heart 3D Model

The system expects a heart prefab at `Assets/_Project/Prefabs/Heart/HeartOrgan.prefab`.

The prefab must have **child GameObjects** named exactly:
```
HeartOrgan (root)
├── RightAtrium
├── LeftAtrium
├── RightVentricle
├── LeftVentricle
├── Aorta
└── PulmonaryArtery
```

Each child needs a `MeshCollider` or `BoxCollider` for tap selection.  
Recommended free source: [Sketchfab — Heart Anatomy](https://sketchfab.com/search?q=heart+anatomy&type=models&features=downloadable)

### Step 4 — Create the AR Marker Image

1. Design or print a clear high-contrast marker (e.g., a simple medical cross or heart outline on white paper).
2. In Unity: **Assets → Create → XR → Reference Image Library**.
3. Name it `HeartImageLibrary`.
4. Add your marker image, set **physical size** (e.g., 0.10 × 0.10 m).
5. Name the entry exactly: `heart_marker`.

### Step 5 — Configure the Heart OrganData ScriptableObject

1. Create → AnatomyAR → Organ Data (`Heart_OrganData.asset`).
2. Fill in:
   - **Organ Id**: `heart`
   - **Display Name**: `The Heart`
   - **Organ Description**: *(short paragraph)*
   - **Organ Prefab**: drag `HeartOrgan` prefab
   - **Marker Image Name**: `heart_marker`
   - **Default Scale**: `0.15`
3. Drag the six `Heart_*.asset` part files from `ScriptableObjects/Heart/` into **Anatomy Parts**.
4. Add **Guided Steps** (see sample below).
5. Add **Quiz Items** (see sample below).
6. Set **Quiz Question Count**: `5`.

#### Sample Guided Steps

| Step | Title | Explanation |
|---|---|---|
| 1 | Welcome to the Heart | "The heart is a muscular pump about the size of your fist. It beats ~100,000 times a day, circulating your blood." |
| 2 | The Atria | "The two upper chambers — the right and left atria — receive blood from the body and lungs." |
| 3 | The Ventricles | "The two lower chambers pump blood out. The left ventricle has the thickest walls — it pumps blood to your entire body." |
| 4 | The Aorta | "The aorta is the largest artery. It carries oxygen-rich blood from the left ventricle to the whole body." |
| 5 | The Pulmonary Artery | "The pulmonary artery carries oxygen-poor blood from the right ventricle to the lungs to be re-oxygenated." |
| 6 | Blood Flow | "Blood flows: body → right atrium → right ventricle → lungs → left atrium → left ventricle → body. One complete circuit!" |

#### Sample Quiz Items

| Question | Correct Part |
|---|---|
| Tap the left ventricle — the thickest chamber | Left Ventricle |
| Identify the aorta | Aorta |
| Select the right atrium | Right Atrium |
| Where does oxygen-poor blood leave toward the lungs? | Pulmonary Artery |
| Tap the chamber that receives blood from the lungs | Left Atrium |

### Step 6 — Scene Setup

#### Boot Scene
1. Create empty GameObject → `BootManager`.
2. Add `BootController` component.
3. Set **Minimum Splash Duration**: `2.0`.
4. *(Optional)* Add a Canvas with your splash logo/branding.

#### Home Scene
1. Create a Canvas (Screen Space – Overlay) with dark background.
2. Add UI elements: title, tagline, four buttons.
3. Attach `HomeScreenUI` component.
4. Wire all button and text references in the Inspector.

#### OrganSelection Scene
1. Create Canvas with a scroll view for organ cards.
2. Create `OrganCard.prefab` with thumbnail, name, description, and select button.
3. Attach `OrganSelectionUI` component; assign available organs list → drag `Heart_OrganData.asset`.

#### ARLearningScene
1. Add **AR Session** → via GameObject → XR → AR Session.
2. Add **AR Session Origin** (or **XR Origin** in newer AR Foundation).
3. On AR Session Origin, add `ARTrackedImageManager` → assign `HeartImageLibrary`.
4. Create empty `ARManagers` GameObject, add `ARSessionManager` component.
5. Create `OrganSpawner` GameObject, add `OrganSpawner` component.
6. Create `LessonControllers` GameObject, add:
   - `PartHighlighter`
   - `GuidedLessonController`
   - `OrganRotationController`
   - `PartSelector` (assign AR Camera reference)
   - `ARLabelManager` (assign `ARFloatingLabel` prefab)
7. Create `QuizController` GameObject.
8. Create `ARSceneWiring` GameObject, wire all references.
9. Create `ARLearningSceneController` GameObject, wire spawner + session manager.
10. Add Canvas with panels: `ARHudUI`, `GuidedPanelUI`, `ExploreInfoPanelUI`, `QuizPanelUI`.

#### Results Scene
1. Create Canvas with results layout.
2. Attach `ResultsPanelUI` and wire all references.

### Step 7 — Build Settings

1. **File → Build Settings → Add Open Scenes** — add all 5 scenes in order:
   ```
   0. Boot
   1. Home
   2. OrganSelection
   3. ARLearningScene
   4. Results
   ```
2. Switch platform to **Android** or **iOS**.
3. **Player Settings**:
   - Android: minimum API 26, ARCore required
   - iOS: minimum iOS 14, add camera usage description
4. **XR Plug-in Management**: enable ARCore (Android) / ARKit (iOS).
5. Build and deploy to device.

---

## 🎨 Visual Design Guide

| Element | Value |
|---|---|
| Background | `#12141E` (deep dark blue) |
| Card surface | `rgba(28,34,46, 0.92)` |
| Accent cyan | `#2ED0F2` |
| Accent blue | `#667AFF` |
| Success green | `#38D494` |
| Error red | `#F35461` |
| Text primary | `#F2F7FF` |
| Text secondary | `#99A6BF` |
| Font | Roboto or Inter (import via TextMeshPro) |

All highlight colors are stored per-part in each `AnatomyPartData` ScriptableObject and can be customized individually.

---

## 🔌 Extending with New Organs

1. Create a new `OrganData` ScriptableObject via **Create → AnatomyAR → Organ Data**.
2. Create `AnatomyPartData` assets for each part.
3. Import/create the 3D model prefab with named child GameObjects.
4. Create the AR marker and add to the `ARTrackedImageManager` reference library.
5. Add the new `OrganData` to the `availableOrgans` list on `OrganSelectionUI`.
6. No code changes required.

---

## 🧩 Script Reference

| Script | Location | Purpose |
|---|---|---|
| `AppStateManager` | Core | Singleton state machine for app flow |
| `SceneLoader` | Core | Async scene transitions |
| `SessionContext` | Core | Persists selected organ and results between scenes |
| `BootController` | Core | Splash screen logic |
| `OrganData` | Data | ScriptableObject: complete organ definition |
| `AnatomyPartData` | Data | ScriptableObject: individual anatomy part |
| `GuidedStepData` | Data | Serializable: one guided lesson step |
| `QuizItemData` | Data | Serializable: one quiz question |
| `ARSessionManager` | AR | AR Foundation image tracking events |
| `OrganSpawner` | AR | Spawns organ prefab on marker |
| `ARLearningSceneController` | AR | Mode transitions in AR scene |
| `ARSceneWiring` | AR | Connects all AR scene components |
| `PartHighlighter` | Anatomy | Material highlight / pulse / glow |
| `GuidedLessonController` | Anatomy | Drives guided step sequence |
| `PartSelector` | Anatomy | Raycast tap → part identification |
| `OrganRotationController` | Anatomy | Touch drag with inertia |
| `QuizController` | Quiz | Shuffled quiz, scoring, answer evaluation |
| `UITheme` | UI | Design system constants |
| `UIAnimator` | UI | Fade, slide, punch scale animations |
| `HomeScreenUI` | UI | Home screen controller |
| `OrganSelectionUI` | UI | Organ card grid controller |
| `ARHudUI` | UI | AR overlay HUD |
| `GuidedPanelUI` | UI | Guided lesson bottom panel |
| `ExploreInfoPanelUI` | UI | Explore mode info card |
| `QuizPanelUI` | UI | Quiz panel |
| `ResultsPanelUI` | UI | Session results screen |
| `ARFloatingLabel` | Utilities | World-space floating label |
| `ARLabelManager` | Utilities | Manages label pool |

---

## 📋 Pre-Demo Checklist

- [ ] Heart 3D model imported with correct child names
- [ ] AR marker printed and added to Reference Image Library
- [ ] `Heart_OrganData` asset fully populated
- [ ] All 5 scenes added to Build Settings in order
- [ ] Camera permissions granted on device
- [ ] Tested on physical device (AR Foundation requires real hardware)
- [ ] Adequate lighting for marker tracking

---

## 🔮 Roadmap

- [ ] Additional organs: Lung, Brain, Kidney, Liver
- [ ] Narration audio clips per step
- [ ] Addressables integration for dynamic organ downloads
- [ ] Multiplayer / shared AR sessions
- [ ] Accessibility: text-to-speech, font scaling
- [ ] Analytics / learning progress persistence

---

*Built with Unity 2022 LTS · AR Foundation 5.x · TextMeshPro · C#*
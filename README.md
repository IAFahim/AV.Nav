# AV.Nav

[![Unity Version](https://img.shields.io/badge/Unity-2022.3%2B-blue.svg)](https://unity3d.com/get-unity/download)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE.md)
[![Version](https://img.shields.io/badge/Version-1.0.0-orange.svg)](CHANGELOG.md)

Navigation and pathfinding utilities for Unity characters using NavMeshAgent with pointer input integration.

## Features

- **NavCharacterController**: High-level wrapper for NavMeshAgent
- **Pointer Input Integration**: Click-to-move with Unity Input System
- **Animation Sync**: Updates animator parameters based on movement
- **Target Context Support**: Integrates with AV.Lifetime for complex targeting
- **DOD Architecture**: Static logic classes following Data-Oriented Design principles
- **Clean Naming**: Follows strict AGENTS.md naming guidelines

## Installation

### Via Package Manager

```
Window > Package Manager > + > Add package from git URL
```
```
https://github.com/IAFahim/AV.Nav.git
```

### Via Packages/manifest.json

```json
{
  "dependencies": {
    "com.av.nav": "1.0.0"
  }
}
```

## Requirements

- Unity 2022.3 or later
- Unity Input System 1.3.0 or later
- NavMeshAgent component on character GameObject

## Quick Start

### 1. Setup Your Character

Add the required components to your character:

```csharp
// Your character GameObject needs:
- NavCharacterController (auto-adds NavMeshAgent + Animator)
- PointerRay (for pointer input)
- PointerHit (for raycasting)
```

### 2. Configure Navigation

```csharp
using AV.Nav.Runtime;

public class MyCharacter : MonoBehaviour
{
    private NavCharacterController _controller;

    private void Start()
    {
        _controller = GetComponent<NavCharacterController>();
    }

    public void MoveToTarget(Vector3 position)
    {
        _controller.MoveTo(position);
    }
}
```

### 3. Setup Pointer Input (Optional)

For click-to-move functionality:

```csharp
using AV.Nav.Runtime;

// Add PointerInput component to your scene
// It will automatically:
// - Listen for pointer position
// - Detect clicks
// - Command character to move to clicked location
```

## API Reference

### NavCharacterController

Main navigation controller component.

#### Public Methods

- **`MoveTo(Vector3 destination)`** - Commands the character to move to the specified position

#### Public Fields

- **`NavMeshAgent agent`** - Reference to the NavMeshAgent component
- **`Animator characterAnimator`** - Reference to the Animator component
- **`Vector3 targetPosition`** - Current navigation target position

### PointerInput

Handles pointer input for click-to-move navigation.

#### Requirements

- `IPositionReceiver` - For screen position input
- `IHitProvider` - For ground raycasting
- `NavCharacterController` - For movement commands

## Usage Examples

### Basic Click-to-Move

```csharp
using AV.Nav.Runtime;
using AV.Pointers.Runtime;

// Scene setup:
// 1. Character with NavCharacterController
// 2. Child GameObject with PointerRay
// 3. Child GameObject with PointerHit
// 4. Child GameObject with PointerInput

// Click anywhere on the NavMesh to move!
```

### Programmatic Movement

```csharp
using AV.Nav.Runtime;
using UnityEngine;

public class PatrolBehavior : MonoBehaviour
{
    private NavCharacterController _controller;
    private Vector3[] _waypoints;

    private void Start()
    {
        _controller = GetComponent<NavCharacterController>();
    }

    public void GoToWaypoint(int index)
    {
        if (index >= 0 && index < _waypoints.Length)
        {
            _controller.MoveTo(_waypoints[index]);
        }
    }
}
```

### With Target Context

```csharp
using AV.Lifetime.Realtime;
using AV.Nav.Runtime;

public class SquadNavigation : MonoBehaviour
{
    public NavCharacterController[] squadMembers;

    public void MoveSquadTo(Vector3 destination)
    {
        foreach (var member in squadMembers)
        {
            member.MoveTo(destination);
        }
    }
}
```

## Code Quality

This package follows strict naming guidelines from AGENTS.md:

- ✅ **No abbreviations**: `characterAnimator` (not `anim` or `charAnim`)
- ✅ **Descriptive names**: `NavCharacterController` (not `NavController`)
- ✅ **Pronounceable**: All class and variable names read naturally
- ✅ **Clear intent**: `destination` (not `pos` or `target`)
- ✅ **Full words**: `InitializeAgent` (not `InitAgent`)

### Naming Improvements

**Before:**
```csharp
public NavMeshAgent navMeshAgent;  // Redundant prefix
public Animator animator;           // Too generic
private void Init(...)             // Abbreviation
```

**After:**
```csharp
public NavMeshAgent agent;                  // Clear, concise
public Animator characterAnimator;          // Descriptive
private void InitializeAgent(...)           // Full word
```

## Architecture

### Components

```
NavCharacterController
├── agent (NavMeshAgent)      - Pathfinding
├── characterAnimator (Animator) - Animation
└── targetPosition (Vector3)  - Navigation target
```

### Data Flow

```
Pointer Input → PointerRay → PointerHit → PointerInput
                                                    ↓
                                          NavCharacterController
                                                    ↓
                                              NavMeshAgent
```

## Troubleshooting

### "Character Not Moving"

✅ Check if NavMesh is baked in the scene
✅ Verify NavMeshAgent is on a valid NavMesh layer
✅ Ensure destination is on the NavMesh
✅ Check if agent is enabled

### "Pointer Not Working"

✅ Verify IPositionReceiver component exists (PointerRay)
✅ Verify IHitProvider component exists (PointerHit)
✅ Ensure NavMesh exists in scene
✅ Check if Input System is installed

### "Animation Not Playing"

✅ Ensure Animator component is assigned
✅ Set up animator parameters manually (see UpdateAnimationParameters)
✅ Verify animation controller is assigned

## License

MIT License - see [LICENSE.md](LICENSE.md) for details

## Author

**IAFahim** - [GitHub](https://github.com/IAFahim)

## Related Packages

- [AV.InputAdapters](https://github.com/IAFahim/AV.InputAdapters) - Input adapter interfaces
- [AV.Pointers](https://github.com/IAFahim/AV.Pointers) - Pointer input implementation
- [AV.Lifetime](https://github.com/IAFahim/AV.Lifetime) - Target context management

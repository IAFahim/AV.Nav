# AV.Nav

![Header](Documentation~/documentation_header.svg)

[![Unity](https://img.shields.io/badge/Unity-2022.3%2B-000000.svg?style=flat-square&logo=unity)](https://unity.com)
[![License](https://img.shields.io/badge/License-MIT-blue.svg?style=flat-square)](LICENSE.md)

NavMeshAgent wrapper with decoupled input integration.

## ✨ Features

- **NavCharacterController**: Wrapper for `NavMeshAgent` and `Animator` movement.
- **Input Decoupling**: Moves characters based on `IPositionReceiver` input (e.g., mouse click).
- **Animation Sync**: Automatically updates animator parameters for movement.

## 📦 Installation

Install via Unity Package Manager (git URL).

### Dependencies
- **AV.InputAdapters**
- **Unity.InputSystem**

## 🚀 Usage

```csharp
// Setup:
// 1. Add NavCharacterController to agent.
// 2. Add PointerInput (from AV.Nav) to handle clicks.
```

## ⚠️ Status

- 🧪 **Tests**: Missing.
- 📘 **Samples**: Included in `Samples~`.

## 🔍 Deep Dive

### Control Flow
Decoupling Input from Navigation Logic.

```mermaid
graph TD
    Input[Pointer Input] -->|IPositionReceiver| Ray[PointerRay]
    Ray -->|IHitProvider| Hit[PointerHit]
    Hit -->|Vector3 Target| Controller[NavCharacterController]
    Controller -->|SetDestination| Agent[NavMeshAgent]
    Controller -->|SetFloat Speed| Anim[Animator]
```
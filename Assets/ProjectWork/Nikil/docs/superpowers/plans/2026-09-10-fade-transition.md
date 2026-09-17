# Fade Transition Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Add a persistent singleton `FadeTransition` component with inspector defaults and separate default/custom `FadeIn` and `FadeOut` APIs.

**Architecture:** A single `MonoBehaviour` controls a required `CanvasGroup`. It stores one active coroutine, cancels it when a new request starts, and interpolates from the current alpha. The first instance persists across scene loads; duplicates destroy themselves.

**Tech Stack:** Unity C#, `MonoBehaviour`, `CanvasGroup`, coroutines, `Mathf`.

## Global Constraints

- Modify only files under `/home/nikil/Desktop/IITH/SciTech/Glitch/MILANGame2026/Assets/ProjectWork/Nikil`.
- Keep the implementation focused in `Scripts/FadeTransition.cs` with its Unity `.meta` file beside it.
- Do not add automated tests because this directory has no test framework and its instructions explicitly prohibit adding tests unless requested.
- Do not commit changes without user approval.

---

### Task 1: Add the FadeTransition component

**Files:**
- Create: `Scripts/FadeTransition.cs`
- Create: `Scripts/FadeTransition.cs.meta`

**Interfaces:**
- Produces `FadeTransition.Instance`.
- Produces `FadeIn()`, `FadeIn(float)`, `FadeIn(float, float)`, `FadeOut()`, `FadeOut(float)`, and `FadeOut(float, float)`.

- [ ] **Step 1: Implement the component**

Create a `MonoBehaviour` with `[RequireComponent(typeof(CanvasGroup))]`, serialized fields for `fadeDuration = 0.5f`, `fadeInAlpha = 1f`, `fadeOutAlpha = 0f`, `useUnscaledTime = true`, and `fadeOutOnStart = false`. In `Awake`, assign the singleton or destroy duplicates. In `OnDestroy`, clear the singleton only if this instance owns it. Use `StartCoroutine` and `Mathf.MoveTowards` or normalized interpolation to animate the `CanvasGroup.alpha`, clamping public arguments and immediately applying the target for zero duration.

- [ ] **Step 2: Verify the source statically**

Run `rtk rg -n "class FadeTransition|FadeIn|FadeOut|DontDestroyOnLoad|RequireComponent" Scripts/FadeTransition.cs` and confirm all required symbols and overloads are present. Inspect the diff to ensure no unrelated files changed.

- [ ] **Step 3: Verify in Unity Editor**

Open the parent Unity project, add `FadeTransition` to `FadeImage`, confirm Unity supplies a `CanvasGroup`, and enter Play Mode. Confirm inspector defaults are visible, default and custom fades animate independently, and `FadeTransition.Instance` remains valid after loading another scene.

# Fade Transition Design

## Goal

Provide a reusable UI fade component for the `FadeImage` object in `RoomGen.unity`.

## Design

`FadeTransition` is a `MonoBehaviour` that requires a `CanvasGroup` on the same GameObject. Inspector defaults define the fade duration, fade-in alpha, fade-out alpha, and whether fades use unscaled time. The component exposes `FadeIn()` and `FadeOut()` using those defaults, plus overloads accepting a custom duration and/or target alpha.

The component is a persistent singleton. The first enabled instance becomes `FadeTransition.Instance` and is moved to the surviving root of the scene; later instances destroy themselves. A new fade cancels the previous coroutine and starts at the current alpha, allowing callers to interrupt transitions safely.

## API

```csharp
public static FadeTransition Instance { get; }
public void FadeIn();
public void FadeIn(float duration);
public void FadeIn(float duration, float targetAlpha);
public void FadeOut();
public void FadeOut(float duration);
public void FadeOut(float duration, float targetAlpha);
```

`FadeIn()` and `FadeOut()` use inspector defaults. Duration values are clamped to zero or greater, and alpha values are clamped to `[0, 1]`. A zero-duration fade applies its final alpha immediately.

## Verification

Check the script compiles in the configured Unity Editor, add it to `FadeImage`, confirm the `CanvasGroup` requirement and inspector defaults, and invoke both default and custom overloads from a caller script. Confirm duplicate instances do not remain and the surviving instance remains available after a scene transition.

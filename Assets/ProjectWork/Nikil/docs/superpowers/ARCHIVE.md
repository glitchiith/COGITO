# Archived room-generation work

The historical plans and specifications in this directory document earlier
room-generation iterations. They are retained for traceability, but their
interaction details are superseded by the implementation described in
`../cleanup-review-2026-09-10.md` and
`specs/2026-09-17-room-generation-cleanup-design.md`.

In particular, older documents may describe pressing `I`, proximity checks,
or spawning beside the opposite door. The current flow uses a 0.4-second door
trigger hold, logical room transitions, one visible room, and the current
player-centered reset behavior.

The dated files remain historical records and should not be treated as the
current runtime contract.

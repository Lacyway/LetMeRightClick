# Changelog

## 2.0.0 - SPT 5.0

- Ported to SPT 5.0 (EFT 1.3.5, IL2CPP, BepInEx 6 / BepInXDX, .NET 10).
- Replaced the `ShowContextMenu` transpiler with a prefix. IL2CPP methods have no IL to rewrite, so the old patch could not run.
- While a container or body is being searched, right-click now opens the item context menu the same way it did on 4.1.

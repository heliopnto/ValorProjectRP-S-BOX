# HANDOFF - WW2RP Project

## Context
Projet WW2RP (s&box addon) - Framework WW2 Roleplay

## État actuel
- ✅ Phase 1 TERMINÉE : Jobs manquants créés (4), SpawnManager corrigé (stringId), JobManager mis à jour
- ✅ Phase 2 PARTIE 1 TERMINÉE : Système d'armes complet
  - Code/Weapons/WeaponDefinition.cs + WeaponManager.cs
  - 12+ armes WW2 en JSON (Data/Configs/Weapons/)
  - 6 jobs mis à jour avec loadouts d'armes
  - JobComponent.cs intègre ApplyJobWeapons() / GiveWeapon() / RemoveCurrentWeapons()
- ⚠️ Build errors fixed: CS0246 on Entity/JobComponent, CS1061 on GetPlayerGameObject

## Corrections appliquées (Session actuelle)

### Problème principal : Conflit de namespace
Le `<RootNamespace>Sandbox</RootNamespace>` dans le csproj causait des conflits avec le namespace `Sandbox` de s&box.

### Fichiers modifiés
1. **Code/valorprojectrp_ww2.csproj** - RootNamespace changé de `Sandbox` → `Valorprojectrp_ww2`
2. **Code/jobs/JobComponent.cs** - Ajout `namespace Valorprojectrp_ww2.Jobs`, `using Sandbox;`, suppression préfixes `Sandbox.`, **utilisation de `Sandbox.Entity` pleinement qualifié**
3. **Code/MyComponent.cs** - Ajout `namespace Valorprojectrp_ww2`, `using Sandbox;`
4. **Code/Debug/TestFactionRPC.cs** - Ajout `namespace Valorprojectrp_ww2.Debug`, `using Valorprojectrp_ww2.Jobs;`
5. **Code/jobs/JobDefinition.cs** - Ajout `namespace Valorprojectrp_ww2.Jobs`
6. **Code/jobs/JobNetworking.cs** - Ajout `namespace Valorprojectrp_ww2.Jobs`
7. **Code/Debug/TestFactionRPC.cs** - Ajout `using Valorprojectrp_ww2.Jobs;`
8. **Code/Player/PlayerSelectionRpc.cs** - Ajout `using Valorprojectrp_ww2.Jobs;`
9. **Code/UI/MainMenu.razor** - Ajout `@using Valorprojectrp_ww2.Jobs;`
10. **Code/UI/Hud.razor** - Ajout `@using Valorprojectrp_ww2.Jobs;`

### Types concernés
- `Entity` → utiliser `Sandbox.Entity` (qualifié) pour éviter problèmes de build s&box
- `JobComponent` → dans namespace `Valorprojectrp_ww2.Jobs`
- `GetPlayerGameObject` (extension method) → dans `Valorprojectrp_ww2.Jobs` (JobDefinition.cs)

## Prochaines étapes
1. **Vérifier build** : Lancer s&box → Addons → valorprojectrp_ww2
2. **Phase 2 Suite** : VIP System (IsVipConnection), Rank System, HUD complet
3. **Tester en jeu** : MainMenu → CharacterMenu → JobMenu avec armes

## Commandes utiles
- `dotnet build` (dans s&box) / Lancer s&box → Addons → valorprojectrp_ww2
- Console s&box : `debug_factions`, `debug_jobs`, `debug_spawns`, `debug_validate`, `debug_local`
- **Si build échoue** : Supprimer dossiers `.vs`, `bin`, `obj` dans le projet puis relancer s&box

## Structure des namespaces
```
Valorprojectrp_ww2
├── Core
├── Debug
├── Factions
├── Jobs
├── Player
├── Spawning
├── UI
└── Weapons
```

## Git
Remote configuré sur GitHub. Pour commit/push :
```bash
git add -A
git commit -m "Fix: namespace conflicts and build errors"
git push
```
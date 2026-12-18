# PROMPT DE PASSATION (pour nouvelle session - copier-coller au démarrage)

## Contexte
Projet WW2RP (s&box addon) - Framework WW2 Roleplay
Dossier: `C:\Users\craft\Documents\s&box projects\valorprojectrp_ww2`
Remote Git: `https://github.com/heliopnto/ValorProjectRP-S-BOX.git` (branche main)

## État actuel
- ✅ Phase 1 TERMINÉE : Jobs manquants créés (4), SpawnManager corrigé (stringId), JobManager mis à jour
- ✅ Phase 2 PARTIE 1 TERMINÉE : Système d'armes complet
  - Code/Weapons/WeaponDefinition.cs + WeaponManager.cs
  - 12+ armes WW2 en JSON (Data/Configs/Weapons/)
  - 6 jobs mis à jour avec loadouts d'armes (Data/Configs/Jobs/*.json)
  - JobComponent.cs intègre ApplyJobWeapons() / GiveWeapon() / RemoveCurrentWeapons()
- ⚠️ **Build en cours d'erreurs** : CS0246 sur `Entity` dans JobComponent.cs (lignes 24, 110, 115, 187)

## Corrections déjà appliquées (session précédente)

### Problème principal : Conflit de namespace
Le `<RootNamespace>Sandbox</RootNamespace>` dans le csproj causait des conflits avec le namespace `Sandbox` de s&box.

### Fichiers modifiés
1. **Code/valorprojectrp_ww2.csproj** - RootNamespace: `Sandbox` → `Valorprojectrp_ww2`
2. **Code/jobs/JobComponent.cs** - `namespace Valorprojectrp_ww2.Jobs`, `using Sandbox;`, **`Sandbox.Entity` pleinement qualifié**
3. **Code/MyComponent.cs** - `namespace Valorprojectrp_ww2`, `using Sandbox;`
4. **Code/Debug/TestFactionRPC.cs** - `namespace Valorprojectrp_ww2.Debug`, `using Valorprojectrp_ww2.Jobs;`
5. **Code/jobs/JobDefinition.cs** - `namespace Valorprojectrp_ww2.Jobs`
6. **Code/jobs/JobNetworking.cs** - `namespace Valorprojectrp_ww2.Jobs`
7. **Code/Player/PlayerSelectionRpc.cs** - `using Valorprojectrp_ww2.Jobs;`
8. **Code/UI/MainMenu.razor** - `@using Valorprojectrp_ww2.Jobs;`
9. **Code/UI/Hud.razor** - `@using Valorprojectrp_ww2.Jobs;`

### Types concernés
- `Entity` → **utiliser `Sandbox.Entity`** (qualifié) pour éviter problèmes de build s&box
- `JobComponent` → dans namespace `Valorprojectrp_ww2.Jobs`
- `GetPlayerGameObject` (extension method) → dans `Valorprojectrp_ww2.Jobs` (JobDefinition.cs)

## Erreurs actuelles (à résoudre)
```
Compiler CS0246 The type or namespace name 'Entity' could not be found
```
Fichier: `Code/jobs/JobComponent.cs` lignes ~24, 110, 115, 187
Le code utilise déjà `Sandbox.Entity` mais s&box ne le résout pas.

## Actions à tenter (dans l'ordre)
1. **Redémarrer s&box complètement** (fermer/ouvrir)
2. **Nettoyer le cache build** :
   ```bash
   cd "C:\Users\craft\Documents\s&box projects\valorprojectrp_ww2"
   rm -rf .vs bin obj
   ```
3. **Vérifier les références csproj** - Entity est dans Sandbox.Engine.dll (déjà référencé)
4. **Tester avec `global::Sandbox.Entity`** si `Sandbox.Entity` ne marche pas
5. **Vérifier Assembly.cs** - a `global using Sandbox;` qui devrait marcher

## Prochaines étapes (après build OK)
1. Phase 2 Suite : VIP System (IsVipConnection), Rank System, HUD complet
2. Tester en jeu : MainMenu → CharacterMenu → JobMenu avec armes

## Commandes utiles
- Lancer s&box → Addons → valorprojectrp_ww2
- Console s&box : `debug_factions`, `debug_jobs`, `debug_spawns`, `debug_validate`, `debug_local`

## Structure namespaces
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

## Git - pour continuer
```bash
cd "C:\Users\craft\Documents\s&box projects\valorprojectrp_ww2"
git status
git pull origin main  # si besoin
# ... travailler ...
git add -A
git commit -m "Fix: ..."
git push origin main
```

---

**IMPORTANT** : Si le build échoue encore, le problème est probablement que s&box ne résout pas `Sandbox.Entity` malgré le `using Sandbox;`. Essayer `global::Sandbox.Entity` ou vérifier que Sandbox.Engine.dll est bien chargé dans l'output build.
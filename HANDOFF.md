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
- ✅ **MIGRATION Entity → GameObject EFFECTUÉE** (commit 1b2dc93)
- ✅ **PHASE 2 SUITE TERMINÉE : VIP System + Rank System** (commit 6d5a713)
  - **VipManager.cs** : Système VIP (VIP, VIP+, PREMIUM, ADMIN) + expiration
  - **RankManager.cs** : 28 rangs US Army + 28 rangs Germany/Wehrmacht
  - Jobs VIP (Sniper) et Admin (Commander) pour 2 factions
  - UI : Badges VIP/Admin, HUD VIP, CharacterMenu avec rangs
  - Console commands : vip_*, rank_*

## Corrections appliquées (Session actuelle)

### Système VIP (Code/Player/VipManager.cs)
- Cache SteamID64 → VipData (rang, expiration, accordé par)
- Persistance JSON (vip_data.json)
- Ranks: VIP < VIP+ < PREMIUM < ADMIN
- Console: vip_add/remove/list/check

### Système Rangs (Code/Player/RankManager.cs)
- 56 rangs total (US Army + Germany)
- Catégories: Enlisted, NCO, Warrant, Officer, General
- Hiérarchie par Level (0-28) pour comparaison
- Console: rank_promote/demote/set

### Jobs VIP/Admin (Code/jobs/JobManager.cs)
- us_sniper / germany_sniper : VipOnly = true
- us_commander / germany_commander : AdminOnly = true
- Armes spécifiques, permissions (arrest, demote, build)

### UI Updates
- **JobMenu.razor** : Badges ★ VIP / ⚡ ADMIN, status "VIP REQUIRED", animations
- **Hud.razor** : Badge rang VIP coloré + indicateur pulsant
- **CharacterMenu.razor** : Sélection rang par faction (chips colorés), indicateur VIP

### Fixes Build
- `using System.Text.Json.Serialization` pour JsonPropertyName/JsonIgnore
- ConCmd : signature `[ConCmd("name")]` + `Rpc.Caller` au lieu de paramètre Connection
- CSS : `@@keyframes` au lieu de `@keyframes` dans Razor
- RootNamespace : `Sandbox` → `Valorprojectrp_ww2` dans .csproj

## Prochaines étapes
1. **Vérifier build** : Lancer s&box → Addons → valorprojectrp_ww2
2. **Tester en jeu** : MainMenu → CharacterMenu → JobMenu avec armes + VIP/Rank
3. **Valider networking** armes (synchro IDs via `_currentWeaponNetworkIds`)
4. **Optionnel** : XP progression rangs, boutique VIP, panel admin UI

## Commandes utiles
- `dotnet build` (dans s&box) / Lancer s&box → Addons → valorprojectrp_ww2
- Console s&box : `debug_factions`, `debug_jobs`, `debug_spawns`, `debug_validate`, `debug_local`
- **VIP** : `vip_add <steamid> [rank] [days]`, `vip_remove`, `vip_list`, `vip_check`
- **Rangs** : `rank_promote <steamid> [faction]`, `rank_demote`, `rank_set <steamid> <rankId>`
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
git commit -m "Fix: ..."
git push
```
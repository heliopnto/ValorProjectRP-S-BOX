# PROMPT DE PASSATION (pour nouvelle session - copier-coller au démarrage)

## Contexte
Projet WW2RP (s&box addon) - Framework WW2 Roleplay
Dossier: `C:\Users\craft\Documents\S&box Projects\valorprojectrp_ww2`
Remote Git: `https://github.com/heliopnto/ValorProjectRP-S-BOX.git` (branche main)

## État actuel - BUILD RÉUSSI ✅
- ✅ Phase 1 TERMINÉE : Jobs manquants créés (4), SpawnManager corrigé (stringId), JobManager mis à jour
- ✅ Phase 2 PARTIE 1 TERMINÉE : Système d'armes complet
  - Code/Weapons/WeaponDefinition.cs + WeaponManager.cs
  - 12+ armes WW2 en JSON (Data/Configs/Weapons/)
  - 6 jobs mis à jour avec loadouts d'armes (Data/Configs/Jobs/*.json)
  - JobComponent.cs intègre ApplyJobWeapons() / GiveWeapon() / RemoveCurrentWeapons()
- ✅ **MIGRATION Entity → GameObject EFFECTUÉE** (commit 1b2dc93)
  - Fichier: `Code/jobs/JobComponent.cs`
  - Remplace l'ancienne API `Sandbox.Entity` par l'API moderne `GameObject` de s&box
- ✅ **PHASE 2 SUITE TERMINÉE : VIP System + Rank System** (commit 6d5a713)
  - **VipManager.cs** : Système VIP complet (VIP, VIP+, PREMIUM, ADMIN) avec expiration
  - **RankManager.cs** : Hiérarchie militaire complète (28 rangs US Army + 28 rangs Germany)
  - **Jobs VIP/Admin** : Sniper (VIP), Commander (ADMIN) pour les 2 factions
  - **UI** : Badges VIP/Admin dans JobMenu, HUD avec rang VIP, CharacterMenu avec sélection de rang
  - **Console commands** : vip_add/remove/list/check, rank_promote/demote/set
- ✅ **SESSION ACTUELLE - CORRECTIONS CRITIQUES** :
  - **JobComponent.cs** : Fix weapon spawning - les armes sont maintenant créées comme GameObjects visuels enfants du joueur (au lieu d'essayer TypeLibrary.Create avec des classNames inexistants)
  - **CharacterData.cs** : JobId n'est plus auto-généré (us_army_standard_private) mais stocké directement - correspond aux vrais JobIds (us_rifleman, us_medic, etc.)
  - **CharacterManager.cs** : Ne fait plus d'auto-génération de JobId
  - **CharacterMenu.razor** : Ajout sélection de job réelle (chip row avec badges VIP/Admin, vérification permissions)
  - **ConnectionExtensions.cs** : Nouveau fichier pour les extensions Connection (IsVipConnection, GetVipRank, IsHostConnection, GetPlayerGameObject) - retiré de JobDefinition.cs
  - **CharacterMenu** : Utilise maintenant SteamId au lieu de Connection.Id pour la persistance

## Corrections appliquées (dernière session)

### Migration API s&box : Entity → GameObject
**Problème** : s&box a renommé `Entity` en `GameObject` dans le système Scene/Component moderne.
**Erreurs corrigées** : CS0234 (Entity introuvable) + CS1061 (méthodes manquantes sur GameObject)

### Fichiers modifiés
1. **Code/jobs/JobComponent.cs** - Migration complète vers GameObject API + Fix weapon spawning

### Changements clés dans JobComponent.cs
| Ancienne API (obsolète) | Nouvelle API (s&box Scene) |
|-------------------------|----------------------------|
| `Sandbox.Entity` | `GameObject` |
| `weapon.SetModel(model)` | `weapon.Components.GetOrCreate<ModelRenderer>().Model = Model.Load(model)` |
| `weapon.NetworkSpawn()` | Automatique pour GameObjects dans la scène |
| `weapon.Network.IsValid()` | `weapon.Network.Active` (propriété) |
| `weapon.NetworkIdent` / `weapon.Network.Id` | `weapon.Id` (Guid) |
| `weapon.Delete()` | `weapon.Destroy()` |
| `_currentWeaponNetworkIds: List<int>` | `_currentWeaponNetworkIds: List<Guid>` |

### Principes API s&box moderne (IMPORTANT pour les futures sessions)
- **Ne jamais inventer d'anciennes APIs Source/Entity** (NetworkIdent, Entity, Client)
- **Utiliser uniquement le système Scene/GameObject/Component actuel de s&box** :
  - `GameObject.Id` (Guid) = identifiant réseau unique synchronisé
  - `GameObject.Network.Active` = vérifie si l'objet est réseau
  - `GameObject.NetworkMode` = mode réseau (Never, etc.)
  - `GameObject.Destroy()` = suppression
  - Modèles via composant `ModelRenderer` / `SkinnedModelRenderer`
- **Documentation officielle** : https://wiki.sbox.dev/ + s&box Discord #dev-chat
- **Source de vérité** : s&box editor → Help → API Reference, ou décompiler les assemblies dans `bin/managed/`

### Fixes de build (session actuelle)
- Ajout `using System.Text.Json.Serialization` dans VipManager/RankManager
- Fix ConCmd : `[ConCmd("cmd")]` au lieu de 3 arguments + utilisation de `Rpc.Caller`
- Fix `@keyframes` → `@@keyframes` dans les Razor (.razor)
- RootNamespace corrigé : `Sandbox` → `Valorprojectrp_ww2` dans les .csproj

## Prochaines étapes
1. **Tester en jeu** : MainMenu → CharacterMenu → JobMenu avec armes + VIP/Rank
2. **Valider le networking** des armes (synchro IDs via `_currentWeaponNetworkIds`)
3. **Vérifier les modèles d'armes** : les modèles référencés (models/weapons/w_*.vmdl) doivent exister dans les assets
4. **Éventuel** : Système de progression XP pour les rangs, boutique VIP, panel admin UI

## Commandes utiles
- Lancer s&box → Addons → valorprojectrp_ww2
- Console s&box : `debug_factions`, `debug_jobs`, `debug_spawns`, `debug_validate`, `debug_local`
- **VIP** : `vip_add <steamid> [rank] [days]`, `vip_remove`, `vip_list`, `vip_check`
- **Rangs** : `rank_promote <steamid> [faction]`, `rank_demote`, `rank_set <steamid> <rankId>`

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
cd "C:\Users\craft\Documents\S&box Projects\valorprojectrp_ww2"
git status
git pull origin main  # si besoin
# ... travailler ...
git add -A
git commit -m "Fix: ..."
git push origin main
```

---

**DERNIER COMMIT** : `6d5a713` - "feat: VIP System & Rank System implementation"
**TRAVAILLER DEPUIS** : `C:\Users\craft\Documents\S&box Projects\valorprojectrp_ww2`
**SI CLEAR** : Relire ce fichier + docs s&box (wiki.sbox.dev) pour retrouver le contexte API
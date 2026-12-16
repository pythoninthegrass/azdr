#if AZDR_HARNESS
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AzureDreamsReimagined
{
    // Dev-harness access to the controller (TASK-038.04, TASK-038.05); compiled only with AZDR_HARNESS.
    public sealed partial class TowerGameController : IHarnessGame
    {
        private bool _harnessFrozen;
        private bool _harnessCoordinates;
        private GUIStyle _harnessCoordinatesStyle;

        HarnessGameState IHarnessGame.Snapshot()
        {
            var position = _player ? _player.transform.position : Vector3.zero;
            return new HarnessGameState
            {
                Area = _area.ToString(),
                Floor = _floor,
                Hp = _health,
                MaxHp = KohMaxHealth,
                Mp = _playerActor.CurrentMp,
                MaxMp = _playerActor.MaxMp,
                X = position.x,
                Y = position.y,
                Z = position.z,
                CellX = _playerCell.x,
                CellY = _playerCell.y,
                Invulnerable = _testInvulnerable,
                Frozen = _harnessFrozen,
                Coordinates = _harnessCoordinates,
                Interior = _interior ? _interior.interiorId : string.Empty,
            };
        }

        void IHarnessGame.SetInvulnerable(bool on) => _testInvulnerable = on;

        void IHarnessGame.SetFrozen(bool on) => _harnessFrozen = on;

        void IHarnessGame.SetCoordinates(bool on) => _harnessCoordinates = on;

        string IHarnessGame.TeleportCell(int x, int y)
        {
            if (_area != Area.Tower) return $"teleport cell needs the tower; the area is {_area}";
            if (!_player) return "no player in the scene";
            if (_turnBusy) return "a turn is resolving; try again";
            var error = HarnessTeleportRules.CheckTowerCell(x, y, ActiveMapSize, (cx, cy) => HarnessTowerCellBlocked(new Vector2Int(cx, cy)));
            if (error != null) return error;
            var cell = new Vector2Int(x, y);
            _playerCell = cell;
            SetActorCell(_playerActor, cell);
            _player.transform.position = CellPosition(cell);
            UpdateCameraFollow(snap: true);
            return null;
        }

        string IHarnessGame.TeleportPosition(float x, float z)
        {
            if (_area != Area.Town) return $"teleport position needs the town; the area is {_area}";
            if (!_player) return "no player in the scene";
            var target = new Vector3(x, _player.transform.position.y, z);
            if (!TownPositionOpen(target)) return $"position ({x}, {z}) is not open ground";
            _player.transform.position = target;
            _playerCell = new Vector2Int(Mathf.RoundToInt(x), Mathf.RoundToInt(z));
            UpdateCameraFollow(snap: true);
            return null;
        }

        // Null when a tower run is live and idle, otherwise why the tower commands refuse.
        private string HarnessTowerGuard()
        {
            if (_area != Area.Tower) return $"this command needs the tower; the area is {_area}";
            if (!_player || _towerRun?.CurrentState != TowerRunManager.State.InTower) return "no tower run is active";
            if (_turnBusy || _elevatorAscending) return "a turn is resolving; try again";
            return null;
        }

        string IHarnessGame.StartGame()
        {
            if (_titlePage == TitlePage.Closed) return "the game is not on the title screen";
            if (_titlePage == TitlePage.Opening) EndOpening();
            // A new game, as BeginNewGameReady does, minus the prologue: an earlier run's saves must not carry over.
            _unsavedPlaySeconds = 0f;
            SaveSystem.Clear();
            TownSaveVariables.Clear();
            BeginTitleGame(null);
            return null;
        }

        string IHarnessGame.EnterTowerRun(bool generated)
        {
            if (_area != Area.Town || !_player) return $"this command needs the town; the area is {_area}";
            if (_titlePage != TitlePage.Closed || _prologue != Prologue.Off) return "the title screen or the prologue is still up";
            if (_enteringViaTrigger || _turnBusy) return "a tower entry is already in progress";
            // Generated floors are what answering the Kewne gate meeting selects; otherwise the starter Kewne joins on the retail layouts.
            _useGeneratedTowerFloors = generated;
            if (generated) _kewneTutorialChoice = false;
            WithWebPack(WebDeferredResources.Tower, () =>
            {
                _enteringViaTrigger = true;
                try { EnterTower(); }
                finally { _enteringViaTrigger = false; }
            });
            return null;
        }

        // Null when the town is up and idle, otherwise why the town-only commands refuse.
        private string HarnessTownGuard()
        {
            if (_area != Area.Town || !_player) return $"this command needs the town; the area is {_area}";
            if (_titlePage != TitlePage.Closed || _prologue != Prologue.Off) return "the title screen or the prologue is still up";
            if (_changingInterior || _enteringViaTrigger) return "a scene change is in progress";
            return null;
        }

        // The bag commands work in the tower (the run bag) and in the town (the carried town bag).
        private string HarnessBagGuard() => _area == Area.Town ? HarnessTownGuard() : HarnessTowerGuard();

        string IHarnessGame.EnterInterior(string id, out string interior)
        {
            interior = null;
            var guard = HarnessTownGuard();
            if (guard != null) return guard;
            if (_heldTownPot || _carriedItem != null) return "put down what Koh is holding first";
            const string folder = "Assets/AzureDreams/Scenes/Interiors/";
            var ids = new List<string>();
            for (int index = 0; index < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; index++)
            {
                var path = UnityEngine.SceneManagement.SceneUtility.GetScenePathByBuildIndex(index);
                if (path.StartsWith(folder, System.StringComparison.Ordinal)) ids.Add(System.IO.Path.GetFileNameWithoutExtension(path));
            }

            var error = HarnessInteriorRules.Resolve(id, ids, out var match);
            if (error != null) return error;
            if (_interior && _interior.interiorId == match) return $"already inside {match}";
            interior = match;
            StartCoroutine(LoadInterior(match));
            return null;
        }

        // Written to the in-memory town variables only; the room's characters read them the next time it loads.
        string IHarnessGame.SetTownProgress(int? day, int? highestFloor)
        {
            var guard = HarnessTownGuard();
            if (guard != null) return guard;
            if (day.HasValue) TownSaveVariables.SetInt(StoryPrefix + "day", day.Value);
            if (highestFloor.HasValue) TownSaveVariables.SetInt(TownReputation.HighestFloorKey, highestFloor.Value);
            return null;
        }

        // Written to the in-memory town variables only; the home adds the item the next time it loads.
        string IHarnessGame.OwnGoods(string name, out string owned)
        {
            owned = null;
            var guard = HarnessTownGuard();
            if (guard != null) return guard;
            var error = HarnessRules.ResolveName(name, HomeGoodsCatalogIds, out var id);
            if (error != null) return error;
            TownSaveVariables.SetInt(GeneralStorePurchases + "." + id, 1);
            owned = id;
            return null;
        }

        string IHarnessGame.HoldItem(string name, out string item)
        {
            item = null;
            var guard = HarnessTownGuard();
            if (guard != null) return guard;
            if (_heldTownPot || _carriedItem != null) return "Koh is already holding something";
            var error = HarnessResolveItem(name, out var entry);
            if (error != null) return error;
            _carriedItem = OffBody(BuildDebugItem(entry.kind, entry.id));
            item = entry.label;
            return null;
        }

        string IHarnessGame.SetFloor(int floor)
        {
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (floor < 1 || floor > SecondTowerTopFloor) return $"floor {floor} is outside 1..{SecondTowerTopFloor}";
            _towerRun.JumpToFloor(floor);
            _floor = _towerRun.Floor;
            BuildTowerFloor();
            _towerRun.CompleteFloorTransition();
            _message = $"Harness: {TowerFloorLabel(_floor)}.";
            return null;
        }

        string IHarnessGame.SetHp(int value)
        {
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (value < 1 || value > KohMaxHealth) return $"hp {value} is outside 1..{KohMaxHealth}";
            _health = value;
            _playerActor.Hp = StatByte(_health);
            _towerRun.SetHealth(_health);
            return null;
        }

        string IHarnessGame.SetMp(int value)
        {
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (value < 0 || value > _playerActor.MaxMp) return $"mp {value} is outside 0..{_playerActor.MaxMp}";
            _playerActor.CurrentMp = value;
            return null;
        }

        string IHarnessGame.GiveItem(string name, int amount, out string item)
        {
            item = null;
            var guard = HarnessBagGuard();
            if (guard != null) return guard;
            var error = HarnessResolveItem(name, out var entry);
            if (error != null) return error;
            var bag = CarriedInventory;
            int room = Inventory.SlotCapacity - bag.TotalItems;
            if (room < amount) return $"the bag has room for {Mathf.Max(room, 0)} more item(s), not {amount}";
            for (int i = 0; i < amount; i++) bag.AddDungeonItem(BuildDebugItem(entry.kind, entry.id));
            item = entry.label;
            return null;
        }

        string IHarnessGame.TakeItem(string name, int amount, out string item)
        {
            item = null;
            var guard = HarnessBagGuard();
            if (guard != null) return guard;
            var error = HarnessResolveItem(name, out var entry);
            if (error != null) return error;
            var bag = CarriedInventory;
            // Worn gear stays: taking it would silently unequip the player.
            var indices = new List<int>();
            var held = bag.DungeonItems;
            for (int i = held.Count - 1; i >= 0; i--)
                if (held[i].Kind == entry.kind && held[i].Subtype == entry.id && (held[i].Flags & Inventory.WornMask) == 0)
                    indices.Add(i);
            if (indices.Count < amount) return $"the bag holds {indices.Count} unworn {entry.label}, not {amount}";
            foreach (var index in indices.Take(amount)) bag.ConsumeDungeonItem(index, entry.kind);
            item = entry.label;
            return null;
        }

        private string HarnessResolveItem(string name, out (byte kind, byte id, string label) entry)
        {
            entry = default;
            var catalog = DebugItemCatalog(english: true).Where(candidate => !string.IsNullOrWhiteSpace(candidate.label)).ToList();
            var error = HarnessRules.ResolveName(name, catalog.Select(candidate => candidate.label).ToList(), out var label);
            if (error != null) return "item: " + error;
            var matches = catalog.Where(candidate => candidate.label == label).ToList();
            if (matches.Count != 1) return $"item: \"{label}\" names {matches.Count} different items";
            entry = matches[0];
            return null;
        }

        string IHarnessGame.SpawnMonster(string species, int level, (int x, int y)? near, out string spawned, out int cellX, out int cellY)
        {
            spawned = null;
            cellX = cellY = 0;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            var catalog = DebugMonsterCatalog();
            var error = HarnessRules.ResolveName(species, catalog.Select(candidate => candidate.label).ToList(), out var label);
            if (error != null) return "species: " + error;
            var entry = catalog.First(candidate => candidate.label == label);
            if (level < 1 || level > MaximumActorLevel) return $"level {level} is outside 1..{MaximumActorLevel}";
            Vector2Int cell;
            if (near is { } target)
            {
                var wanted = new Vector2Int(target.x, target.y);
                if (!InsideMap(wanted)) return $"cell ({target.x}, {target.y}) is outside the floor";
                if (DebugMonsterCellOpen(wanted) && DebugMonsterCellFree(wanted)) cell = wanted;
                else if (!TryFindDebugMonsterCell(out cell, wanted)) return "no reachable empty tile near that cell";
            }
            else if (!TryFindDebugMonsterCell(out cell)) return "no reachable empty tile is available";
            SpawnManagedCreature(cell, entry.species, levelOverride: level, allowSpawnSleep: false);
            UpdateMinimap();
            spawned = entry.label;
            cellX = cell.x;
            cellY = cell.y;
            return null;
        }

        string IHarnessGame.SetManoevaFlags14Bit(int x, int y, out int before, out int after)
        {
            before = after = 0;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;

            int index = CreatureAt(new Vector2Int(x, y));
            var actor = index >= 0 ? _creatures[index].Actor : null;
            if (actor == null || actor.Hp == 0 || actor.Species != (byte)AzureDreams.Core.MonsterSpecies.MANOEVA)
                return $"no living hostile Manoeva at cell ({x}, {y})";

            before = actor.Flags14;
            actor.Flags14 |= 0x20000000;
            after = actor.Flags14;
            return null;
        }

        string IHarnessGame.SetMonsterMp(int x, int y, int mp, out int before, out int after)
        {
            before = after = 0;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (mp < 0 || mp > ushort.MaxValue) return "mp must be an integer 0..65535";

            int index = CreatureAt(new Vector2Int(x, y));
            var actor = index >= 0 ? _creatures[index].Actor : null;
            if (actor == null || actor.Hp == 0) return $"no living hostile monster at cell ({x}, {y})";

            before = actor.MpRaw;
            actor.MpRaw = (ushort)mp;
            after = actor.MpRaw;
            return null;
        }

        string IHarnessGame.PlaceTrap(string name, (int x, int y)? cell, bool armed, out string placed, out int cellX, out int cellY)
        {
            placed = null;
            cellX = cellY = 0;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            var error = ((IHarnessGame)this).TrapInfo(name, out var info);
            if (error != null) return error;
            var effect = (TowerTrapEffect)info.Index;
            var target = cell is { } wanted ? new Vector2Int(wanted.x, wanted.y) : _playerCell;
            if (!InsideMap(target)) return $"cell ({target.x}, {target.y}) is outside the floor";
            if (!TryPlaceTrap(target, effect, armed)) return $"cell ({target.x}, {target.y}) is not open floor";
            UpdateMinimap();
            placed = info.Name;
            cellX = target.x;
            cellY = target.y;
            return null;
        }

        string IHarnessGame.JoinFamiliar(string species, int level, out string joined)
        {
            joined = null;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            var catalog = GetEggCatalog()?.species;
            if (catalog == null) return "the monster egg catalog is not loaded";
            var error = HarnessRules.ResolveName(species, catalog.Select(candidate => candidate.name).ToList(), out var name);
            if (error != null) return "species: " + error;
            var data = catalog.First(candidate => candidate.name == name);
            if (level < 1 || level > MaximumActorLevel) return $"level {level} is outside 1..{MaximumActorLevel}";
            if (_carriedFamiliar) return "put down the carried familiar first";
            var direction = new[] { Vector2Int.right, Vector2Int.up, Vector2Int.left, Vector2Int.down }
                .Cast<Vector2Int?>().FirstOrDefault(candidate => CanSummonFamiliarAt(candidate.Value, _familiarActor));
            if (direction == null) return "no free tile beside Koh";
            var definition = EggFamiliarDefinition(data.id);
            var actor = new AzureDreams.Core.ActorRecord { Species = (byte)data.id };
            if (!TryGetLevelStats(data.id, level, out var stats))
                stats = new LevelStats { level = level, hp = data.hp, mp = data.mp, atk = data.attack, def = data.defense };
            ApplyFreshStats(actor, stats);
            var hatchling = new BagFamiliar { Definition = definition, Actor = actor, Species = data.id, Temporary = true };
            _bagFamiliars.Add(hatchling);
            PutFamiliarInBag();
            ActivateBagFamiliar(hatchling);
            SummonFromBag(direction.Value);
            joined = data.name;
            return null;
        }

        string IHarnessGame.StairsCell(out int x, out int y)
        {
            x = _stairCell.x;
            y = _stairCell.y;
            return HarnessTowerGuard();
        }

        string IHarnessGame.KillEnemies(bool all, out int killed)
        {
            killed = 0;
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            var targets = Enumerable.Range(0, _creatures.Count).Where(i => _creatures[i].Health > 0).ToList();
            if (targets.Count == 0) return "no enemies on this floor";
            if (!all) targets = new List<int> { targets.OrderBy(i => TileDistance(_playerCell, _creatures[i].Cell)).First() };
            // A wait turn, then lethal hits on the damage ledger: the turn's own resolution removes them and fires the defeat handling.
            if (!TryTowerAction(Vector2Int.zero)) return "the player cannot act right now";
            foreach (var index in targets) QueueCreatureDamage(_playerActor, index, _creatures[index].Health);
            killed = targets.Count;
            return null;
        }

        // Attempts a real Koh movement step so a run can drive any of the eight directions and observe
        // the diagonal side-height gate. SideBlocked and CanStep are the synchronous decision; Moved is
        // best-effort (the turn resolves over frames, so poll state to confirm the landing cell).
        string IHarnessGame.TowerStep(int dx, int dy, out HarnessStepResult result)
        {
            result = new HarnessStepResult();
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (System.Math.Abs(dx) > 1 || System.Math.Abs(dy) > 1 || (dx == 0 && dy == 0))
                return "dx and dy must each be -1, 0 or 1, and not both 0";
            var from = _playerCell;
            var step = new Vector2Int(dx, dy);
            result.FromX = from.x;
            result.FromY = from.y;
            result.Diagonal = dx != 0 && dy != 0;
            result.SideBlocked = result.Diagonal && IsDiagonalSideBlocked(from, step);
            result.CanStep = CanTowerStep(from, step);
            TryTowerAction(step);
            result.Moved = _playerCell != from;
            result.ToX = _playerCell.x;
            result.ToY = _playerCell.y;
            return null;
        }

        string IHarnessGame.TowerAttack(int dx, int dy, out HarnessAttackResult result)
        {
            result = new HarnessAttackResult();
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (System.Math.Abs(dx) > 1 || System.Math.Abs(dy) > 1 || (dx == 0 && dy == 0))
                return "dx and dy must each be -1, 0 or 1, and not both 0";
            var step = new Vector2Int(dx, dy);
            var target = _playerCell + step;
            result.TargetX = target.x;
            result.TargetY = target.y;
            result.Diagonal = dx != 0 && dy != 0;
            result.SideBlocked = result.Diagonal && IsDiagonalSideBlocked(_playerCell, step);
            result.CreaturePresent = Enumerable.Range(0, _creatures.Count).Any(i => _creatures[i].Cell == target && _creatures[i].Health > 0);
            result.TargetFound = !result.SideBlocked && result.CreaturePresent;
            result.Consumed = TryTowerAttack(step);
            return null;
        }

        string IHarnessGame.LevelUp(string who, int delta, out HarnessLevelResult result)
        {
            result = new HarnessLevelResult();
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            if (delta == 0) return "delta must not be 0";
            if (delta < -10 || delta > 10) return "delta must be between -10 and 10";
            var actor = who != null && who.Equals("familiar", System.StringComparison.OrdinalIgnoreCase) ? _familiarActor : _playerActor;
            result.Who = actor == _familiarActor ? "familiar" : "koh";
            result.OldLevel = actor.Level;
            result.OldMaxHp = actor.MaxHp;
            int popupsBefore = CountLevelUpPopups();
            ChangeActorLevel(actor, delta);
            result.NewLevel = actor.Level;
            result.NewMaxHp = actor.MaxHp;
            result.PopupShown = CountLevelUpPopups() > popupsBefore;
            return null;
        }

        string IHarnessGame.SetSeed(int seed)
        {
            var guard = HarnessTowerGuard();
            if (guard != null) return guard;
            _towerRun.Rng.Seed = unchecked((uint)seed);
            return null;
        }

        string IHarnessGame.ItemInfo(string name, out HarnessItemInfo info)
        {
            info = null;
            var error = HarnessResolveItem(name, out var entry);
            if (error != null) return error;
            var item = new AzureDreams.Core.DungeonItemEntry(entry.id, entry.kind, 0, 0);
            info = new HarnessItemInfo
            {
                Name = entry.label,
                Kind = entry.kind,
                Id = entry.id,
                Power = Inventory.IsGear(item) ? InventoryText.Entries.First(text => text.kind == entry.kind && text.id == entry.id).gear : (int?)null,
                Resale = GiftSellPrice(item),
            };
            return null;
        }

        string IHarnessGame.MonsterInfo(string species, int level, out HarnessMonsterInfo info)
        {
            info = null;
            var catalog = DebugMonsterCatalog();
            var error = HarnessRules.ResolveName(species, catalog.Select(candidate => candidate.label).ToList(), out var label);
            if (error != null) return "species: " + error;
            var entry = catalog.First(candidate => candidate.label == label);
            if (level < 1 || level > MaximumActorLevel) return $"level {level} is outside 1..{MaximumActorLevel}";
            if (!TryGetLevelStats((int)entry.species, level, out var stats)) return $"no stats for {entry.label} at level {level}";
            info = new HarnessMonsterInfo { Species = entry.label, Level = level, Hp = stats.hp, Mp = stats.mp, Atk = stats.atk, Def = stats.def, Luck = stats.luck };
            return null;
        }

        string IHarnessGame.FloorInfo(int floor, out string[] species)
        {
            species = null;
            var onFloor = TowerEncounterTable.SpeciesOnFloor(floor);
            if (onFloor == null) return $"floor {floor} has no encounter table (1..40)";
            species = onFloor.Select(candidate => candidate.ToString()).ToArray();
            return null;
        }

        string IHarnessGame.TrapList(out HarnessTrapInfo[] traps)
        {
            traps = ((TowerTrapEffect[])System.Enum.GetValues(typeof(TowerTrapEffect))).Select(HarnessTrap).ToArray();
            return null;
        }

        string IHarnessGame.TrapInfo(string name, out HarnessTrapInfo info)
        {
            info = null;
            var traps = ((TowerTrapEffect[])System.Enum.GetValues(typeof(TowerTrapEffect))).Select(HarnessTrap).ToList();
            var names = traps.Select(trap => trap.Name).Concat(traps.Select(trap => trap.Effect)).ToList();
            var error = HarnessRules.ResolveName(name, names, out var match);
            if (error != null) return "trap: " + error;
            info = traps.First(trap => string.Equals(trap.Name, match) || string.Equals(trap.Effect, match));
            return null;
        }

        private static HarnessTrapInfo HarnessTrap(TowerTrapEffect effect) =>
            new HarnessTrapInfo { Name = TrapName(effect), Effect = effect.ToString(), Index = (int)effect };

        string IHarnessGame.FusionTraitInfo(string species, out HarnessFusionTraitInfo info)
        {
            info = null;
            var catalog = DebugMonsterCatalog();
            var error = HarnessRules.ResolveName(species, catalog.Select(candidate => candidate.label).ToList(), out var label);
            if (error != null) return "species: " + error;
            var entry = catalog.First(candidate => candidate.label == label);
            var unit = UnitProfile((int)entry.species);
            if (unit == null) return $"no unit profile for {entry.label}";
            var talents = GetProgression()?.talents ?? new TalentText[0];
            string[] Names(int mask) => talents.Where(talent => (mask & talent.talentId) != 0).Select(talent => talent.name).ToArray();
            info = new HarnessFusionTraitInfo
            {
                Species = entry.label,
                Mask = unit.talentIds,
                Traits = Names(unit.talentIds),
                Transferable = Names(unit.talentIds & ~SpeciesOnlyTraits),
            };
            return null;
        }

        string IHarnessGame.BuildingList(out HarnessBuildingInfo[] buildings)
        {
            buildings = BuildingProjects.Select(HarnessBuilding).ToArray();
            return null;
        }

        string IHarnessGame.BuildingInfo(string name, out HarnessBuildingInfo info)
        {
            info = null;
            var names = BuildingProjects.Select(project => project.Id).Concat(BuildingProjects.Select(project => project.English)).ToList();
            var error = HarnessRules.ResolveName(name, names, out var match);
            if (error != null) return "building: " + error;
            info = HarnessBuilding(BuildingProjects.First(project => project.Id == match || project.English == match));
            return null;
        }

        private static HarnessBuildingInfo HarnessBuilding(BuildingProject project) =>
            new HarnessBuildingInfo { Id = project.Id, Name = project.English, Price = project.Price };

        private bool HarnessTowerCellBlocked(Vector2Int cell) =>
            _walls.Contains(cell) || _npcCells.Contains(cell) || _creatures.Exists(creature => creature.Cell == cell) ||
            (UsesManagedTowerLayout && _towerFloorLayout != null && !_towerFloorLayout.IsWalkable(cell.x, cell.y));

        private void DrawHarnessCoordinates()
        {
            if (!_harnessCoordinates) return;
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.identity;
            var position = _player ? _player.transform.position : Vector3.zero;
            var text = _player
                ? $"{_area} floor {_floor}  cell ({_playerCell.x}, {_playerCell.y})  pos ({position.x:0.00}, {position.y:0.00}, {position.z:0.00})"
                : $"{_area} floor {_floor}  no player";
            _harnessCoordinatesStyle ??= new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0),
                normal = { textColor = Color.white },
            };
            GUI.Box(new Rect(8f, 8f, 460f, 32f), GUIContent.none);
            GUI.Label(new Rect(16f, 8f, 448f, 32f), text, _harnessCoordinatesStyle);
            GUI.matrix = matrix;
        }
    }
}
#endif

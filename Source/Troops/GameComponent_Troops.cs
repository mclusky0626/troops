using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace Troops
{
    public sealed class GameComponent_Troops : GameComponent
    {
        public const int TroopCount = 8;

        private List<TroopRecord> troops;

        public GameComponent_Troops(Game game)
        {
            EnsureInitialized();
        }

        public IReadOnlyList<TroopRecord> Troops
        {
            get
            {
                EnsureInitialized();
                return troops;
            }
        }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref troops, "troops", LookMode.Deep);
            EnsureInitialized();

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                CleanAssignments();
            }
        }

        public TroopRecord GetTroop(int index)
        {
            EnsureInitialized();
            if (index < 0 || index >= troops.Count)
            {
                return null;
            }

            return troops[index];
        }

        public int GetTroopIndex(Pawn pawn)
        {
            if (pawn == null)
            {
                return -1;
            }

            EnsureInitialized();
            for (int i = 0; i < troops.Count; i++)
            {
                if (troops[i].Contains(pawn))
                {
                    return i;
                }
            }

            return -1;
        }

        public void AssignPawn(Pawn pawn, int troopIndex)
        {
            if (!TroopsUtility.IsAssignablePawn(pawn))
            {
                return;
            }

            EnsureInitialized();
            foreach (TroopRecord troop in troops)
            {
                troop.RemovePawn(pawn);
            }

            if (troopIndex >= 0 && troopIndex < troops.Count)
            {
                troops[troopIndex].AddPawn(pawn);
            }
        }

        public int SetDrafted(int troopIndex, bool drafted)
        {
            TroopRecord troop = GetTroop(troopIndex);
            if (troop == null)
            {
                return 0;
            }

            int changed = 0;
            foreach (Pawn pawn in troop.PawnsForDisplay().ToList())
            {
                if (!TroopsUtility.CanDraftNow(pawn))
                {
                    continue;
                }

                if (pawn.drafter.Drafted != drafted)
                {
                    pawn.drafter.Drafted = drafted;
                    changed++;
                }
            }

            return changed;
        }

        public void ClearTroop(int troopIndex)
        {
            TroopRecord troop = GetTroop(troopIndex);
            if (troop != null)
            {
                troop.Clear();
            }
        }

        public void CleanAssignments()
        {
            EnsureInitialized();
            foreach (TroopRecord troop in troops)
            {
                troop.RemoveInvalidPawns();
            }

            HashSet<Pawn> seen = new HashSet<Pawn>();
            foreach (TroopRecord troop in troops)
            {
                troop.RemoveDuplicatePawns(seen);
            }
        }

        private void EnsureInitialized()
        {
            if (troops == null)
            {
                troops = new List<TroopRecord>();
            }

            for (int i = troops.Count; i < TroopCount; i++)
            {
                troops.Add(new TroopRecord(i));
            }

            for (int i = 0; i < troops.Count; i++)
            {
                troops[i].EnsureInitialized(i);
            }
        }
    }
}

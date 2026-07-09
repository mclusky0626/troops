using System.Collections.Generic;
using System.Linq;
using Verse;

namespace Troops
{
    public sealed class TroopRecord : IExposable
    {
        private int index;
        private string name;
        private List<Pawn> pawns;

        public TroopRecord()
        {
        }

        public TroopRecord(int index)
        {
            EnsureInitialized(index);
        }

        public string Name
        {
            get
            {
                EnsureInitialized(index);
                return name;
            }
            set
            {
                name = TroopsUtility.SanitizeTroopName(value, index);
            }
        }

        public int Count
        {
            get
            {
                EnsureInitialized(index);
                RemoveInvalidPawns();
                return pawns.Count;
            }
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref index, "index", 0);
            Scribe_Values.Look(ref name, "name");
            Scribe_Collections.Look(ref pawns, "pawns", LookMode.Reference);
            EnsureInitialized(index);
        }

        public void EnsureInitialized(int fallbackIndex)
        {
            if (index < 0 || index >= GameComponent_Troops.TroopCount)
            {
                index = fallbackIndex;
            }

            if (pawns == null)
            {
                pawns = new List<Pawn>();
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                name = TroopsUtility.DefaultTroopName(index);
            }
        }

        public IEnumerable<Pawn> PawnsForDisplay()
        {
            EnsureInitialized(index);
            RemoveInvalidPawns();
            return pawns;
        }

        public bool Contains(Pawn pawn)
        {
            EnsureInitialized(index);
            return pawn != null && pawns.Contains(pawn);
        }

        public void AddPawn(Pawn pawn)
        {
            EnsureInitialized(index);
            if (pawn != null && !pawns.Contains(pawn))
            {
                pawns.Add(pawn);
            }
        }

        public void RemovePawn(Pawn pawn)
        {
            EnsureInitialized(index);
            if (pawn != null)
            {
                pawns.Remove(pawn);
            }
        }

        public void Clear()
        {
            EnsureInitialized(index);
            pawns.Clear();
        }

        public void RemoveInvalidPawns()
        {
            EnsureInitialized(index);
            pawns.RemoveAll(pawn => !TroopsUtility.IsAssignablePawn(pawn));
        }

        public void RemoveDuplicatePawns(HashSet<Pawn> seen)
        {
            EnsureInitialized(index);
            pawns = pawns.Where(pawn => pawn != null && seen.Add(pawn)).ToList();
        }
    }
}

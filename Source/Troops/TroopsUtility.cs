using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace Troops
{
    public static class TroopsUtility
    {
        public static GameComponent_Troops Component
        {
            get
            {
                if (Current.Game == null)
                {
                    return null;
                }

                return Current.Game.GetComponent<GameComponent_Troops>();
            }
        }

        public static string DefaultTroopName(int index)
        {
            return "Troops_DefaultName".Translate((index + 1).Named("INDEX"));
        }

        public static string SanitizeTroopName(string value, int index)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DefaultTroopName(index);
            }

            value = value.Trim();
            if (value.Length > 24)
            {
                value = value.Substring(0, 24);
            }

            return value;
        }

        public static bool IsAssignablePawn(Pawn pawn)
        {
            return pawn != null
                && !pawn.Dead
                && pawn.Faction == Faction.OfPlayer
                && pawn.IsColonistPlayerControlled;
        }

        public static bool CanDraftNow(Pawn pawn)
        {
            return IsAssignablePawn(pawn)
                && pawn.Spawned
                && !pawn.Downed
                && pawn.drafter != null;
        }

        public static List<Pawn> AllAssignablePawns()
        {
            return PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_Colonists
                .Where(IsAssignablePawn)
                .OrderBy(pawn => pawn.LabelShort)
                .ToList();
        }

        public static string DraftStatus(Pawn pawn)
        {
            if (!CanDraftNow(pawn))
            {
                return "Troops_NotAvailable".Translate();
            }

            return pawn.drafter.Drafted
                ? "Troops_Drafted".Translate()
                : "Troops_Undrafted".Translate();
        }

        public static void Message(string key, params NamedArgument[] args)
        {
            Messages.Message(key.Translate(args), MessageTypeDefOf.TaskCompletion, false);
        }
    }
}

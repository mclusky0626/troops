using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace Troops
{
    public sealed class MainTabWindow_Troops : MainTabWindow
    {
        private const float LeftWidth = 190f;
        private const float HeaderHeight = 156f;
        private const float RowHeight = 32f;
        private const float Gap = 10f;

        private int selectedTroopIndex;
        private Vector2 memberScrollPosition;
        private Vector2 colonistScrollPosition;

        public override Vector2 RequestedTabSize
        {
            get { return new Vector2(940f, 640f); }
        }

        public override void PostOpen()
        {
            base.PostOpen();
            selectedTroopIndex = Mathf.Clamp(selectedTroopIndex, 0, GameComponent_Troops.TroopCount - 1);
        }

        public override void DoWindowContents(Rect inRect)
        {
            GameComponent_Troops component = TroopsUtility.Component;
            if (component == null)
            {
                Widgets.Label(inRect, "Troops_WindowTitle".Translate());
                return;
            }

            component.CleanAssignments();

            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 32f), "Troops_WindowTitle".Translate());
            Text.Font = GameFont.Small;

            Rect bodyRect = new Rect(inRect.x, inRect.y + 42f, inRect.width, inRect.height - 42f);
            Rect leftRect = new Rect(bodyRect.x, bodyRect.y, LeftWidth, bodyRect.height);
            Rect rightRect = new Rect(leftRect.xMax + Gap, bodyRect.y, bodyRect.width - LeftWidth - Gap, bodyRect.height);

            DrawTroopSelector(leftRect, component);
            DrawSelectedTroop(rightRect, component);
        }

        private void DrawTroopSelector(Rect rect, GameComponent_Troops component)
        {
            Widgets.DrawMenuSection(rect);

            float y = rect.y + 8f;
            for (int i = 0; i < GameComponent_Troops.TroopCount; i++)
            {
                TroopRecord troop = component.GetTroop(i);
                Rect row = new Rect(rect.x + 8f, y, rect.width - 16f, 38f);

                if (i == selectedTroopIndex)
                {
                    Widgets.DrawHighlightSelected(row);
                }
                else if (Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                }

                if (Widgets.ButtonInvisible(row))
                {
                    selectedTroopIndex = i;
                }

                string label = troop.Name + " (" + troop.Count + ")";
                Widgets.Label(new Rect(row.x + 6f, row.y + 8f, row.width - 12f, 24f), label);
                y += 42f;
            }
        }

        private void DrawSelectedTroop(Rect rect, GameComponent_Troops component)
        {
            TroopRecord troop = component.GetTroop(selectedTroopIndex);
            if (troop == null)
            {
                return;
            }

            Rect headerRect = new Rect(rect.x, rect.y, rect.width, HeaderHeight);
            Widgets.DrawMenuSection(headerRect);
            DrawHeader(headerRect.ContractedBy(10f), component, troop);

            Rect listsRect = new Rect(rect.x, headerRect.yMax + Gap, rect.width, rect.height - HeaderHeight - Gap);
            float columnWidth = (listsRect.width - Gap) / 2f;
            Rect memberRect = new Rect(listsRect.x, listsRect.y, columnWidth, listsRect.height);
            Rect colonistRect = new Rect(memberRect.xMax + Gap, listsRect.y, columnWidth, listsRect.height);

            DrawMembers(memberRect, component, troop);
            DrawColonists(colonistRect, component);
        }

        private void DrawHeader(Rect rect, GameComponent_Troops component, TroopRecord troop)
        {
            Rect nameLabelRect = new Rect(rect.x, rect.y + 2f, 70f, 28f);
            Rect nameRect = new Rect(nameLabelRect.xMax + 6f, rect.y, rect.width - 76f, 30f);
            Widgets.Label(nameLabelRect, "Troops_RenameLabel".Translate());
            troop.Name = Widgets.TextField(nameRect, troop.Name);

            Rect buttonRow = new Rect(rect.x, rect.y + 42f, rect.width, 34f);
            float buttonWidth = (buttonRow.width - Gap * 3f) / 4f;
            Rect draftRect = new Rect(buttonRow.x, buttonRow.y, buttonWidth, buttonRow.height);
            Rect undraftRect = new Rect(draftRect.xMax + Gap, buttonRow.y, buttonWidth, buttonRow.height);
            Rect selectRect = new Rect(undraftRect.xMax + Gap, buttonRow.y, buttonWidth, buttonRow.height);
            Rect clearRect = new Rect(selectRect.xMax + Gap, buttonRow.y, buttonWidth, buttonRow.height);

            if (Widgets.ButtonText(draftRect, "Troops_DraftTroop".Translate()))
            {
                int changed = component.SetDrafted(selectedTroopIndex, true);
                TroopsUtility.Message("Troops_DraftedMessage", troop.Name.Named("TROOP"), changed.Named("COUNT"));
            }

            if (Widgets.ButtonText(undraftRect, "Troops_UndraftTroop".Translate()))
            {
                int changed = component.SetDrafted(selectedTroopIndex, false);
                TroopsUtility.Message("Troops_UndraftedMessage", troop.Name.Named("TROOP"), changed.Named("COUNT"));
            }

            if (Widgets.ButtonText(selectRect, "Troops_SelectTroop".Translate()))
            {
                SelectTroop(troop);
            }

            if (Widgets.ButtonText(clearRect, "Troops_ClearTroop".Translate()))
            {
                component.ClearTroop(selectedTroopIndex);
                TroopsUtility.Message("Troops_ClearedMessage", troop.Name.Named("TROOP"));
            }

            Rect selectedButtonRow = new Rect(rect.x, rect.y + 84f, rect.width, 34f);
            float selectedButtonWidth = (selectedButtonRow.width - Gap) / 2f;
            Rect assignSelectedRect = new Rect(selectedButtonRow.x, selectedButtonRow.y, selectedButtonWidth, selectedButtonRow.height);
            Rect removeSelectedRect = new Rect(assignSelectedRect.xMax + Gap, selectedButtonRow.y, selectedButtonWidth, selectedButtonRow.height);

            if (Widgets.ButtonText(assignSelectedRect, "Troops_AssignSelected".Translate()))
            {
                int changed = AssignSelectedPawns(component, selectedTroopIndex);
                TroopsUtility.Message("Troops_AssignedSelectedMessage", troop.Name.Named("TROOP"), changed.Named("COUNT"));
            }

            if (Widgets.ButtonText(removeSelectedRect, "Troops_RemoveSelected".Translate()))
            {
                int changed = RemoveSelectedPawns(component, selectedTroopIndex);
                TroopsUtility.Message("Troops_RemovedSelectedMessage", troop.Name.Named("TROOP"), changed.Named("COUNT"));
            }

            int draftable = troop.PawnsForDisplay().Count(TroopsUtility.CanDraftNow);
            int drafted = troop.PawnsForDisplay().Count(pawn => TroopsUtility.CanDraftNow(pawn) && pawn.drafter.Drafted);
            string summary = "Troops_Summary".Translate(
                troop.Count.Named("COUNT"),
                drafted.Named("DRAFTED"),
                draftable.Named("DRAFTABLE"));
            Widgets.Label(new Rect(rect.x, rect.y + 124f, rect.width, 24f), summary);
        }

        private void DrawMembers(Rect rect, GameComponent_Troops component, TroopRecord troop)
        {
            Widgets.DrawMenuSection(rect);
            DrawColumnTitle(rect, "Troops_Members".Translate());

            List<Pawn> pawns = troop.PawnsForDisplay().ToList();
            Rect viewRect = new Rect(0f, 0f, rect.width - 16f, Mathf.Max(rect.height - 38f, pawns.Count * RowHeight + 6f));
            Rect outRect = new Rect(rect.x + 6f, rect.y + 34f, rect.width - 12f, rect.height - 40f);

            Widgets.BeginScrollView(outRect, ref memberScrollPosition, viewRect);
            if (pawns.Count == 0)
            {
                Widgets.Label(new Rect(6f, 6f, viewRect.width - 12f, 28f), "Troops_NoMembers".Translate());
            }
            else
            {
                for (int i = 0; i < pawns.Count; i++)
                {
                    DrawMemberRow(new Rect(0f, i * RowHeight, viewRect.width, RowHeight), pawns[i], component);
                }
            }

            Widgets.EndScrollView();
        }

        private void DrawColonists(Rect rect, GameComponent_Troops component)
        {
            Widgets.DrawMenuSection(rect);
            DrawColumnTitle(rect, "Troops_AllColonists".Translate());

            List<Pawn> pawns = TroopsUtility.AllAssignablePawns();
            Rect viewRect = new Rect(0f, 0f, rect.width - 16f, Mathf.Max(rect.height - 38f, pawns.Count * RowHeight + 6f));
            Rect outRect = new Rect(rect.x + 6f, rect.y + 34f, rect.width - 12f, rect.height - 40f);

            Widgets.BeginScrollView(outRect, ref colonistScrollPosition, viewRect);
            if (pawns.Count == 0)
            {
                Widgets.Label(new Rect(6f, 6f, viewRect.width - 12f, 28f), "Troops_NoColonists".Translate());
            }
            else
            {
                for (int i = 0; i < pawns.Count; i++)
                {
                    DrawColonistRow(new Rect(0f, i * RowHeight, viewRect.width, RowHeight), pawns[i], component);
                }
            }

            Widgets.EndScrollView();
        }

        private void DrawColumnTitle(Rect rect, string title)
        {
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(rect.x + 10f, rect.y + 6f, rect.width - 20f, 28f), title);
            Text.Font = GameFont.Small;
        }

        private void DrawMemberRow(Rect row, Pawn pawn, GameComponent_Troops component)
        {
            if (Mouse.IsOver(row))
            {
                Widgets.DrawHighlight(row);
            }

            float removeWidth = 58f;
            float selectWidth = 58f;
            Rect labelRect = new Rect(row.x + 6f, row.y + 5f, row.width - removeWidth - selectWidth - 124f, 24f);
            Rect statusRect = new Rect(labelRect.xMax + 4f, row.y + 5f, 92f, 24f);
            Rect selectRect = new Rect(statusRect.xMax + 4f, row.y + 3f, selectWidth, 26f);
            Rect removeRect = new Rect(selectRect.xMax + 4f, row.y + 3f, removeWidth, 26f);

            Widgets.Label(labelRect, pawn.LabelShort);
            Widgets.Label(statusRect, TroopsUtility.DraftStatus(pawn));

            if (Widgets.ButtonText(selectRect, "Troops_Select".Translate()))
            {
                SelectPawn(pawn);
            }

            if (Widgets.ButtonText(removeRect, "Troops_Remove".Translate()))
            {
                component.AssignPawn(pawn, -1);
            }
        }

        private void DrawColonistRow(Rect row, Pawn pawn, GameComponent_Troops component)
        {
            if (Mouse.IsOver(row))
            {
                Widgets.DrawHighlight(row);
            }

            int troopIndex = component.GetTroopIndex(pawn);
            string troopName = troopIndex >= 0
                ? component.GetTroop(troopIndex).Name
                : "Troops_Unassigned".Translate();

            float assignWidth = 58f;
            Rect labelRect = new Rect(row.x + 6f, row.y + 5f, row.width - assignWidth - 130f, 24f);
            Rect troopRect = new Rect(labelRect.xMax + 4f, row.y + 5f, 98f, 24f);
            Rect assignRect = new Rect(troopRect.xMax + 4f, row.y + 3f, assignWidth, 26f);

            Widgets.Label(labelRect, pawn.LabelShort);
            Widgets.Label(troopRect, troopName);

            bool alreadyAssigned = troopIndex == selectedTroopIndex;
            if (alreadyAssigned)
            {
                GUI.color = Widgets.InactiveColor;
            }

            if (Widgets.ButtonText(assignRect, "Troops_Assign".Translate()) && !alreadyAssigned)
            {
                component.AssignPawn(pawn, selectedTroopIndex);
            }

            GUI.color = Color.white;
        }

        private void SelectTroop(TroopRecord troop)
        {
            Find.Selector.ClearSelection();
            foreach (Pawn pawn in troop.PawnsForDisplay())
            {
                if (pawn != null && pawn.Spawned)
                {
                    Find.Selector.Select(pawn);
                }
            }
        }

        private void SelectPawn(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned)
            {
                return;
            }

            Find.Selector.ClearSelection();
            Find.Selector.Select(pawn);
        }

        private int AssignSelectedPawns(GameComponent_Troops component, int troopIndex)
        {
            int changed = 0;
            foreach (Pawn pawn in SelectedAssignablePawns())
            {
                if (component.GetTroopIndex(pawn) != troopIndex)
                {
                    component.AssignPawn(pawn, troopIndex);
                    changed++;
                }
            }

            return changed;
        }

        private int RemoveSelectedPawns(GameComponent_Troops component, int troopIndex)
        {
            int changed = 0;
            foreach (Pawn pawn in SelectedAssignablePawns())
            {
                if (component.GetTroopIndex(pawn) == troopIndex)
                {
                    component.AssignPawn(pawn, -1);
                    changed++;
                }
            }

            return changed;
        }

        private IEnumerable<Pawn> SelectedAssignablePawns()
        {
            return Find.Selector.SelectedObjectsListForReading
                .OfType<Pawn>()
                .Where(TroopsUtility.IsAssignablePawn)
                .Distinct()
                .ToList();
        }
    }
}

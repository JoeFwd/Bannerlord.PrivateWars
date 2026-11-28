using System.Linq;
using System.Reflection;
using Bannerlord.PrivateWars.DI;
using Bannerlord.PrivateWars.Domain.Model;
using Harmony.DependencyInjection.Patches;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;

namespace Bannerlord.PrivateWars.Patches
{
    // Vanilla puts every fief taken by siege to a kingdom claimant vote. A war fief changing hands
    // between the two sides of a private war is the war's business: it stays with the owner
    // PrivateWarSiegeOwnerPatch names, with no vote. Every other fief is voted on as in vanilla.
    public class PrivateWarClaimantVotePatch : IPatch
    {
        public MethodInfo TargetMethod => PrivateWarHarmonyPatchTargets.ClaimantOnSettlementOwnerChanged();

        public MethodInfo? PatchMethod => AccessTools.Method(typeof(PrivateWarClaimantVotePatch), nameof(SkipVote));

        public PatchType PatchType => PatchType.Prefix;

        private static void SkipVote(Settlement settlement, ref bool openToClaim, Hero newOwner, Hero oldOwner)
        {
            var wars = PrivateWarsServices.PrivateWars;
            var sides = PrivateWarsServices.Sides;
            var newClanId = newOwner?.Clan?.StringId;
            var oldClanId = oldOwner?.Clan?.StringId;
            if (wars is null || sides is null || newClanId is null || oldClanId is null) return;

            bool changedSides = wars.GetAll().Any(war =>
                war.Status == PrivateWarStatus.Active
                && war.IsWarFief(settlement.StringId)
                && sides.ResolveSide(newClanId, war) is { } newSide
                && sides.ResolveSide(oldClanId, war) is { } oldSide
                && newSide != oldSide);
            if (!changedSides) return;

            openToClaim = false;
            // A vote still owed from an earlier capture would otherwise be raised on the next daily tick.
            if (settlement.Town is not null) settlement.Town.IsOwnerUnassigned = false;
        }
    }
}

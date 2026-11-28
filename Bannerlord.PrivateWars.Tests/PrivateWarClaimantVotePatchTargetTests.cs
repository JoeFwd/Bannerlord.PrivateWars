using Bannerlord.PrivateWars.Patches;
using Xunit;

namespace Bannerlord.PrivateWars.Tests;

public class PrivateWarClaimantVotePatchTargetTests
{
    [Fact]
    public void ResolvesTheVanillaClaimantOwnerChangeHandler()
        => Assert.NotNull(PrivateWarHarmonyPatchTargets.ClaimantOnSettlementOwnerChanged());
}

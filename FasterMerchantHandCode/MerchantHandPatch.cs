using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace FasterMerchantHand.FasterMerchantHandCode;

[HarmonyPatch(typeof(NMerchantHand), nameof(NMerchantHand.StopPointing))]
public class MerchantHandStopPointingPatch
{
    public static void Prefix(ref float lingerTime)
    {
        lingerTime = 0.25f;
    }
}

using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace LetMeRightClick.Patches;

internal sealed class ItemUiContext_GetItemContextInteractions_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(ItemUiContext)
            .GetMethod(nameof(ItemUiContext.ShowContextMenu));
    }

    [PatchPrefix]
    private static bool Prefix(ItemUiContext __instance, ItemContext itemContext, Vector2 position)
    {
        __instance._currentContextInteractions = __instance.GetItemContextInteractions(itemContext);

        if (__instance._currentContextInteractions.AllInteractions.Contains(EItemInfoButton.AddOffer))
        {
            var ragFair = __instance.Session.RagFair;
            if (ragFair != null && ragFair.Available)
            {
                var myOffersCount = ragFair.MyOffersCount;
                var maxOffersCount = ragFair.MaxOffersCount;
                __instance._contextMenuCustomNames[EItemInfoButton.AddOffer] = string.Format("AddOfferButton{0}/{1}".Localized(), myOffersCount, maxOffersCount);
            }
        }

        __instance.ContextMenu.Show(
            position,
            __instance._currentContextInteractions,
            __instance._contextMenuCustomNames,
            itemContext.Item);

        return false;
    }
}
using System.Linq;
using System.Reflection;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace LetMeRightClick.Patches;

internal sealed class ItemUiContext_GetItemContextInteractions_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu));
    }

    // SPT 5.0 is IL2CPP, so the old transpiler that stripped the search guard cannot run.
    // When a search is in progress, skip the vanilla early-out and open the menu ourselves.
    [PatchPrefix]
    public static bool Prefix(ItemUiContext __instance, ItemContext itemContext, Vector2 position)
    {
        if (__instance?._itemController?.SearchController is not IPlayerSearchController playerSearchController)
        {
            return true;
        }

        if (playerSearchController.SearchOperations == null || !playerSearchController.SearchOperations.Any())
        {
            return true;
        }

        var interactions = __instance.GetItemContextInteractions(itemContext);
        if (interactions?.AllInteractions != null && interactions.AllInteractions.Contains(EItemInfoButton.AddOffer))
        {
            RagFair ragFair = __instance.Session?.RagFair;
            if (ragFair != null && ragFair.Available)
            {
                __instance._contextMenuCustomNames[EItemInfoButton.AddOffer] =
                    string.Format("AddOfferButton{0}/{1}".Localized(null), ragFair.MyOffersCount, ragFair.MaxOffersCount);
            }
        }

        __instance.ContextMenu.Show(position, interactions, __instance._contextMenuCustomNames, itemContext.Item);
        return false;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using Lethe.Patches;

namespace ElysiaPlugin
{
    internal class RachamielEgoGift : MonoBehaviour
    {
        internal static bool Enabled(BattleUnitModel u) => u != null && u.IsFaction(UNIT_FACTION.PLAYER) && Dungeon.DungeonProgressManager.IsMirrorDungeon && Dungeon.DungeonProgressManager.HasEGOGift(9281);

        public static void Setup(Harmony harmony)
        {
            ClassInjector.RegisterTypeInIl2Cpp<RachamielEgoGift>();
            harmony.PatchAll(typeof(RachamielEgoGift));
        }

        [HarmonyPatch(typeof(BattleUnitModel), nameof(BattleUnitModel.OnStageStart))]
        [HarmonyPostfix]
        private static void Postfix_BattleUnitModel_OnStageStart(BATTLE_EVENT_TIMING timing, BattleUnitModel __instance)
        {
            if (Enabled(__instance) && __instance._participateOrder == 1)
            {
                __instance.AddBuff_NonGiver(Lethe.EnumInjections.CustomBuffs.ParseBuffUniqueKeyword("ElysiaAmuletOfSinPersonality"), 2, 0, 0, ABILITY_SOURCE_TYPE.EGO_GIFT, timing, null, out _, out _, out _, out _);
            }
        }

        //[HarmonyPatch(typeof(EGOGiftAbility), nameof(EGOGiftAbility.OnStageStart))]
        //[HarmonyPostfix]
        //private static void Postfix_BattleUnitModel_OnRoundStart_After_Event(BATTLE_EVENT_TIMING timing, EGOGiftAbility __instance)
        //{
        //    if (Dungeon.DungeonProgressManager.IsMirrorDungeon && Dungeon.DungeonProgressManager.HasEGOGift(9281))
        //    {
        //        Il2CppSystem.Collections.Generic.List<UnitDataModel> unitList = __instance._targetUnits

        //        foreach (UnitDataModel unit in unitList)
        //        {
        //            return;
        //        }


        //    }
        //}
    }
}

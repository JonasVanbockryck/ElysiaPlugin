using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace ElysiaPlugin
{
    internal class ElysiaIroSPPatch : MonoBehaviour
    {
        public static void Setup(Harmony harmony)
        {
            ClassInjector.RegisterTypeInIl2Cpp<ElysiaIroSPPatch>();
            harmony.PatchAll(typeof(ElysiaIroSPPatch));
        }

        [HarmonyPatch(typeof(SkillModel), nameof(SkillModel.GetCoinProb), new Type[] { typeof(BattleUnitModel), typeof(CoinModel), typeof(float), typeof(BattleActionModel) })]
        [HarmonyPostfix]
        private static void Postfix_SkillModel_GetProb(
           BattleUnitModel unit,
           CoinModel coinOrNull,
           float defaultProb,
           BattleActionModel actionOrNull,
           ref float __result, SkillModel __instance)
        {

            bool IroHasPassive = unit._passiveDetail.HasPassive(11891009);
            bool IroHasPassive2 = unit._passiveDetail.HasPassive(11891008);

            if (IroHasPassive || IroHasPassive2)
            {
                __result = 0.5f;
            }
        }

    }
}

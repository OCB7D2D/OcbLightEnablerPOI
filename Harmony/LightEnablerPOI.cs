using System.Reflection;
using HarmonyLib;

public class OcbLightEnabledPOI : IModApi
{

    public void InitMod(Mod mod)
    {
        Log.Out("[OcbLightEnablerPOI] OCB Harmony Patch: " + GetType().ToString());
        Harmony harmony = new Harmony(GetType().ToString());
        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    [HarmonyPatch(typeof(BlockLight))]
    [HarmonyPatch("GetBlockActivationCommands")]
    public class BlockLight_GetBlockActivationCommands
    {
        static void Postfix(
            WorldBase _world,
            // BlockActivationCommand[] ___cmds,
            ref BlockActivationCommand[] __result)
        {
            // Use regular code for editor
            if (_world.IsEditor()) return;
            if (__result == null) return;
            for (int i = 0; i < __result.Length; i++)
            {
                if (__result[i].text == "light" ||
                    __result[i].eventName == "light")
                {
                    __result[i].enabled = true;
                    break;
                }
            }
        }
    }

    [HarmonyPatch(typeof(BlockLight))]
    [HarmonyPatch("GetActivationText")]
    public class BlockLight_GetActivationText
    {
        static bool Prefix(
            WorldBase _world,
            BlockValue _blockValue,
            EntityAlive _entityFocusing,
            ref string __result)
        {
            // Use regular code for editor
            if (_world.IsEditor()) return true;
            EntityPlayerLocal player = _entityFocusing as EntityPlayerLocal;
            if (player == null) return true;
            PlayerActionsLocal playerInput = player.playerInput;
            if (playerInput == null) return true;
            string str = playerInput.Activate.GetBindingXuiMarkupString() + playerInput.PermanentActions.Activate.GetBindingXuiMarkupString();
            __result = (_blockValue.meta & 2) != 0 ? string.Format(Localization.Get("useSwitchLightOff"), str) : string.Format(Localization.Get("useSwitchLightOn"), str);
            return false;
        }
    }

    [HarmonyPatch(typeof(BlockLight))]
    [HarmonyPatch("OnBlockActivated")]
    public class BlockLight_OnBlockActivated
    {
        static bool Prefix(
            BlockLight __instance,
            string _commandName,
            WorldBase _world,
            Vector3i _blockPos,
            BlockValue _blockValue,
            ref bool __result)
        {
            if (!_world.IsEditor() && _commandName == "light")
            {
                __result = __instance.updateLightState(
                    _world, _blockPos, _blockValue, true, false);
                return false;
            }
            return true;
        }
    }

}

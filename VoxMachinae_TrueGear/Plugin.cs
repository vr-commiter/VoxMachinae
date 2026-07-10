using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using MyTrueGear;
using UnityEngine;
using VoxClient;

namespace VoxMachinae_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static TrueGearMod _TrueGear;

    private static bool isShieldPlaying = false;
    private static bool lastGrounded = true;
    private static bool isDeath = false;
    private static float shieldPlayingTime = 0;
    private static float impactTime = 0;
    private static float jetTime = 0;
    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CharacterModel.Hand), "Grab")]
    private static void CharacterModelHand_Grab_Postfix(CharacterModel.Hand __instance)
    {
        Log.LogInfo("---------------------------------------------");
        if (__instance.rightHand)
        {
            Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
        }
        else
        {
            Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MechControl), "VibrateLeftHand")]
    private static void MechControl_VibrateLeftHand_Postfix(MechControl __instance, float lowValue, float highValue)
    {
        if (lowValue == 0f && highValue == 0f)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("LeftHandVibrate");
        _TrueGear.Play("LeftHandVibrate");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MechControl), "VibrateRightHand")]
    private static void MechControl_VibrateRightHand_Postfix(MechControl __instance, float lowValue, float highValue)
    {
        if (lowValue == 0f && highValue == 0f)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("RightHandVibrate");
        _TrueGear.Play("RightHandVibrate");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Weapon), "MuzzleFx")]
    private static void Weapon_MuzzleFx_Postfix(Weapon __instance, Vector3 muzzlePosition, EntityInstance entity)
    {
        if (EntityManager.playerEntity == null || __instance.sourceEntityId != EntityManager.playerEntity.uniqueId)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Vector3 local = entity.transform.InverseTransformPoint(muzzlePosition);
        if (__instance.data.attachmentType == SlotType.MountType.Melee)
        {
            Log.LogInfo("MeleeSlotFire");
            _TrueGear.Play("MeleeSlotFire");
        }
        else if (local.x > 3f)
        {
            if (__instance.data.weaponStyle == WeaponData.WeaponStyle.Laser)
            {
                if (__instance.data.attachmentType == SlotType.MountType.WeaponLarge)
                {
                    Log.LogInfo("RightSideLargeLaserFire");
                    _TrueGear.Play("RightSideLargeLaserFire");
                }
                else
                {
                    Log.LogInfo("RightSideSamllLaserFire");
                    _TrueGear.Play("RightSideSamllLaserFire");
                }
            }
            else
            {
                Log.LogInfo("RightSideWeaponFire");
                _TrueGear.Play("RightSideWeaponFire");
            }
        }
        else if (local.x < -3f)
        {
            if (__instance.data.weaponStyle == WeaponData.WeaponStyle.Laser)
            {
                if (__instance.data.attachmentType == SlotType.MountType.WeaponLarge)
                {
                    Log.LogInfo("LeftSideLargeLaserFire");
                    _TrueGear.Play("LeftSideLargeLaserFire");
                }
                else
                {
                    Log.LogInfo("LeftSideSamllLaserFire");
                    _TrueGear.Play("LeftSideSamllLaserFire");
                }
            }
            else
            {
                Log.LogInfo("LeftSideWeaponFire");
                _TrueGear.Play("LeftSideWeaponFire");
            }
        } 
        else
        {
            if (__instance.data.weaponStyle == WeaponData.WeaponStyle.Laser)
            {
                if (__instance.data.attachmentType == SlotType.MountType.WeaponLarge)
                {
                    Log.LogInfo("MiddleLargeLaserFire");
                    _TrueGear.Play("MiddleLargeLaserFire");
                }
                else
                {
                    Log.LogInfo("MiddleSamllLaserFire");
                    _TrueGear.Play("MiddleSamllLaserFire");
                }
            }
            else
            {
                Log.LogInfo("MiddleWeaponFire");
                _TrueGear.Play("MiddleWeaponFire");
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EntityInstance), "UpdateJumpJet")]
    private static void EntityInstance_UpdateJumpJet_Postfix(EntityInstance __instance, bool jump, bool alternateJump, bool turnLeft, bool turnRight)
    {
        if (__instance.IsBot())
        {
            return;
        }
        if (EntityManager.playerEntity == null || __instance.uniqueId != EntityManager.playerEntity.uniqueId)
        {
            return;
        }
        if (__instance.grounded && !lastGrounded)
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("Landing");
            _TrueGear.Play("Landing");
        }
        lastGrounded = __instance.grounded;
        if (!jump)
        {
            return;
        }
        if (Time.time - jetTime < 0.08f)
        {
            return;
        }
        jetTime = Time.time;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("JumpJet");
        _TrueGear.Play("JumpJet");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EntityInstance), "UpdateCockpitJet")]
    private static void EntityInstance_UpdateCockpitJet_Postfix(EntityInstance __instance, bool jump)
    {
        if (!jump)
        {
            return;
        }
        if (__instance.IsBot())
        {
            return;
        }
        if (EntityManager.playerEntity == null || __instance.uniqueId != EntityManager.playerEntity.uniqueId)
        {
            return;
        }
        if (Time.time - jetTime < 0.08f)
        {
            return;
        }
        jetTime = Time.time;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("CockpitJet");
        _TrueGear.Play("CockpitJet");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Projectile), "Impact")]
    private static void Projectile_Impact_Postfix(Projectile __instance, int entityId, string impactEffect)
    {
        if (!EntityManager.playerEntityExists) return;
        if (entityId != EntityManager.playerEntity.uniqueId) return;  // 只处理打到我的
        if (Time.time - impactTime < 0.2f) return;
        impactTime = Time.time;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("DefaultDamage");
        _TrueGear.Play("DefaultDamage");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(EntityInstance), "SetDead")]
    private static void EntityInstance_SetDead_Postfix(EntityInstance __instance, bool value)
    {
        if (__instance.IsBot())
        {
            return;
        }
        if (EntityManager.playerEntity == null || __instance.uniqueId != EntityManager.playerEntity.uniqueId)
        {
            return;
        }
        if (isDeath != value && value)
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("PlayerDeath");
            _TrueGear.Play("PlayerDeath");
        }
        isDeath = value;
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Cockpit), "Update")]
    private static void Cockpit_Update_Postfix(Cockpit __instance)
    {
        if (__instance.blastShieldAnimToggle.isPlaying)
        {
            if (Time.time - shieldPlayingTime < 0.12f)
            {
                return;
            }
            shieldPlayingTime = Time.time;
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("BlastShieldMoving");
            _TrueGear.Play("BlastShieldMoving");
        }
        if(isShieldPlaying != __instance.blastShieldAnimToggle.isPlaying && !__instance.blastShieldAnimToggle.isPlaying)
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("BlastShieldEndMove");
            _TrueGear.Play("BlastShieldEndMove");
        }
        isShieldPlaying = __instance.blastShieldAnimToggle.isPlaying;
    }





}

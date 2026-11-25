
using System;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Networking;
using HarmonyLib;
using LaunchPadBooster.Utils;

namespace LaunchPadBooster.Networking;

// ready for networking changes a future game update may bring. on the current game none of this matches and nothing changes

internal static class GameJoinReplay
{
  private static readonly Func<Client> getTarget;
  private static readonly Func<Client, NetworkChannel, byte[], int, object, bool> holdMessage;

  static GameJoinReplay()
  {
    var type = typeof(NetworkManager).Assembly.GetType("Assets.Scripts.JoinReplay");
    if (type != null
        && CompatUtils.TryMakeDelegate(type, "get_Target", out Func<Client> target)
        && CompatUtils.TryMakeDelegate(type, "HoldMessage", out Func<Client, NetworkChannel, byte[], int, object, bool> hold))
    {
      getTarget = target;
      holdMessage = hold;
    }
  }

  internal static Client Target => getTarget?.Invoke();

  internal static bool Hold(Client client, ReadOnlySpan<byte> data)
  {
    var copy = data.ToArray();
    return holdMessage(client, ModNetworking.BoosterNetworkChannel, copy, copy.Length, null);
  }
}

internal partial class ModNetworking
{
  private static partial class Patches
  {
    [HarmonyPatch]
    static class WriteState
    {
      static MethodBase TargetMethod() =>
        typeof(FragmentHandler).GetMethod("WriteStateCommon", BindingFlags.Static | BindingFlags.NonPublic)
        ?? typeof(FragmentHandler).GetMethod("WriteStateImmediate", BindingFlags.Static | BindingFlags.NonPublic);

      [HarmonyPrefix]
      static void Prefix(RocketBinaryWriter writer) => WriteUpdatePrefix(writer);
    }
  }
}

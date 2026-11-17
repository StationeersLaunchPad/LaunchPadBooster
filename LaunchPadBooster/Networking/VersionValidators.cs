
using System.Text.RegularExpressions;

namespace LaunchPadBooster.Networking;

public static class VersionValidators
{
  public static IVersionValidator Exact(Mod mod) => new DefaultVersionValidator(mod);
  public static IVersionValidator SameMajor(Mod mod) => new PrefixVersionValidator(mod, 1);
  public static IVersionValidator SameMinor(Mod mod) => new PrefixVersionValidator(mod, 2);
}

internal class PrefixVersionValidator(Mod mod, int parts) : IVersionValidator
{
  private static readonly Regex VersionRegex = new(@"^[vV]?(\d+)(?:\.(\d+))?");

  public bool ValidateVersion(string version)
  {
    var local = Parse(mod.ID.Version);
    var remote = Parse(version);
    if (local == null || remote == null)
      return version == mod.ID.Version;
    for (var i = 0; i < parts; i++)
      if (local[i] != remote[i])
        return false;
    return true;
  }

  private static long[] Parse(string version)
  {
    var match = VersionRegex.Match(version?.Trim() ?? "");
    if (!match.Success)
      return null;
    return [
      long.Parse(match.Groups[1].Value),
      match.Groups[2].Success ? long.Parse(match.Groups[2].Value) : 0,
    ];
  }
}

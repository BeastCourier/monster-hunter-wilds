using System.Diagnostics;

namespace MonsterHunterWildsTrainer.Trainer;

internal static class Memory
{
    internal static bool Find() => Process.GetProcessesByName("monster").Length > 0;
}

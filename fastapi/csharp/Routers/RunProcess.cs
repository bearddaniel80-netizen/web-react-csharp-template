using System.Diagnostics;

namespace WebApp.Routers;

public static class RunProcess
{
    // command: ["program", "arg1", "arg2"]
    public static async Task<string> RunQuery(IReadOnlyList<string> command)
    {
        try
        {
            var psi = new ProcessStartInfo(command[0])
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            foreach (var arg in command.Skip(1))
                psi.ArgumentList.Add(arg); // no shell, so no injection

            using var proc = Process.Start(psi)!;
            var stdout = await proc.StandardOutput.ReadToEndAsync();
            await proc.WaitForExitAsync();
            return stdout;
        }
        catch
        {
            return string.Join(" ", command);
        }
    }
}
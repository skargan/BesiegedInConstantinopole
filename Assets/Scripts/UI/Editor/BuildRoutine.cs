using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildRoutine
{
    [MenuItem("Build/Routine Windows Player")]
    public static void Build()
    {
        const string output = "Builds/Routine/Saving Constantinople.exe";
        string company = PlayerSettings.companyName;
        try
        {
            PlayerSettings.companyName = "AF Routine Tests";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = output,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Routine Windows build failed.");
            var boot = Path.ChangeExtension(output, null) + "_Data/boot.config";
            if (File.ReadLines(boot).Any(line => line.StartsWith("player-connection-")))
                throw new InvalidOperationException("Unexpected Unity PlayerConnection configuration.");
        }
        finally
        {
            PlayerSettings.companyName = company;
        }
    }
}

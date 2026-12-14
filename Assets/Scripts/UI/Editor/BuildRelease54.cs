#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildRelease54
{
    public static void Build()
    {
        SaveGameTests.Run();
        WarTheatre.Validate(WarTheatre.Data);
        PhasedAssaultTests.Verify();
        ValidateStory.Run();
        PlayerSettings.productName=GameIdentity.Title;
        PlayerSettings.bundleVersion="54";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
            locationPathName="Builds/Version-54/Saving Constantinople.exe",
            target=BuildTarget.StandaloneWindows64,
            options=BuildOptions.None
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new InvalidOperationException("Version 54 Windows build failed.");
    }
}
#endif

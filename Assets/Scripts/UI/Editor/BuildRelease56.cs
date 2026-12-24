#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildRelease56
{
    public static void Build()
    {
        SaveGameTests.Run();
        WarTheatre.Validate(WarTheatre.Data);
        PhasedAssaultTests.Verify();
        ValidateStory.Run();
        PlayerSettings.productName=GameIdentity.Title;
        PlayerSettings.bundleVersion="56";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
            locationPathName="Builds/Version-56/Saving Constantinople.exe",
            target=BuildTarget.StandaloneWindows64,
            options=BuildOptions.None
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new InvalidOperationException("Version 56 Windows build failed.");
    }
}
#endif

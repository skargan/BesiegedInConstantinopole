#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildRelease52
{
    public static void VerifyAndBuild()
    {
        Build();
        string company=PlayerSettings.companyName;
        try {
            PlayerSettings.companyName="AF Headless Test";
            var qa=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
                locationPathName="output/Release52QA/Saving Constantinople.exe",
                target=BuildTarget.StandaloneWindows64,
                extraScriptingDefines=new[]{"DEVELOPMENT_BUILD"}, options=BuildOptions.None
            });
            if(qa.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("V52 QA export failed.");
        } finally {PlayerSettings.companyName=company;}
    }

    public static void Build()
    {
        SaveGameTests.Run();
        WarTheatre.Validate(WarTheatre.Data);
        PhasedAssaultTests.Verify();
        ValidateStory.Run();
        PlayerSettings.productName=GameIdentity.Title;
        PlayerSettings.bundleVersion="52";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
            locationPathName="Builds/Version-52/Saving Constantinople.exe",
            target=BuildTarget.StandaloneWindows64,
            options=BuildOptions.None
        });
        if(report.summary.result!=BuildResult.Succeeded)
            throw new InvalidOperationException("Version 52 Windows build failed.");
    }
}
#endif

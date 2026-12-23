#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildEndgameQA
{
    public static void VerifyAndBuild()
    {

        string company=PlayerSettings.companyName;
        try {
            PlayerSettings.companyName="AF Headless Test";
            var qa=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(scene=>scene.enabled).Select(scene=>scene.path).ToArray(),
                locationPathName="output/Winter54/Saving Constantinople.exe",
                target=BuildTarget.StandaloneWindows64,
                extraScriptingDefines=new[]{"DEVELOPMENT_BUILD"}, options=BuildOptions.None
            });
            if(qa.summary.result!=BuildResult.Succeeded)throw new InvalidOperationException("Endgame QA export failed.");
        } finally {PlayerSettings.companyName=company;}
    }

}
#endif

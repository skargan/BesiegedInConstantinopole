#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class PlayerTextEncodingCheck : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        Validate();
    }

    public static void Validate()
    {
        CheckFiles("Assets/Scripts", "*.cs");
        CheckFiles("Assets/Resources", "*.json");
        CheckFiles("Assets/Yarn", "*.yarn");
    }

    static void CheckFiles(string folder, string pattern)
    {
        foreach (string file in Directory.EnumerateFiles(folder, pattern, SearchOption.AllDirectories))
        {
            string[] lines = File.ReadAllLines(file);
            for (int line = 0; line < lines.Length; line++)
            {
                // UTF-8 bytes for the middle dot misread as Windows-1252.
                if (lines[line].IndexOf("\u00C2\u00B7", StringComparison.Ordinal) >= 0)
                    throw new BuildFailedException(
                        $"{file}:{line + 1} contains a corrupted middle dot. Restore the separator and save as UTF-8.");
            }
        }
    }
}
#endif

using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace CookingJourney.Editor
{
    /// <summary>Makes a playable Windows copy in the Builds folder, which git ignores.</summary>
    public static class WindowsBuild
    {
        private const string OutputPath = "Builds/Windows/CookingJourney.exe";

        [MenuItem("Cooking Journey/Build for Windows")]
        public static void Run()
        {
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"The build failed with {report.summary.totalErrors} errors");
        }
    }
}

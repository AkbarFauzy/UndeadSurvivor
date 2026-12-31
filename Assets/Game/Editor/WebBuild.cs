using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Roguelike.EditorTools
{
    // Makes the web version in Builds/Web. It only writes files there and never publishes anything.
    // Command line: Unity -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod Roguelike.EditorTools.WebBuild.Build
    public static class WebBuild
    {
        private const string Folder = "Builds/Web";

        [MenuItem("Tools/Build for the web")]
        public static void Build()
        {
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = Folder,
                target = BuildTarget.WebGL,
                targetGroup = BuildTargetGroup.WebGL,
            };
            BuildSummary summary = BuildPipeline.BuildPlayer(options).summary;
            Debug.Log($"Web build: {summary.result}, {summary.totalErrors} errors, {summary.outputPath}");
            if (Application.isBatchMode && summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}

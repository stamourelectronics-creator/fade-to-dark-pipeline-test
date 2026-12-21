#if UNITY_CLOUD_BUILD
using UnityEngine;

public static class CloudBuildHooks
{
    public static void PreExport(UnityEngine.CloudBuild.BuildManifestObject manifest)
    {
        Debug.Log("[PipelineTest] PreExport running");
    }

    public static void PostExport(string exportPath)
    {
        Debug.Log("[PipelineTest] PostExport: exported Xcode project at " + exportPath);
    }
}
#endif

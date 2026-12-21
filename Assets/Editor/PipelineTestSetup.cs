using UnityEditor;
using UnityEditor.Build;

[InitializeOnLoad]
public static class PipelineTestSetup
{
    static PipelineTestSetup()
    {
        PlayerSettings.companyName = "FadeToDarkTest";
        PlayerSettings.productName = "Pipeline Test";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.fadetodarktest.pipeline");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.iOS.targetOSVersionString = "15.0";
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/PipelineTest.unity", true)
        };
    }
}

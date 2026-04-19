using UnrealBuildTool;
using System.Collections.Generic;

public class UE5DevAgentEditorTarget : TargetRules
{
    public UE5DevAgentEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;
        DefaultBuildSettings = BuildSettingsVersion.V2;
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
        ExtraModuleNames.Add("UE5DevAgent");
        ExtraModuleNames.Add("UE5DevAgentEditor");
    }
}

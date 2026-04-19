using UnrealBuildTool;
using System.Collections.Generic;

public class UE5DevAgentTarget : TargetRules
{
    public UE5DevAgentTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V2;
        IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
        ExtraModuleNames.Add("UE5DevAgent");
    }
}

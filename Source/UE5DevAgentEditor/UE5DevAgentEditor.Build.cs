using UnrealBuildTool;

public class UE5DevAgentEditor : ModuleRules
{
    public UE5DevAgentEditor(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

        PublicDependencyModuleNames.AddRange(
            new string[]
            {
                "Core",
                "CoreUObject",
                "Engine",
                "UnrealEd",
                "UE5DevAgent"
            }
        );
    }
}

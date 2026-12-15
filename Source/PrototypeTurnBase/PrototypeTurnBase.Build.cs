// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class PrototypeTurnBase : ModuleRules
{
	public PrototypeTurnBase(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"PrototypeTurnBase",
			"PrototypeTurnBase/Variant_Platforming",
			"PrototypeTurnBase/Variant_Platforming/Animation",
			"PrototypeTurnBase/Variant_Combat",
			"PrototypeTurnBase/Variant_Combat/AI",
			"PrototypeTurnBase/Variant_Combat/Animation",
			"PrototypeTurnBase/Variant_Combat/Gameplay",
			"PrototypeTurnBase/Variant_Combat/Interfaces",
			"PrototypeTurnBase/Variant_Combat/UI",
			"PrototypeTurnBase/Variant_SideScrolling",
			"PrototypeTurnBase/Variant_SideScrolling/AI",
			"PrototypeTurnBase/Variant_SideScrolling/Gameplay",
			"PrototypeTurnBase/Variant_SideScrolling/Interfaces",
			"PrototypeTurnBase/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}

// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Dimension_Shift : ModuleRules
{
	public Dimension_Shift(ReadOnlyTargetRules Target) : base(Target)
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
			"Dimension_Shift",
			"Dimension_Shift/Variant_Platforming",
			"Dimension_Shift/Variant_Platforming/Animation",
			"Dimension_Shift/Variant_Combat",
			"Dimension_Shift/Variant_Combat/AI",
			"Dimension_Shift/Variant_Combat/Animation",
			"Dimension_Shift/Variant_Combat/Gameplay",
			"Dimension_Shift/Variant_Combat/Interfaces",
			"Dimension_Shift/Variant_Combat/UI",
			"Dimension_Shift/Variant_SideScrolling",
			"Dimension_Shift/Variant_SideScrolling/AI",
			"Dimension_Shift/Variant_SideScrolling/Gameplay",
			"Dimension_Shift/Variant_SideScrolling/Interfaces",
			"Dimension_Shift/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}

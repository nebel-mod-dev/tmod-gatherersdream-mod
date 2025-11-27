using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Localization;

namespace GatherersDream.Content
{
	public class GatherersDreamRecipes : ModSystem
	{
		private static int primaryGrindFactor;
		private static int secondaryGrindFactor;

		private static Dictionary<string, int[]> primaryGroups = new Dictionary<string, int[]>();
		private static Dictionary<string, int[]> secondaryGroups = new Dictionary<string, int[]>();

		// whitelist to inflate these items by primaryGrindFactor
		private List<int> primaryGroupIDs = new List<int>();
		// whitelist to inflate these items by secondaryGrindFactor
		private List<int> secondaryGroupIDs = new List<int>();

		public GatherersDreamRecipes()
		{
			GatherersConfig conf = ModContent.GetInstance<GatherersConfig>();
			Main.NewText("initialize sammler with difficulty " + conf.difficulty);
			primaryGrindFactor = (int)Math.Pow(Math.E, (conf.difficulty - 1.0));
			secondaryGrindFactor = primaryGrindFactor / conf.difficulty;
			primaryGroups[nameof(ItemID.CopperOre)]    = new int[] {ItemID.CopperOre, ItemID.TinOre};
			primaryGroups[nameof(ItemID.IronOre)]      = new int[] {ItemID.IronOre, ItemID.LeadOre};
			primaryGroups[nameof(ItemID.SilverOre)]    = new int[] {ItemID.SilverOre, ItemID.TungstenOre};
			primaryGroups[nameof(ItemID.GoldOre)]      = new int[] {ItemID.GoldOre, ItemID.PlatinumOre};
			primaryGroups[nameof(ItemID.Gel)]          = new int[] {ItemID.Gel};
			primaryGroups[nameof(ItemID.StoneBlock)]   = new int[] {ItemID.StoneBlock};
			primaryGroups[nameof(ItemID.Meteorite)]    = new int[] {ItemID.Meteorite};
			secondaryGroups[nameof(ItemID.MeteoriteBar)] = new int[] {ItemID.MeteoriteBar};
		}

		private System.Func<string> groupName(int firstID)
		{
			// returns for strings like "Any copper ore"
			return () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(firstID)}";
		}

		private void registerGroups(Dictionary<string, int[]> theGroup, List<int> groupIDs)
		{
			foreach (KeyValuePair<string, int[]> kvp in theGroup) {
				RecipeGroup newGroup = new RecipeGroup(groupName(kvp.Value[0]), kvp.Value);
				int i = RecipeGroup.RegisterGroup(kvp.Key, newGroup);
				groupIDs.Add(i);
				Mod.Logger.Info("registering " + kvp.Key + " as groupID " + i);
			}
		}

		public override void AddRecipeGroups()
		{
			registerGroups(primaryGroups, primaryGroupIDs);
			registerGroups(secondaryGroups, secondaryGroupIDs);

			primaryGroupIDs.Add(RecipeGroupID.Wood);
			primaryGroupIDs.Add(RecipeGroupID.Sand);
			// primary group   chest costs 56 wood, 14 iron bar
			// secondary group chest costs 56 wood,  4 iron bar
			secondaryGroupIDs.Add(RecipeGroupID.IronBar);
		}

		private bool primary(Item item)
		{
			foreach (int i in primaryGroupIDs) {
				if (RecipeGroup.recipeGroups[i].ContainsItem(item.type)) {
					Mod.Logger.Info("item ID " + i + " is primary!");
					return true;
				}
			}
			return false;
		}

		private bool secondary(Item item)
		{
			foreach (int i in secondaryGroupIDs) {
				if (RecipeGroup.recipeGroups[i].ContainsItem(item.type)) {
					Mod.Logger.Info("item ID " + i + " is secondary!");
					return true;
				}
			}
			return false;
		}

		public override void PostAddRecipes()
		{
			for (int i = 0; i < Recipe.numRecipes; ++i) {
				Recipe recipe = Main.recipe[i];
				foreach (Item item in recipe.requiredItem) {
					if (primary(item)) {
						item.stack *= primaryGrindFactor;
					}
					else if (secondary(item)) {
						item.stack *= secondaryGrindFactor;
					}
				}
			}
		}
	}
}

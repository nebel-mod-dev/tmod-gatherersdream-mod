using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;

namespace GatherersDream
{
	public class GatherersConfig : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		[Label("Difficulty")]
		[Tooltip("How much do you enjoy gathering?")]
		[Range(1, 20)]
		[DefaultValue(2)]
		public int difficulty;

		public override bool NeedsReload(ModConfig pendingConfig)
		{
			GatherersConfig newConf = (GatherersConfig)pendingConfig;
			return newConf.difficulty != this.difficulty;
		}
	}
}

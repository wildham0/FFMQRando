using BigGustave;
using RomUtilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace FFMQLib
{
	public class Flags
	{
		// Items and Logic
		public LogicOptions LogicOptions { get; set; } = LogicOptions.Standard;
		public ItemShuffleChests ChestsShuffle { get; set; } = ItemShuffleChests.Prioritize;
		public ItemShuffleNPCsBattlefields NpcsShuffle { get; set; } = ItemShuffleNPCsBattlefields.Prioritize;
		public ItemShuffleNPCsBattlefields BattlefieldsShuffle { get; set; } = ItemShuffleNPCsBattlefields.Prioritize;
		public bool RandomStartingWeapon { get; set; } = false;
		public bool ProgressiveGear { get; set; } = false;
		public SkyCoinModes SkyCoinMode { get; set; } = SkyCoinModes.Standard;
		public SkyCoinFragmentsQty SkyCoinFragmentsQty
		{
			get => SkyCoinMode == SkyCoinModes.ShatteredSkyCoin ? internalSkyCoinFragmentsQty : SkyCoinFragmentsQty.Mid24;
			set => internalSkyCoinFragmentsQty = value;
		}
		public StartingCoins StartingCoins { get; set; } = StartingCoins.None;
		public StartingSpells StartingSpells { get; set; } = StartingSpells.None;
		public StartingQuestItems StartingQuestItems { get; set; } = StartingQuestItems.None;

		// Boxes & Consumables
		public bool ShuffleBoxesContent { get; set; } = false;
		public bool DisableDuping { get; set; } = false;
		public SeedQuantities SeedQuantity { get; set; } = SeedQuantities.Two;
		public bool BoxesDontReset { get; set; } = false;
		public SeedVendorSettings SeedVendorsSetting { get; set; } = SeedVendorSettings.Standard;

		// Enemies
		public EnemiesScaling EnemiesScalingLower { get; set; } = EnemiesScaling.Normal;
		public EnemiesScaling EnemiesScalingUpper { get; set; } = EnemiesScaling.Normal;
		public EnemiesScaling BossesScalingLower { get; set; } = EnemiesScaling.Normal;
		public EnemiesScaling BossesScalingUpper { get; set; } = EnemiesScaling.Normal;
		public EnemizerAttacks EnemizerAttacks { get; set; } = EnemizerAttacks.Normal;
		public EnemizerGroups EnemizerGroups
		{
			get => EnemizerAttacks == EnemizerAttacks.Normal ? EnemizerGroups.MobsOnly : internalEnemizerGroups;
			set => internalEnemizerGroups = value;
		}
		public bool ProgressiveEnemizer { get => false; set => progEnemizerVoid = value;  } // Delete 1.8
		public bool ShuffleResWeakType { get; set; } = false;
		public EnemiesDensity EnemiesDensity { get; set; } = EnemiesDensity.All;
		public bool ShuffleEnemiesPosition { get; set; } = false;
		public ProgressiveFormationsModes ProgressiveFormations { get; set; } = ProgressiveFormationsModes.Disabled;

		// Maps
		public bool TweakedDungeons { get; set; } = false;
		public DoomCastleModes DoomCastleMode { get; set; } = DoomCastleModes.Standard;
		public DoomCastleAccess DoomCastleAccess { get; set; } = DoomCastleAccess.Standard;
		public MapShufflingMode MapShuffling { get; set; } = MapShufflingMode.None;
		public bool OverworldShuffle { get; set; } = false;
		public bool CrestShuffle { get; set; } = false;

		// Companions
		public LevelingType CompanionLevelingType { get; set; } = LevelingType.Quests;
		public SpellbookType CompanionSpellbookType { get; set; } = SpellbookType.Standard;
		public StartingCompanionType StartingCompanion { get; set; } = StartingCompanionType.None;
		public AvailableCompanionsType AvailableCompanions { get; set; } = AvailableCompanionsType.Four;
		public CompanionsLocationType CompanionsLocations { get; set; } = CompanionsLocationType.Standard;
		public bool KaelisMomFightMinotaur { get; set; } = false;

		// Misc
		public LevelingCurve LevelingCurve { get; set; } = LevelingCurve.Normal;
		public BattlesQty BattlesQuantity { get; set; } = BattlesQty.Ten;
		public bool ShuffleBattlefieldRewards { get; set; } = false;
		public bool DisableSpoilers { get; set; } = false;
		public HintModes HintMode { get; set; } = HintModes.None;
		public bool HiddenFlags { get; set; } = false;

		// Internal flags
		private SkyCoinFragmentsQty internalSkyCoinFragmentsQty = SkyCoinFragmentsQty.Mid24;
		private EnemizerGroups internalEnemizerGroups = EnemizerGroups.MobsOnly;
		private bool progEnemizerVoid = false;

		public string GenerateFlagString()
		{
			var flaglist = this.GetType().GetProperties();
			var orderedflaglist = flaglist.OrderBy(x => x.Name).OrderBy(x => x.Name != "HiddenFlags").ToList();
			BigInteger flagstrinvalue = new(0);
			foreach (var flag in orderedflaglist)
			{
				if (flag.PropertyType == typeof(bool))
				{
					flagstrinvalue *= 2;
					flagstrinvalue += Convert.ToUInt32(flag.GetValue(this, null));
				}
				else if (flag.PropertyType.IsEnum)
				{
					var specificenum = flag.PropertyType.GetEnumNames();
					flagstrinvalue *= (uint)specificenum.Length;
					flagstrinvalue += Convert.ToUInt32(flag.GetValue(this, null));
				}
			}

			var actualbytes = flagstrinvalue.ToByteArray();
			if (actualbytes.Length % 3 > 0)
			{
				actualbytes = actualbytes.Concat(new byte[3 - (actualbytes.Length % 3)]).ToArray();
			}
			string flagstring = Convert.ToBase64String(actualbytes);
			return flagstring.Replace('+', '-').Replace('/', '_').Replace('=', '~');
		}

		public Blob EncodedFlagString()
		{
			return Encoding.UTF8.GetBytes(GenerateFlagString());
		}

		public bool SetToggleFlag(string flagname, bool value)
		{
			var flaglist = this.GetType().GetProperties();
			if (flaglist.TryFind(f => f.Name == flagname, out var flag))
			{
				flag.SetValue(this, value);
				return true;
			}
			else
			{
				return false;
			}
		}
		public bool GetToggleFlag(string flagname)
		{
			var flaglist = this.GetType().GetProperties();
			if (flaglist.TryFind(f => f.Name == flagname, out var flag))
			{
				return Convert.ToBoolean(flag.GetValue(this, null));
			}
			else
			{
				return false;
			}
		}
		public bool SetEnumFlag(string flagname, int value)
		{
			var flaglist = this.GetType().GetProperties();
			if (flaglist.TryFind(f => f.Name == flagname, out var flag))
			{
				var enumValues = flag.PropertyType.GetEnumValues();
				foreach (var enumValue in enumValues)
				{
					if (Convert.ToUInt32(enumValue) == (uint)value)
					{
						flag.SetValue(this, enumValue);
						return true;
					}
				}
				return false;
			}
			else
			{
				return false;
			}
		}
		public int GetEnumFlag(string flagname)
		{
			var flaglist = this.GetType().GetProperties();
			if (flaglist.TryFind(f => f.Name == flagname, out var flag))
			{
				return Convert.ToInt32(flag.GetValue(this, null));
			}
			else
			{
				return -1;
			}
		}

		public void ReadFlagString(string flagstring)
		{
			flagstring = flagstring.Replace('-', '+').Replace('_', '/').Replace('~', '=');
			var flaglist = this.GetType().GetProperties();
			var orderedflaglist = flaglist.OrderByDescending(x => x.Name).OrderByDescending(x => x.Name != "HiddenFlags").ToList();
			var actualbytes = Convert.FromBase64String(flagstring);
			BigInteger numflagstring = new BigInteger(actualbytes);

			foreach (var flag in orderedflaglist)
			{
				if (flag.PropertyType == typeof(bool))
				{
					var value = numflagstring % 2;
					flag.SetValue(this, Convert.ToBoolean((uint)value));
					numflagstring /= 2;
				}
				else if (flag.PropertyType.IsEnum)
				{
					var enumValues = flag.PropertyType.GetEnumValues();
					var value = numflagstring % enumValues.Length;
					foreach (var enumValue in enumValues)
					{
						if (Convert.ToUInt32(enumValue) == (uint)value)
						{
							flag.SetValue(this, enumValue);
						}
					}

					numflagstring /= enumValues.Length;
				}
			}
		}
		public string GenerateYaml(string name)
		{
			var serializer = new SerializerBuilder()
				.WithNamingConvention(UnderscoredNamingConvention.Instance)
				.Build();
			var yaml = serializer.Serialize(this);
			var lineyaml = yaml.Split('\n');

			var flagList = this.GetType().GetProperties().ToList();

			Dictionary<YamlNode, YamlNode> workingNodes = new();

			for (int i = 0; i < flagList.Count; i++)
			{
				Dictionary<YamlNode, YamlNode> tempNode = new();

				if (flagList[i].PropertyType == typeof(bool))
				{
					tempNode.Add(new YamlScalarNode("true"), new YamlScalarNode((bool)flagList[i].GetValue(this, null) ? "1" : "0"));
					tempNode.Add(new YamlScalarNode("false"), new YamlScalarNode((bool)flagList[i].GetValue(this, null) ? "0" : "1"));
				}
				else if (flagList[i].PropertyType.IsEnum)
				{
					foreach (var item in flagList[i].PropertyType.GetEnumNames())
					{
						tempNode.Add(new YamlScalarNode(item), new YamlScalarNode(Enum.GetName(flagList[i].PropertyType, flagList[i].GetValue(this, null)) == item ? "1" : "0"));
					}
				}

				workingNodes.Add(new YamlScalarNode(lineyaml[i].Split(':')[0]), new YamlMappingNode(tempNode));
			}

			var root = new YamlMappingNode(new List<KeyValuePair<YamlNode, YamlNode>>()
			{
				new KeyValuePair<YamlNode, YamlNode>(new YamlScalarNode("Final Fantasy Mystic Quest"), new YamlMappingNode(workingNodes)),
				new KeyValuePair<YamlNode, YamlNode>(new YamlScalarNode("description"), new YamlScalarNode("Generated by https://ffmqrando.net")),
				new KeyValuePair<YamlNode, YamlNode>(new YamlScalarNode("game"), new YamlScalarNode("Final Fantasy Mystic Quest")),
				new KeyValuePair<YamlNode, YamlNode>(new YamlScalarNode("name"), new YamlScalarNode(name)),
			});

			string finalYaml = serializer.Serialize(new YamlDocument(root).RootNode);

			return "# YAML Preset file for FFMQR\n" + finalYaml;
		}
		public Stream YamlStream(string name)
		{
			var stream = new MemoryStream();
			var writer = new StreamWriter(stream);
			writer.Write(GenerateYaml(name));
			writer.Flush();
			stream.Position = 0;
			return stream;
		}
		public string ReadYaml(string yamlfile, Blob seed)
		{
			MT19337 rng;
			using (SHA256 hasher = SHA256.Create())
			{
				Blob hash = hasher.ComputeHash(seed);
				rng = new MT19337((uint)hash.ToUInts().Sum(x => x));
			}
			var input = new StringReader(yamlfile);

			var yaml = new YamlStream();
			yaml.Load(input);

			var mapping = (YamlMappingNode)((YamlMappingNode)yaml.Documents[0].RootNode).Children["Final Fantasy Mystic Quest"];

			string newyaml = "";

			foreach (var entry in mapping.Children)
			{
				if (entry.Value.NodeType == YamlNodeType.Mapping)
				{
					List<string> weightedChildren = new();
					foreach (var child in (YamlMappingNode)entry.Value)
					{
						int weight = Convert.ToInt32(((YamlScalarNode)child.Value).Value);
						string childname = ((YamlScalarNode)child.Key).Value;

						weightedChildren.AddRange(Enumerable.Repeat(childname, weight));
					}

					if (weightedChildren.Any())
					{
						newyaml += ((YamlScalarNode)entry.Key).Value + ": " + rng.PickFrom(weightedChildren) + "\n";
					}
					else
					{
						Console.WriteLine("Yaml Error: No weighted options for:" + ((YamlScalarNode)entry.Key).Value);
					}
				}
				else if (entry.Value.NodeType == YamlNodeType.Scalar)
				{
					newyaml += ((YamlScalarNode)entry.Key).Value + ": " + ((YamlScalarNode)entry.Value).Value + "\n";
				}
			}

			var deserializer = new DeserializerBuilder()
				.WithNamingConvention(UnderscoredNamingConvention.Instance)  // see height_in_inches in sample yml 
				.Build();

			Flags result = new();
			try
			{
				result = deserializer.Deserialize<Flags>(newyaml);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			var yamlFlags = result.GetType().GetProperties().ToList();

			foreach (var flag in yamlFlags)
			{
				flag.SetValue(this, flag.GetValue(result, null));
			}

			var mapping2 = (YamlScalarNode)((YamlMappingNode)yaml.Documents[0].RootNode).Children["name"];
			return ((YamlScalarNode)mapping2.Value).Value;
		}
		public string ReadApYaml(string yamlfile, ApConfigs apconfigs)
		{
			var seed = apconfigs.GetSeed();
			MT19337 rng;
			using (SHA256 hasher = SHA256.Create())
			{
				Blob hash = hasher.ComputeHash(seed);
				rng = new MT19337((uint)hash.ToUInts().Sum(x => x));
			}
			var input = new StringReader(yamlfile);

			var yaml = new YamlStream();
			yaml.Load(input);

			var mapping = (YamlMappingNode)((YamlMappingNode)yaml.Documents[0].RootNode).Children["Final Fantasy Mystic Quest"];

			string newyaml = "";

			foreach (var entry in mapping.Children)
			{
				if (entry.Value.NodeType == YamlNodeType.Mapping)
				{
					List<string> weightedChildren = new();
					foreach (var child in (YamlMappingNode)entry.Value)
					{
						int weight = Convert.ToInt32(((YamlScalarNode)child.Value).Value);
						string childname = ((YamlScalarNode)child.Key).Value;

						weightedChildren.AddRange(Enumerable.Repeat(childname, weight));
					}

					if (weightedChildren.Any())
					{
						newyaml += ((YamlScalarNode)entry.Key).Value + ": " + rng.PickFrom(weightedChildren) + "\n";
					}
					else
					{
						Console.WriteLine("Yaml Error: No weighted options for:" + ((YamlScalarNode)entry.Key).Value);
					}
				}
				else if (entry.Value.NodeType == YamlNodeType.Scalar)
				{
					newyaml += ((YamlScalarNode)entry.Key).Value + ": " + ((YamlScalarNode)entry.Value).Value + "\n";
				}
			}

			var deserializer = new DeserializerBuilder()
				.WithNamingConvention(UnderscoredNamingConvention.Instance)  // see height_in_inches in sample yml 
				.Build();

			Flags result = new();
			try
			{
				result = deserializer.Deserialize<Flags>(newyaml);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
			}
			var yamlFlags = result.GetType().GetProperties().ToList();

			foreach (var flag in yamlFlags)
			{
				flag.SetValue(this, flag.GetValue(result, null));
			}

			var mapping2 = (YamlScalarNode)((YamlMappingNode)yaml.Documents[0].RootNode).Children["name"];
			return ((YamlScalarNode)mapping2.Value).Value;
		}
	}
	public class Preferences
	{
		public bool RandomBenjaminPalette { get; set; } = false;
		public MusicMode MusicMode { get; set; } = MusicMode.Normal;
		public bool DarkKingTrueForm { get; set; } = false;
		public ushort WindowPalette { get; set; } = 0x5140;
		public bool ReduceBattleFlash { get; set; } = false;
		public bool DisableSpeedHacks { get; set; } = false;
		public bool AutoDownloadRom { get; set; } = false;
		public bool Pazuzu6F { get; set; } = false;
		public bool EnableBugFixes { get; set; } = false;
		public string PlayerSprite { get; set; } = "default";	
		public byte[] CustomSprites { get; set; } = new byte[0];
		public byte[] DarkKing { get; set; } = new byte[0];

		public void ValidateCustomSprites()
		{
			byte[] pngSignature = [137, 80, 78, 71, 13, 10, 26, 10];
			byte[] bmpSignature = [0x42, 0x4D];

			bool isBmp = true;
			bool isPng = true;

			for (int i = 0; i < 8; i++)
			{
				if (CustomSprites[i] != pngSignature[i])
				{
					isPng = false;
				}

				if (i < 2 && CustomSprites[i] != bmpSignature[i])
				{
					isBmp = false;
				}
			}

			if (!isPng && !isBmp)
			{
				throw new Exception("Not BMP or PNMG image format.");
			}
			else if (isBmp && CustomSprites[0x1C] != 0x08)
			{
				throw new Exception("BMP image is wrong bitdepth. Bitdepth must be 8 bits.");
			}
		}
	}

}

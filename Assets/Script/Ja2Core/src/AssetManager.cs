using System;
using System.Collections.Generic;
using System.IO;

using UnityEngine;
using UnityEngine.U2D;

using TMPro;

using Cysharp.Threading.Tasks;

using ZLinq;

using Object = UnityEngine.Object;

namespace Ja2
{
	/// <summary>
	/// Asset manager.
	/// </summary>
	[CreateAssetMenu(menuName = "JA2/Create Asset Manager", fileName = "AssetManager")]
	public sealed class AssetManager : ScriptableObjectManager<AssetManager>
	{
#region Fields
		/// <summary>
		/// All the present asset bundles.
		/// </summary>
		private BundleData[] m_Bundles = Array.Empty<BundleData>();

		/// <summary>
		/// All the loaded bundles.
		/// </summary>
		private readonly List<BundleState> m_LoadedBundles = new ();
#endregion

#region Methods
		/// <summary>
		/// Load asset from the AssetRef.
		/// </summary>
		/// <param name="AssetPath">Asset reference.</param>
		/// <param name="AssetType">Type of the asset to load.</param>
		/// <returns>Loaded asset if found. Otherwise, null.</returns>
		public Object? LoadAsset(AssetRef AssetPath, Type? AssetType = null)
		{
			Object? ret = null;

			var all_objs_loaded = Array.Empty<Object>();

			var use_asset_bundles = true;
#if UNITY_EDITOR
			// Load the config.
			var he_cfg = SettingsDev.instance;

			// Not using asset bundles, load the one found
			if(he_cfg != null && !he_cfg.useAssetBundles)
			{
				// Use editor asset manager so there is no code duplication
				Object? asset_loaded = EditorAssetManager.instance.LoadAsset(AssetPath,
					AssetType
				);

				if(asset_loaded != null)
					all_objs_loaded = new []
					{
						asset_loaded
					};

				use_asset_bundles = false;
			}
#endif

			if(use_asset_bundles)
			{
				BundleData? bundle_data = null;

				// Bundle is explicit
				if(!string.IsNullOrEmpty(AssetPath.bundle))
				{
					// Bundle ID to load
					uint? bundle_id = AssetPath.bundleId;

					// Try to find the bundle
					foreach(BundleData it in m_Bundles)
					{
						// Using bundle ID
						if(bundle_id.HasValue)
						{
							if(it.m_BundleInfo.bundleId == bundle_id.Value)
							{
								bundle_data = it;
								break;
							}
						}
						// Using bundle name
						else
						{
							if(it.m_BundleName == AssetPath.bundle)
							{
								bundle_data = it;
								break;
							}
						}
					}
				}
				else
				{
					// Traverse all the loaded bundles and find by path
					bundle_data = m_Bundles.AsValueEnumerable().Where(It => It.m_Paths.ContainsKey(AssetPath.assetPathMain)).Cast<BundleData?>().FirstOrDefault();
				}

				// Bundle found
				if(bundle_data.HasValue)
				{
					// Find if the bundle is loaded already
					AssetBundle? bundle = m_LoadedBundles.AsValueEnumerable().Where(It => It.m_BundleId == bundle_data.Value.m_BundleInfo.bundleId).Cast<BundleState?>().FirstOrDefault()?.m_Bundle;


					// Not loaded yet
					if(bundle == null)
					{
						bundle = AssetBundle.LoadFromFile(bundle_data.Value.m_BundlePath);
						m_LoadedBundles.Add(
							new BundleState(bundle_data.Value.m_BundleInfo.bundleId,
								bundle
							)
						);
					}

					all_objs_loaded = bundle.LoadAssetWithSubAssets(AssetPath.assetPathMain);
				}
			}

			// Try to cast to the right type
			foreach(Object it_obj in all_objs_loaded.AsValueEnumerable().Where(Obj => Obj != null))
			{
				// Sub-asset
				if(AssetPath.hasSubAsset)
				{
					if((AssetType is null || it_obj.GetType() == AssetType) && it_obj.name == AssetPath.subAssetName)
					{
						ret = it_obj;
						break;
					}
				}
				else
				{
					if(AssetType is null || it_obj.GetType() == AssetType)
					{
						ret = it_obj;
						break;
					}
				}
			}

			return ret;
		}

		/// <summary>
		/// Load asset from the AssetRef.
		/// </summary>
		/// <param name="AssetPath">Asset reference.</param>
		/// <typeparam name="T">Type of the asset to load.</typeparam>
		/// <returns>Loaded asset if found. Otherwise, null.</returns>
		public T? LoadAsset<T>(AssetRef AssetPath) where T : Object
		{
			return LoadAsset(AssetPath,
				typeof(T)
			) as T;
		}

		/// <summary>
		/// Load asset from the AssetRef.
		/// </summary>
		/// <param name="AssetPath">Asset reference.</param>
		/// <param name="AssetType">Type of the asset to load.</param>
		/// <returns>Loaded asset if found. Otherwise, null.</returns>
		public async UniTask<Object?> LoadAssetAsync(AssetRef AssetPath, Type AssetType)
		{
			Object? ret = null;

			var all_objs_loaded = Array.Empty<Object>();

			var use_asset_bundles = true;
#if UNITY_EDITOR
			// Load the config.
			var he_cfg = SettingsDev.instance;

			// Not using asset bundles, load the one found
			if(he_cfg != null && !he_cfg.useAssetBundles)
			{
				// Use editor asset manager so there is no code duplication
				Object? asset_loaded = EditorAssetManager.instance.LoadAsset(AssetPath,
					AssetType
				);

				if(asset_loaded != null)
					all_objs_loaded = new []
					{
						asset_loaded
					};

				use_asset_bundles = false;
			}
#endif

			if(use_asset_bundles)
			{
				BundleData? bundle_data = null;

				// Bundle is explicit
				if(!string.IsNullOrEmpty(AssetPath.bundle))
				{
					// Bundle ID to load
					uint? bundle_id = AssetPath.bundleId;

					// Try to find the bundle
					foreach(BundleData it in m_Bundles)
					{
						// Using bundle ID
						if(bundle_id.HasValue)
						{
							if(it.m_BundleInfo.bundleId == bundle_id.Value)
							{
								bundle_data = it;
								break;
							}
						}
						// Using bundle name
						else
						{
							if(it.m_BundleName == AssetPath.bundle)
							{
								bundle_data = it;
								break;
							}
						}
					}
				}
				else
				{
					// Traverse all the loaded bundles and find by path
					bundle_data = m_Bundles.AsValueEnumerable().Where(It => It.m_Paths.ContainsKey(AssetPath.assetPathMain)).Cast<BundleData?>().FirstOrDefault();
				}

				// Bundle found
				if(bundle_data.HasValue)
				{
					// Find if the bundle is loaded already
					AssetBundle? bundle = m_LoadedBundles.AsValueEnumerable().Where(It => It.m_BundleId == bundle_data.Value.m_BundleInfo.bundleId).Cast<BundleState?>().FirstOrDefault()?.m_Bundle;


					// Not loaded yet
					if(bundle == null)
					{
						bundle = await AssetBundle.LoadFromFileAsync(bundle_data.Value.m_BundlePath);
						m_LoadedBundles.Add(
							new BundleState(bundle_data.Value.m_BundleInfo.bundleId,
								bundle
							)
						);
					}

					all_objs_loaded = await bundle.LoadAssetWithSubAssetsAsync(AssetPath.assetPathMain).AwaitForAllAssets();
				}
			}

			// Try to cast to the right type
			foreach(Object it_obj in all_objs_loaded.AsValueEnumerable().Where(Obj => Obj != null))
			{
				// Sub-asset
				if(AssetPath.hasSubAsset)
				{
					if(it_obj.GetType() == AssetType && it_obj.name == AssetPath.subAssetName)
					{
						ret = it_obj;
						break;
					}
				}
				else
				{
					if(it_obj.GetType() == AssetType)
					{
						ret = it_obj;
						break;
					}
				}
			}

			return ret;
		}

		/// <summary>
		/// Load asset from the AssetRef.
		/// </summary>
		/// <param name="AssetPath">Asset reference.</param>
		/// <typeparam name="T">Type of the asset to load.</typeparam>
		/// <returns>Loaded asset if found. Otherwise, null.</returns>
		public async UniTask<T?> LoadAssetAsync<T>(AssetRef AssetPath) where T : Object
		{
			return await LoadAssetAsync(AssetPath,
				typeof(T)
			) as T;
		}
#endregion

#region Slots
		/// <summary>
		/// Called when atlas is requested for loading.
		/// </summary>
		/// <param name="Atlas">Atlas asset name (without extension).</param>
		/// <param name="Callback">Callback to call, after atlas was loaded.</param>
		private void OnAtlasRequested(string Atlas, Action<SpriteAtlas> Callback)
		{
			// Generate the asset file path with extension
			string asset_file_path = "atlas/" + Atlas + ".spriteatlasv2";

			Ja2Logger.LogInfo("Trying to load texture atlas \"{0}\"",
				asset_file_path
			);

			// Should use asset bundle for loading
			var use_asset_bundles = true;

#if UNITY_EDITOR
			// Load the config.
			var ja_cfg = SettingsDev.instance;

			// Not using asset bundles
			if(ja_cfg != null && !ja_cfg.useAssetBundles)
			{
				// Traverse all the asset bundle directories
				foreach(DirectoryInfo it in new DirectoryInfo(ja_cfg.m_SlfExtractDir).GetDirectories())
				{
					// Try to load from the bundle
					var sprite_atlas = LoadAsset<SpriteAtlas>(
						new AssetRef(asset_file_path,
							string.Empty,
							it.Name + ".bundle"
						)
					);

					// Found
					if(sprite_atlas != null)
					{
						Callback(sprite_atlas);

						return;
					}
				}

				use_asset_bundles = false;
			}
#endif
			if(use_asset_bundles)
			{
				// Traverse all the bundles
				foreach(BundleData it in m_Bundles)
				{
					// If the bundle contains the asset, load it
					if(it.m_Paths.TryGetValue(asset_file_path, out string _))
					{
						var sprite_atlas = LoadAsset<SpriteAtlas>(
							new AssetRef(asset_file_path,
								string.Empty,
								it.m_BundleInfo.bundleId
							)
						);

						// Found
						if(sprite_atlas != null)
						{
							Callback(sprite_atlas);

							return;
						}
					}
				}
			}

			Ja2Logger.LogInfo("Texture atlas \"{0}\" not found!",
				asset_file_path
			);
		}

		/// <summary>
		/// Handle the font loading.
		/// </summary>
		/// <param name="Hash">Hash of the font.</param>
		/// <param name="FontName">Font name.</param>
		/// <returns></returns>
		private TMP_FontAsset? OnTextFontAssetRequest(int Hash, string FontName)
		{
			TMP_FontAsset? ret = null;

			// Asset ref string
			if(FontName[0] == '@')
			{
				ret =  LoadAsset<TMP_FontAsset>(
					AssetRef.Parse(FontName[1..])
				);
			}

			return ret;
		}
#endregion

#region Constructors
		/// <inheritdoc />
		protected override void DoInitialize(params object[] Params)
		{
			Ja2Logger.LogInfo("Loading all bundles ...");

			SpriteAtlasManager.atlasRequested += OnAtlasRequested;
			TMP_Text.OnFontAssetRequest += OnTextFontAssetRequest;

			var asset_bundle_dir = string.Empty;

#if UNITY_EDITOR
			var cfg = SettingsDev.instance;
			if(cfg != null)
				asset_bundle_dir = cfg.bundleExportDir;
#else
				asset_bundle_dir = Path.Combine(Application.streamingAssetsPath,
					"bundles"
				);
#endif

			// \TODO Maybe use some path from game config?
			// Read all the bundles
			string[] files = Directory.GetFiles(asset_bundle_dir,
				"*.bundle"
			);

			var bundle_data_list = new List<BundleData>();

			foreach(string file_name in files)
			{
				Ja2Logger.LogInfo("  Parsing asset bundle '{0}' ...",
					file_name
				);

				// Load the bundle
				AssetBundle bundle = AssetBundle.LoadFromFile(file_name);
				// Load the bundle info
				var ab_info = bundle.LoadAsset<AssetBundleInfo>(AssetBundleInfo.FileName);

				var bundle_data = new BundleData(
					UtilsPath.NormalizePath(
						Path.GetFileNameWithoutExtension(file_name)
					),
					file_name,
					ab_info
				);

				// Fill the content
				for(var i = 0; i < ab_info.assetNames.Length; ++i)
				{
					string asset_name = ab_info.assetNames[i];

					bundle_data.m_Paths[asset_name] = ab_info.assetGUIDs[i];
				}

				bundle_data_list.Add(bundle_data);
			}

			m_Bundles = bundle_data_list.ToArray();

			// Free the loaded bundles
			AssetBundle.UnloadAllAssetBundles(true);
		}

		/// <inheritdoc />
		protected override void DoDeinitialize()
		{
			m_Bundles = Array.Empty<BundleData>();
			m_LoadedBundles.Clear();

			TMP_Text.OnFontAssetRequest -= OnTextFontAssetRequest;
			SpriteAtlasManager.atlasRequested -= OnAtlasRequested;
#if UNITY_EDITOR
			// Only for testing inside editor
			AssetBundle.UnloadAllAssetBundles(true);
#endif
		}
#endregion
	}

	/// <summary>
	/// Bundle data.
	/// </summary>
	internal readonly struct BundleData
	{
#region Fields
		/// <summary>
		/// Aseet bundle name.
		/// </summary>
		public readonly string m_BundleName;

		/// <summary>
		/// Asset bundle path.
		/// </summary>
		public readonly string m_BundlePath;

		/// <summary>
		/// Asset bundle info.
		/// </summary>
		public readonly AssetBundleInfo m_BundleInfo;

		/// <summary>
		/// Mapping from path -> GUI.
		/// </summary>
		public readonly Dictionary<string, string> m_Paths;
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="BundleName">Bundle name.</param>
		/// <param name="BundlePath">Bundle path.</param>
		/// <param name="BundleInfo">Asset bundle info.</param>
		public BundleData(string BundleName, string BundlePath, AssetBundleInfo BundleInfo)
		{
			m_BundleName = BundleName;
			m_BundlePath = BundlePath;
			m_BundleInfo = BundleInfo;
			m_Paths = new Dictionary<string, string>();
		}
#endregion
	}

	/// <summary>
	/// State of the bundles.
	/// </summary>
	internal readonly struct BundleState
	{
#region Fields
		/// <summary>
		/// Asset bundle ID.
		/// </summary>
		public readonly uint m_BundleId;

		/// <summary>
		/// Loaded asset bundle.
		/// </summary>
		public readonly AssetBundle m_Bundle;
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="BundleId">Asset bundle Id.</param>
		/// <param name="Bundle">Asset bundle instance.</param>
		public BundleState(uint BundleId, AssetBundle Bundle)
		{
			m_BundleId = BundleId;
			m_Bundle = Bundle;
		}
#endregion
	}
}

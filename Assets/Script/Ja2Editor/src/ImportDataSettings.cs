using System;
using System.Collections.Generic;

using UnityEngine;

using ZLinq;

namespace Ja2.Editor
{
	/// <summary>
	/// Settings for the files imported from JA2.
	/// </summary>
	public sealed class ImportDataSettings : ScriptableObjectSettings<ImportDataSettings>
	{
#region Fields Component
		/// <summary>
		/// All the sections.
		/// </summary>
		[SerializeField]
		private List<ImportDataSection> m_Sections = new();
#endregion

#region Methods Public
		/// <summary>
		/// Find the section with the given name.
		/// </summary>
		/// <param name="SectionName">Section name to search for.</param>
		/// <returns><see cref="ImportDataSection"/> instance if found. Otherwise, null.</returns>
		public ImportDataSection? FindSection(string SectionName)
		{
			return m_Sections.AsValueEnumerable().FirstOrDefault(Section => Section.folderName == SectionName);
		}
#endregion

#region Methods Public Static
		/// <summary>
		/// Context menu asset creation.
		/// </summary>
		[UnityEditor.MenuItem("Assets/Create/JA2 Import Data Settings", false, 1)]
		public static void CreateContext()
		{
			UnityEditor.ProjectWindowUtil.CreateAsset(Create(),
				"Ja2ImportSettings.asset"
			);
		}
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <returns>New instance.</returns>
		private static ImportDataSettings Create()
		{
			var ret = CreateInstance<ImportDataSettings>();

			return ret;
		}
#endregion
	}

	/// <summary>
	/// Data section in import settings.
	/// </summary>
	[Serializable]
	public sealed class ImportDataSection
	{
#region Fields
		/// <summary>
		/// See <see cref="folderName"/>.
		/// </summary>
		[SerializeField]
		private string m_FolderName = string.Empty;

		/// <summary>
		/// Settings for all the files.
		/// </summary>
		[Attributes.PolymorphicSelector]
		[SerializeReference]
		[SerializeField]
		private List<ImportDataFile> m_FileSettngs = new();
#endregion

#region Properties
		/// <summary>
		/// Name of the section/folder.
		/// </summary>
		public string folderName => m_FolderName;
#endregion

#region Methods Public
		/// <summary>
		/// Find the data for the given file name.
		/// </summary>
		/// <param name="FileName">File name to find the data for.</param>
		/// <returns><see cref="ImportDataFile"/> instance if found. Otherwise, null.</returns>
		public ImportDataFile? FindFile(string FileName)
		{
			return m_FileSettngs.AsValueEnumerable().FirstOrDefault(File => File.fileName == FileName);
		}
#endregion
	}

	/// <summary>
	/// Base class for per-file settings.
	/// </summary>
	[Serializable]
	public abstract class ImportDataFile
	{
#region Fields
		/// <summary>
		/// See <see cref="assetType"/>.
		/// </summary>
		[SerializeField]
		private StciImporter.AssetType m_AssetType;

		/// <summary>
		/// See <see cref="fileName"/>.
		/// </summary>
		[SerializeField]
		private string m_FileName = string.Empty;
#endregion

#region Properties
		/// <summary>
		/// Asset type.
		/// </summary>
		public StciImporter.AssetType assetType => m_AssetType;

		/// <summary>
		/// File name to which data applies.
		/// </summary>
		public string fileName => m_FileName;
#endregion

#region Construction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="AssetType">Asset type.</param>
		protected ImportDataFile(StciImporter.AssetType AssetType)
		{
			m_AssetType = AssetType;
		}
#endregion
	}

	/// <summary>
	/// Font data.
	/// </summary>
	[Serializable]
	public sealed class ImportDataFileFont : ImportDataFile
	{
#region Fields
		/// <summary>
		/// See <see cref="fontPointSize"/>.
		/// </summary>
		[SerializeField]
		private int m_FontPointSize;

		/// <summary>
		/// See <see cref="fontDescentLine"/>.
		/// </summary>
		[SerializeField]
		private int m_FontDescentLine;
#endregion

#region Properties
		/// <summary>
		/// Font point size.
		/// </summary>
		public int fontPointSize => m_FontPointSize;

		/// <summary>
		/// Descent line position.
		/// </summary>
		public int fontDescentLine => m_FontDescentLine;
#endregion

#region Construction
		public ImportDataFileFont()
		: base(StciImporter.AssetType.Font)
		{
		}
#endregion
	}

	/// <summary>
	/// Sprite atlas data.
	/// </summary>
	[Serializable]
	public sealed class ImportDataFileSpriteAtlas : ImportDataFile
	{
#region Construction
		public ImportDataFileSpriteAtlas()
			: base(StciImporter.AssetType.SpriteAtlas)
		{
		}
#endregion
	}

	/// <summary>
	/// Cusror file data.
	/// </summary>
	[Serializable]
	public sealed class ImportDataFileCursor : ImportDataFile
	{
#region Fields
		/// <summary>
		/// See <see cref="isCursorCursorAnimated"/>.
		/// </summary>
		[SerializeField]
		private bool m_IsCursorAnimated;

		/// <summary>
		/// If the cursor is animated, it is FPs.
		/// </summary>
		[SerializeField]
		private float m_AnimFps;
#endregion

#region Properties
		/// <summary>
		/// Is animation cursor.
		/// </summary>
		public bool isCursorCursorAnimated => m_IsCursorAnimated;
#endregion

#region Construction
		public ImportDataFileCursor()
			: base(StciImporter.AssetType.Cursor)
		{
		}
#endregion
	}

	/// <summary>
	/// 9-slice sprite import settings.
	/// </summary>
	[Serializable]
	public sealed class ImportDataFileSprite9Slice : ImportDataFile
	{
#region Fields
		/// <summary>
		/// See <see cref="sprite9SliceData"/>.
		/// </summary>
		[SerializeField]
		private Sprite9SliceData m_Sprite9SliceData = new(0);
#endregion

#region Properties
		/// <summary>
		/// Data for the 9-slice sprite.
		/// </summary>
		public Sprite9SliceData sprite9SliceData => m_Sprite9SliceData;
#endregion

#region Construction
		public ImportDataFileSprite9Slice()
			: base(StciImporter.AssetType.Sprite9Slice)
		{
		}
#endregion
	}
}

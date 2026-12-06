namespace Ja2
{
	/// <summary>
	/// Game session.
	/// </summary>
	internal sealed class GameSession
	{
#region Properties
		/// <summary>
		/// Game difficulty used.
		/// </summary>
		public AssetGameDifficulty gameDifficulty { get; }

		/// <summary>
		/// Extra game difficulty used.
		/// </summary>
		public AssetGameDifficultyExtra gameDifficultyExtra { get; }

		/// <summary>
		/// Gun option used.
		/// </summary>
		public AssetGunOption gunOption { get; }

		/// <summary>
		/// Game style used.
		/// </summary>
		public AssetGameStyle gameStyle { get; }
#endregion

#region Constuction
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="GameDifficulty">Game difficulty to use.</param>
		/// <param name="GameDifficultyExtra">Extra game difficulty to use.</param>
		/// <param name="GunOption">Gun option to use.</param>
		/// <param name="GameStyle">Game style to use.</param>
		public GameSession(AssetGameDifficulty GameDifficulty, AssetGameDifficultyExtra GameDifficultyExtra, AssetGunOption GunOption, AssetGameStyle GameStyle)
		{
			gameDifficulty = GameDifficulty;
			gameDifficultyExtra = GameDifficultyExtra;
			gunOption = GunOption;
			gameStyle = GameStyle;
		}
#endregion
	}
}

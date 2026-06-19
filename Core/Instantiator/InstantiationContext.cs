namespace EFK2.Core.Instantiate
{
	public enum InstantiationContext : byte
	{
		/// <summary>
		/// Объект будет создан в иерархии текущей сцены и уничтожен вместе с ней.
		/// Зависимости внедряются из SceneContext.
		/// </summary>
		Local,

		/// <summary>
		/// Объект будет создан в корне глобальной иерархии и не будет уничтожен при смене сцен (DontDestroyOnLoad).
		/// Зависимости внедряются ИСКЛЮЧИТЕЛЬНО из ProjectContext.
		/// </summary>
		Global
	}
}

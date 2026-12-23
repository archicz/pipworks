public sealed class PipworksDisplayRegistry
{
	public sealed class DisplayPrefabInfo
	{
		public string Name;
		public string Path;
		public string Title;
	}

	static readonly PipworksDisplayRegistry registry = new();
	readonly Dictionary<string, DisplayPrefabInfo> prefabs = new();

	public static void Add( string prefabName, string path, string title )
	{
		if ( !GameObject.GetPrefab( path ).IsValid() )
		{
			Log.Warning( $"Display prefab '{prefabName}' wasn't added: there's no prefab at '{path}'." );
			return;
		}

		var info = new DisplayPrefabInfo();
		info.Name = prefabName;
		info.Path = path;
		info.Title = title;

		registry.prefabs[prefabName] = info;

		Log.Info( $"Added display prefab: {prefabName} ({path})" );
	}

	public static DisplayPrefabInfo Find( string name )
	{
		return registry.prefabs.TryGetValue( name, out var info ) ? info : null;
	}

	public static List<DisplayPrefabInfo> All()
	{
		return registry.prefabs.Values.ToList();
	}

	public static GameObject Instantiate( string prefabName, Transform transform )
	{
		var info = Find( prefabName );

		if ( info is null )
		{
			return null;
		}

		var prefab = GameObject.GetPrefab( info.Path );

		if ( !prefab.IsValid() )
		{
			Log.Warning( $"Display prefab '{prefabName}' at '{info.Path}' couldn't be loaded." );
			return null;
		}

		var go = prefab.Clone( new CloneConfig { Transform = transform, StartEnabled = false } );

		if ( !go.IsValid() )
		{
			return null;
		}

		go.Name = info.Title + " Display";
		go.AddComponent<PipworksDisplay>();

		return go;
	}
}

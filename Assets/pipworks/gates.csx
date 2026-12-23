[Pip( PipCategory.Device ), Category( "Pipworks - Gates" ), Hide]
public class PipworksGate : Component
{
	public const int MaxStringLength = 4096;

	protected virtual void Tick() 
	{
	}

	protected virtual void TurnOff() 
	{ 
	}

	protected virtual void TurnOn() 
	{ 
	}

	protected override void OnFixedUpdate()
	{
		if ( Networking.IsHost )
		{
			Tick();
		}
	}

	protected override void OnDisabled()
	{
		if ( Networking.IsHost )
		{
			TurnOff();
		}
	}

	protected override void OnEnabled()
	{
		if ( Networking.IsHost )
		{
			TurnOn();
		}
	}

	protected void Emit( SignalOutput output, bool value )
	{
		output.Emit( this, value );
	}

	protected void Emit( SignalOutput output, float value )
	{
		if ( !float.IsFinite( value ) )
		{
			value = 0f;
		}

		output.Emit( this, value );
	}

	protected void Emit( PipworksStringPort output, string value )
	{
		if ( !output.IsValid() )
		{
			return;
		}

		value = value ?? "";

		if ( value.Length > MaxStringLength )
		{
			value = value.Substring( 0, MaxStringLength );
		}

		output.Value = value;
	}

	protected string Read( PipworksStringPort input )
	{
		if ( !input.IsValid() )
		{
			return "";
		}

		return input.Value ?? "";
	}

	protected bool IsWired( PipworksStringPort input )
	{
		return input.IsValid();
	}

	protected PipworksStringPort StringOutput( string name )
	{
		return PipworksStringPort.Ensure( GameObject, name );
	}
}

public sealed class PipworksGateRegistry
{
	public sealed class GateInfo
	{
		public string Name;
		public string ClassName;
		public string Title;
		public string Category;
	}

	public sealed class GatePrefabInfo
	{
		public string Name;
		public string Path;
		public string Title;
	}

	static readonly PipworksGateRegistry registry = new();
	readonly Dictionary<string, GateInfo> gates = new();
	readonly Dictionary<string, GatePrefabInfo> prefabs = new();

	public static void Add( string gateName, string className, string title, string category )
	{
		if ( Game.TypeLibrary.GetType<Component>( className ) is null )
		{
			Log.Warning( $"Gate '{gateName}' wasn't added: there's no component class called '{className}'." );
			return;
		}

		var info = new GateInfo();
		info.Name = gateName;
		info.ClassName = className;
		info.Title = title;
		info.Category = category;

		registry.gates[gateName] = info;

		Log.Info( $"Added gate: {gateName} ({className})" );
	}

	public static void AddPrefab( string prefabName, string path, string title )
	{
		if ( !GameObject.GetPrefab( path ).IsValid() )
		{
			Log.Warning( $"Prefab '{prefabName}' wasn't added: there's no prefab at '{path}'." );
			return;
		}

		var info = new GatePrefabInfo();
		info.Name = prefabName;
		info.Path = path;
		info.Title = title;

		registry.prefabs[prefabName] = info;

		Log.Info( $"Added gate prefab: {prefabName} ({path})" );
	}

	public static GateInfo Find( string name )
	{
		return registry.gates.TryGetValue( name, out var info ) ? info : null;
	}

	public static List<GateInfo> All()
	{
		return registry.gates.Values.ToList();
	}

	public static GatePrefabInfo FindPrefab( string name )
	{
		return registry.prefabs.TryGetValue( name, out var info ) ? info : null;
	}

	public static List<GatePrefabInfo> AllPrefabs()
	{
		return registry.prefabs.Values.ToList();
	}

	public static PipworksGate Create( string name, GameObject go )
	{
		if ( !registry.gates.TryGetValue( name, out var info ) )
		{
			return null;
		}

		var description = Game.TypeLibrary.GetType<Component>( info.ClassName );

		if ( description is null )
		{
			Log.Warning( $"Gate '{name}' uses class '{info.ClassName}', which doesn't exist." );
			return null;
		}

		var gate = go.Components.Create( description ) as PipworksGate;

		if ( gate is null )
		{
			Log.Warning( $"Gate '{name}' uses class '{info.ClassName}', which isn't a PipworksGate." );
		}

		return gate;
	}

	public static GameObject Instantiate( string gateName, string prefabName, Transform transform )
	{
		var prefabInfo = FindPrefab( prefabName );

		if ( prefabInfo is null )
		{
			return null;
		}

		var prefab = GameObject.GetPrefab( prefabInfo.Path );

		if ( !prefab.IsValid() )
		{
			Log.Warning( $"Prefab '{prefabName}' at '{prefabInfo.Path}' couldn't be loaded." );
			return null;
		}

		var go = prefab.Clone( new CloneConfig { Transform = transform, StartEnabled = false } );

		if ( !go.IsValid() )
		{
			return null;
		}
		
		var gateInfo = Find( gateName );
		go.Name = gateInfo.Category + " " + gateInfo.Title + " Gate";

		if ( Create( gateName, go ) is null )
		{
			go.Destroy();
			return null;
		}

		return go;
	}
}

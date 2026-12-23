using Sandbox.UI;

[Title( "Display" )]
[Icon( "monitor" )]
[ClassName( "pipworks_display" )]
[Group( "Pipworks" )]
public sealed class PipworksDisplayTool : ToolMode, ICustomSettingsSheet
{
	[Property, Hide]
	public string Prefab { get; set; } = "";

	[Property, Range( 0f, 6f ), Step( 1f )]
	public int Decimals { get; set; } = 2;

	[Property]
	public Color Color { get; set; } = Color.White;

	[Property, Range( 10f, 100f ), Step( 5f )]
	public float Size { get; set; } = 40f;

	public override string Description => "Place a display that shows a number or text.";

	public override bool UseSnapGrid => true;

	protected override bool ShouldDisplaySnapGrid( GameObject go )
	{
		return !go.GetComponentInParent<PipworksDisplay>( true ).IsValid() && base.ShouldDisplaySnapGrid( go );
	}

	protected override void OnStart()
	{
		base.OnStart();

		RegisterAction( ToolInput.Primary, PrimaryHint, OnPlace );
		RegisterAction( ToolInput.Secondary, SecondaryHint, OnPlaceNoWeld );
	}

	string PrimaryHint() => FindDisplay( TraceSelect() ).IsValid() ? "Update display" : "Place display";
	string SecondaryHint() => "Place display without welding";

	public void BuildSettingsSheet( Panel body )
	{
		body.AddChild<PipworksDisplaySheet>().Bind( this );
	}

	public PipworksDisplayRegistry.DisplayPrefabInfo ChosenPrefab()
	{
		var info = PipworksDisplayRegistry.Find( Prefab );

		if ( info is not null )
		{
			return info;
		}

		var all = PipworksDisplayRegistry.All();

		if ( all.Count == 0 )
		{
			return null;
		}

		var firstPrefab = all.First();

		Prefab = firstPrefab.Name;

		return firstPrefab;
	}

	public override void OnControl()
	{
		var select = TraceSelect();
		IsValidState = select.IsValid() && !select.IsPlayer && ChosenPrefab() is not null && ( select.IsWorld || OwnableExtensions.HasAccess( select.GameObject, Connection.Local ) );

		base.OnControl();

		if ( IsValidState && !FindDisplay( select ).IsValid() )
		{
			DrawPlacementPreview( select );
		}
	}

	void DrawPlacementPreview( SelectionPoint select )
	{
		var info = ChosenPrefab();
		var prefab = GameObject.GetPrefab( info.Path );

		if ( !prefab.IsValid() )
		{
			return;
		}

		DebugOverlay.GameObject( prefab, transform: PipworksPlacement.Get( select, prefab ), castShadows: true, color: Color.White.WithAlpha( 0.9f ) );
	}

	static PipworksDisplay FindDisplay( SelectionPoint select )
	{
		if ( !select.IsValid() || select.IsWorld || select.IsPlayer || !select.GameObject.IsValid() )
		{
			return null;
		}

		return select.GameObject.GetComponentInParent<PipworksDisplay>( true );
	}

	void OnPlace() => Place( false );
	void OnPlaceNoWeld() => Place( true );

	void Place( bool noWeld )
	{
		var select = TraceSelect();
		var prefab = ChosenPrefab();

		if ( !select.IsValid() || select.IsPlayer )
		{
			return;
		}

		if ( !noWeld && FindDisplay( select ).IsValid() )
		{
			Apply( select, Decimals, Color, Size );
			ShootEffects( select );
			return;
		}

		if ( prefab is null )
		{
			return;
		}

		Spawn( select, prefab.Name, noWeld, Decimals, Color, Size );
		ShootEffects( select );
	}

	static void Configure( PipworksDisplay display, int decimals, Color color, float size )
	{
		display.Decimals = Math.Clamp( decimals, 0, 6 );
		display.Color = color;
		display.Size = Math.Clamp( size, 10f, 100f );
	}

	[Rpc.Host( NetFlags.OwnerOnly )]
	public void Apply( SelectionPoint point, int decimals, Color color, float size )
	{
		if ( !FireToolAction( ToolInput.Primary ) )
		{
			return;
		}

		if ( !point.IsValid() || point.IsPlayer || !CanTarget( point ) )
		{
			return;
		}

		var display = FindDisplay( point );

		if ( !display.IsValid() )
		{
			return;
		}

		Configure( display, decimals, color, size );

		FirePostToolAction( ToolInput.Primary );
	}

	[Rpc.Host( NetFlags.OwnerOnly )]
	public void Spawn( SelectionPoint point, string prefabName, bool noWeld, int decimals, Color color, float size )
	{
		var input = noWeld ? ToolInput.Secondary : ToolInput.Primary;

		if ( !FireToolAction( input ) )
		{
			return;
		}

		if ( !point.IsValid() || point.IsPlayer || !CanTarget( point ) )
		{
			return;
		}

		var prefabInfo = PipworksDisplayRegistry.Find( prefabName );

		if ( prefabInfo is null )
		{
			return;
		}

		var prefab = GameObject.GetPrefab( prefabInfo.Path );

		if ( !prefab.IsValid() )
		{
			return;
		}

		var transform = PipworksPlacement.Get( point, prefab );
		var go = PipworksDisplayRegistry.Instantiate( prefabName, transform );

		if ( !go.IsValid() )
		{
			return;
		}

		var display = go.GetComponent<PipworksDisplay>( true );

		if ( display.IsValid() )
		{
			Configure( display, decimals, color, size );
		}

		go.Tags.Add( "removable" );
		go.Tags.Add( "constraint" );

		if ( !noWeld )
		{
			PipworksPlacement.Weld( go, point );
		}

		ApplyPhysicsProperties( go );

		SetOwner( go );
		go.NetworkSpawn( true, null );
		Track( go );
		AddUndoObject( go, prefabInfo.Title + " Display" );

		CheckContraptionStats( point.GameObject );

		FirePostToolAction( input );
	}
}

public sealed class PipworksDisplaySheet : Panel
{
	PipworksDisplayTool tool;
	PipworksPrefabGrid grid;

	public void Bind( PipworksDisplayTool target )
	{
		tool = target;

		Style.FlexDirection = FlexDirection.Column;
		Style.Width = Length.Percent( 100 );
		Style.FlexShrink = 0;

		var rows = PipworksSheet.AddGroup( this, null );

		grid = PipworksSheet.AddWideRow( rows, "Model" ).AddChild<PipworksPrefabGrid>();
		grid.EmptyText = "No display prefabs are registered yet.";
		grid.OnSelect = ChoosePrefab;

		var settings = AddChild<UISheet>();
		settings.Target = Game.TypeLibrary.GetSerializedObject( tool ).Where( x => UISheet.PropertiesAndButtons( x ) ).ToList();

		RebuildPrefabs();
	}

	public override void Tick()
	{
		base.Tick();

		if ( tool is null )
		{
			return;
		}

		if ( PipworksDisplayRegistry.All().Count != grid.Count )
		{
			RebuildPrefabs();
		}

		if ( tool.Prefab != grid.Selected )
		{
			grid.Select( tool.Prefab );
		}
	}

	void RebuildPrefabs()
	{
		grid.Clear();

		foreach ( var info in PipworksDisplayRegistry.All() )
		{
			grid.Add( info.Name, info.Path, info.Title );
		}

		var chosen = tool.ChosenPrefab();

		grid.Select( chosen is not null ? chosen.Name : null );
	}

	void ChoosePrefab( string prefab )
	{
		tool.Prefab = prefab;
	}
}

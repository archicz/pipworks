using Sandbox.UI;

[Title( "Gate" )]
[Icon( "memory" )]
[ClassName( "pipworks_gate" )]
[Group( "Pipworks" )]
public sealed class PipworksGateTool : ToolMode, ICustomSettingsSheet
{
	[Property]
	public string Gate { get; set; } = "";

	[Property]
	public string Prefab { get; set; } = "";

	public override string Description => "Place a gate you can wire with Pips.";

	public override bool UseSnapGrid => true;

	protected override void OnStart()
	{
		base.OnStart();

		RegisterAction( ToolInput.Primary, PrimaryHint, OnPlace );
		RegisterAction( ToolInput.Secondary, SecondaryHint, OnPlaceNoWeld );
	}

	string PrimaryHint() => "Place gate";
	string SecondaryHint() => "Place gate without welding";
	
	public void BuildSettingsSheet( Panel body )
	{
		body.AddChild<PipworksGateSheet>().Bind( this );
	}
	
	public PipworksGateRegistry.GateInfo Chosen()
	{
		var info = PipworksGateRegistry.Find( Gate );
		
		if ( info is not null ) 
		{
			return info;   
		}

		var all = PipworksGateRegistry.All();
		
		if ( all.Count == 0 ) 
		{
            return null;   
		}
		
		var firstGate = all.First();

		Gate = firstGate.Name;
		
		return firstGate;
	}

	public PipworksGateRegistry.GatePrefabInfo ChosenPrefab()
	{
		var info = PipworksGateRegistry.FindPrefab( Prefab );

		if ( info is not null )
		{
			return info;
		}

		var all = PipworksGateRegistry.AllPrefabs();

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
		IsValidState = select.IsValid() && !select.IsPlayer && Chosen() is not null && ChosenPrefab() is not null && (select.IsWorld || OwnableExtensions.HasAccess( select.GameObject, Connection.Local ));

		base.OnControl();

		if ( IsValidState )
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

	void OnPlace() => Place( false );
	void OnPlaceNoWeld() => Place( true );

	void Place( bool noWeld )
	{
		var select = TraceSelect();
		var info = Chosen();
		var prefab = ChosenPrefab();

		if ( !select.IsValid() || select.IsPlayer || info is null || prefab is null )
		{
			return;
		}

		Spawn( select, info.Name, prefab.Name, noWeld );
		ShootEffects( select );
	}

	[Rpc.Host( NetFlags.OwnerOnly )]
	public void Spawn( SelectionPoint point, string gateName, string prefabName, bool noWeld )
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

		var info = PipworksGateRegistry.Find( gateName );

		if ( info is null )
		{
			return;
		}

		var prefabInfo = PipworksGateRegistry.FindPrefab( prefabName );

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
		var go = PipworksGateRegistry.Instantiate( gateName, prefabName, transform );

		if ( !go.IsValid() )
		{
			return;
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
		AddUndoObject( go, info.Title );

		CheckContraptionStats( point.GameObject );

		FirePostToolAction( input );
	}
}

public sealed class PipworksGateSheet : Panel
{
	PipworksGateTool tool;
	PipworksPrefabGrid grid;
	TextEntry search;
	Panel list;

	readonly HashSet<string> collapsed = new();

	string shownSearch;
	string shownGate;
	int shownCount = -1;
	int shownFolds = -1;

	public void Bind( PipworksGateTool target )
	{
		tool = target;

		AddClass( "pipworks-gates" );
		StyleSheet.Load( "/pipworks/tools/gate.scss" );

		Style.FlexDirection = FlexDirection.Column;
		Style.Width = Length.Percent( 100 );
		Style.FlexShrink = 0;

		var rows = PipworksSheet.AddGroup( this, null );

		grid = PipworksSheet.AddWideRow( rows, "Model" ).AddChild<PipworksPrefabGrid>();
		grid.EmptyText = "No gate prefabs are registered yet.";
		grid.OnSelect = ChoosePrefab;

		var picker = PipworksSheet.AddWideRow( rows, "Gate" ).AddChild<Panel>( "pipworks-gate-picker" );

		search = picker.AddChild<TextEntry>( "pipworks-search" );
		search.Placeholder = "Search gates";

		list = picker.AddChild<Panel>( "pipworks-list" );

		RebuildPrefabs();
		RebuildList();
	}

	public override void Tick()
	{
		base.Tick();

		if ( tool is null )
		{
			return;
		}

		if ( PipworksGateRegistry.AllPrefabs().Count != grid.Count )
		{
			RebuildPrefabs();
		}

		if ( tool.Prefab != grid.Selected )
		{
			grid.Select( tool.Prefab );
		}

		if ( search.Text != shownSearch || tool.Gate != shownGate || PipworksGateRegistry.All().Count != shownCount || collapsed.Count != shownFolds )
		{
			RebuildList();
		}
	}

	void RebuildPrefabs()
	{
		grid.Clear();

		foreach ( var info in PipworksGateRegistry.AllPrefabs() )
		{
			grid.Add( info.Name, info.Path, info.Title );
		}

		var chosen = tool.ChosenPrefab();

		grid.Select( chosen is not null ? chosen.Name : null );
	}

	void RebuildList()
	{
		list.DeleteChildren( true );

		var gates = PipworksGateRegistry.All();
		var chosen = tool.Chosen();
		var filter = (search.Text ?? "").Trim().ToLowerInvariant();
		var searching = filter.Length > 0;

		shownSearch = search.Text;
		shownGate = tool.Gate;
		shownCount = gates.Count;
		shownFolds = collapsed.Count;

		if ( gates.Count == 0 )
		{
			list.AddChild<Label>( "pipworks-empty" ).Text = "No gates are registered yet.";
			return;
		}

		var categories = new List<string>();

		foreach ( var info in gates )
		{
			var category = string.IsNullOrWhiteSpace( info.Category ) ? "Other" : info.Category;

			if ( !categories.Contains( category ) )
			{
				categories.Add( category );
			}
		}

		var shown = 0;

		foreach ( var category in categories )
		{
			var matches = new List<PipworksGateRegistry.GateInfo>();

			foreach ( var info in gates )
			{
				var own = string.IsNullOrWhiteSpace( info.Category ) ? "Other" : info.Category;

				if ( own != category )
				{
					continue;
				}

				if ( searching && !Matches( info, filter ) )
				{
					continue;
				}

				matches.Add( info );
			}

			if ( matches.Count == 0 )
			{
				continue;
			}

			shown += matches.Count;

			var open = ( searching || !collapsed.Contains( category ) );

			var section = list.AddChild<Panel>( "pipworks-category" );

			var header = section.AddChild<Panel>( "pipworks-category-header" );
			header.AddChild<IconPanel>( "pipworks-chevron" ).Text = open ? "expand_more" : "chevron_right";
			header.AddChild<Label>( "pipworks-category-name" ).Text = category;
			header.AddChild<Label>( "pipworks-count" ).Text = matches.Count.ToString();

			var name = category;
			header.AddEventListener( "onclick", () => Toggle( name ) );

			if ( !open )
			{
				continue;
			}

			var body = section.AddChild<Panel>( "pipworks-category-body" );

			foreach ( var info in matches )
			{
				AddRow( body, info, chosen is not null && chosen.Name == info.Name );
			}
		}

		if ( shown == 0 )
		{
			list.AddChild<Label>( "pipworks-empty" ).Text = "No gates match your search.";
		}
	}

	void AddRow( Panel body, PipworksGateRegistry.GateInfo info, bool selected )
	{
		var row = body.AddChild<Panel>( "pipworks-row" );
		row.SetClass( "selected", selected );

		row.AddChild<IconPanel>( "pipworks-icon" ).Text = "memory";
		row.AddChild<Label>( "pipworks-title" ).Text = info.Title;
		row.AddChild<IconPanel>( "pipworks-check" ).Text = "check";

		var gate = info.Name;
		row.AddEventListener( "onclick", () => Choose( gate ) );
	}

	static bool Matches( PipworksGateRegistry.GateInfo info, string filter )
	{
		return (info.Title ?? "").ToLowerInvariant().Contains( filter )
			|| (info.Category ?? "").ToLowerInvariant().Contains( filter )
			|| (info.Name ?? "").ToLowerInvariant().Contains( filter );
	}

	void Toggle( string category )
	{
		if ( !collapsed.Remove( category ) )
		{
			collapsed.Add( category );
		}

		RebuildList();
	}

	void Choose( string gate )
	{
		tool.Gate = gate;
		RebuildList();
	}

	void ChoosePrefab( string prefab )
	{
		tool.Prefab = prefab;
	}
}


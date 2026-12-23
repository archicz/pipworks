public sealed class PipworksPrefabGrid : Panel
{
	public sealed class Item
	{
		public string Name;
		public string Path;
		public string Title;
	}

	readonly List<Item> items = new();
	readonly Dictionary<string, Panel> cells = new();

	string selected;

	public System.Action<string> OnSelect;

	public string Selected => selected;

	public int Count => items.Count;

	public string EmptyText { get; set; } = "Nothing to choose from.";

	public PipworksPrefabGrid()
	{
		AddClass( "pipworks-prefab-grid" );
		StyleSheet.Load( "/pipworks/ui/prefab_grid.scss" );

		Rebuild();
	}

	public void Clear()
	{
		items.Clear();
		Rebuild();
	}

	public void Add( string name, string path, string title )
	{
		var item = new Item();
		item.Name = name;
		item.Path = path;
		item.Title = title;

		items.Add( item );
		Rebuild();
	}

	public void Select( string name )
	{
		selected = name;

		foreach ( var pair in cells )
		{
			pair.Value.SetClass( "selected", pair.Key == name );
		}
	}

	void Rebuild()
	{
		DeleteChildren( true );
		cells.Clear();

		SetClass( "empty", items.Count == 0 );
		SetClass( "scrolls", items.Count > 9 );

		if ( items.Count == 0 )
		{
			AddChild<Label>( "pipworks-prefab-grid-empty" ).Text = EmptyText;
			return;
		}

		foreach ( var item in items )
		{
			var cell = AddChild<Panel>( "resource-cell" );
			cell.SetClass( "selected", item.Name == selected );
			cell.Style.SetBackgroundImage( $"thumb:{item.Path}" );
			cell.Tooltip = item.Title;

			cells[item.Name] = cell;

			var name = item.Name;
			cell.AddEventListener( "onclick", () => Pick( name ) );
		}
	}

	void Pick( string name )
	{
		Select( name );
		OnSelect?.Invoke( name );
	}
}

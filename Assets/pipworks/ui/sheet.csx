public static class PipworksSheet
{
	public static Panel AddGroup( Panel parent, string title )
	{
		var group = parent.AddChild<Panel>( "sheet-group" );

		if ( !string.IsNullOrWhiteSpace( title ) )
		{
			var header = group.AddChild<Panel>( "header" );
			header.AddChild<Label>( "title" ).Text = title;
		}

		return group.AddChild<Panel>( "rows" );
	}

	public static Panel AddWideRow( Panel rows, string title )
	{
		var row = rows.AddChild<Panel>( "sheet-row" );
		row.AddClass( "wide" );
		row.AddChild<Label>( "label" ).Text = title;

		return row.AddChild<Panel>( "control" );
	}
}


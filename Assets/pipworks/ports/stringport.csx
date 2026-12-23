[Title( "String" ), Icon( "text_fields" ), Hide, SignalOutput]
public sealed class PipworksStringPort : Component, ISignalDisplayName
{
	[Property, Sync( SyncFlags.FromHost )]
	public string PortName { get; set; } = "";

	[Property, Sync( SyncFlags.FromHost )]
	public string Value { get; set; } = "";
	
	public string SignalDisplayName => PortName;

	public static PipworksStringPort Ensure( GameObject go, string name )
	{
		foreach ( var port in go.GetComponents<PipworksStringPort>( true ) )
		{
			if ( port.PortName == name )
			{
				return port;
			}
		}

		var created = go.AddComponent<PipworksStringPort>();
		created.PortName = name;

		go.Network.Refresh();

		return created;
	}
}
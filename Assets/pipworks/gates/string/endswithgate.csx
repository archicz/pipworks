PipworksGateRegistry.Add( "string_ends_with", nameof( PipworksStringEndsWithGate ), "Ends With", "String" );

[Title( "String Ends With Gate" )]
public sealed class PipworksStringEndsWithGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort Find { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		var find = Read( Find );

		Emit( Out, find.Length > 0 && Read( Text ).EndsWith( find, StringComparison.Ordinal ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

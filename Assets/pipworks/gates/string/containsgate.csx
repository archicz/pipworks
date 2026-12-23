PipworksGateRegistry.Add( "string_contains", nameof( PipworksStringContainsGate ), "Contains", "String" );

[Title( "String Contains Gate" )]
public sealed class PipworksStringContainsGate : PipworksGate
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

		Emit( Out, find.Length > 0 && Read( Text ).Contains( find, StringComparison.Ordinal ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

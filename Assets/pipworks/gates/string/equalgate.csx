PipworksGateRegistry.Add( "string_equal", nameof( PipworksStringEqualGate ), "Equal", "String" );

[Title( "String Equal Gate" )]
public sealed class PipworksStringEqualGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort A { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	string logged;

	protected override void Tick()
	{
		var a = Read( A );
		var b = Read( B );

		Emit( Out, IsWired( A ) && IsWired( B ) && a == b );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

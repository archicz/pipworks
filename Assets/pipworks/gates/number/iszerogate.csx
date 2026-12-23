PipworksGateRegistry.Add( "number_is_zero", nameof( PipworksNumberIsZeroGate ), "Is Zero", "Number" );

[Title( "Number Is Zero Gate" )]
public sealed class PipworksNumberIsZeroGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, Value == 0f );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

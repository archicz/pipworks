PipworksGateRegistry.Add( "logic_constant", nameof( PipworksConstantGate ), "Constant", "Logic" );

[Title( "Constant Gate" )]
public sealed class PipworksConstantGate : PipworksGate
{
	[Property, ClientEditable, Pip.Toggle, Title( "Logic Constant" )]
	public bool Value { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		Emit( Out, Value );
	}

	protected override void TurnOff()
	{
		Emit( Out, false );
	}
}

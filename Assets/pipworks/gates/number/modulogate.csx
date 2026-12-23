PipworksGateRegistry.Add( "number_modulo", nameof( PipworksNumberModuloGate ), "Modulo", "Number" );

[Title( "Number Modulo Gate" )]
public sealed class PipworksNumberModuloGate : PipworksGate
{
	[SignalInput]
	public float A { get; set; }

	[SignalInput]
	public float B { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		if ( B == 0f )
		{
			Emit( Out, 0f );
			return;
		}

		Emit( Out, A - B * MathF.Floor( A / B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}

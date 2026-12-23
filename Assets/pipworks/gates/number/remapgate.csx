PipworksGateRegistry.Add( "number_remap", nameof( PipworksNumberRemapGate ), "Remap", "Number" );

[Title( "Number Remap Gate" )]
public sealed class PipworksNumberRemapGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[SignalInput]
	public float InMin { get; set; }

	[SignalInput]
	public float InMax { get; set; }

	[SignalInput]
	public float OutMin { get; set; }

	[SignalInput]
	public float OutMax { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	protected override void Tick()
	{
		if ( InMin == InMax )
		{
			Emit( Out, OutMin );
			return;
		}

		var t = ( Value - InMin ) / ( InMax - InMin );

		Emit( Out, OutMin + ( OutMax - OutMin ) * t );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
	}
}

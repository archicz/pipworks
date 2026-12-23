PipworksGateRegistry.Add( "string_lower", nameof( PipworksStringLowerGate ), "Lower", "String" );

[Title( "String Lower Gate" )]
public sealed class PipworksStringLowerGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	PipworksStringPort Out;

	protected override void TurnOn()
	{
		Out = StringOutput( "Out" );
	}

	protected override void Tick()
	{
		if ( !Out.IsValid() )
		{
			TurnOn();
		}

		Emit( Out, Read( Text ).ToLowerInvariant() );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

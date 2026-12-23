PipworksGateRegistry.Add( "string_upper", nameof( PipworksStringUpperGate ), "Upper", "String" );

[Title( "String Upper Gate" )]
public sealed class PipworksStringUpperGate : PipworksGate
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

		Emit( Out, Read( Text ).ToUpperInvariant() );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

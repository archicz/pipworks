PipworksGateRegistry.Add( "string_trim", nameof( PipworksStringTrimGate ), "Trim", "String" );

[Title( "String Trim Gate" )]
public sealed class PipworksStringTrimGate : PipworksGate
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

		Emit( Out, Read( Text ).Trim() );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

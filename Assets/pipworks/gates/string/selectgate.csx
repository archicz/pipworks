PipworksGateRegistry.Add( "string_select", nameof( PipworksStringSelectGate ), "Select", "String" );

[Title( "String Select Gate" )]
public sealed class PipworksStringSelectGate : PipworksGate
{
	[SignalInput]
	public bool Select { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort A { get; set; }

	[Property, Hide, SignalInput]
	public PipworksStringPort B { get; set; }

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

		Emit( Out, Select ? Read( B ) : Read( A ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

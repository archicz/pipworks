PipworksGateRegistry.Add( "string_concat", nameof( PipworksStringConcatGate ), "Concat", "String" );

[Title( "String Concat Gate" )]
public sealed class PipworksStringConcatGate : PipworksGate
{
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

		Emit( Out, Read( A ) + Read( B ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

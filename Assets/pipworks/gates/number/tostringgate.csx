PipworksGateRegistry.Add( "number_to_string", nameof( PipworksNumberToStringGate ), "To String", "Number" );

[Title( "Number To String Gate" )]
public sealed class PipworksNumberToStringGate : PipworksGate
{
	[SignalInput]
	public float Value { get; set; }

	[SignalInput]
	public float Decimals { get; set; }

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

		var decimals = (int)Math.Clamp( float.IsFinite( Decimals ) ? Decimals : 0f, 0f, 6f );

		Emit( Out, Value.ToString( "F" + decimals, System.Globalization.CultureInfo.InvariantCulture ) );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

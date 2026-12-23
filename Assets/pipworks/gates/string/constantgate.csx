PipworksGateRegistry.Add( "string_constant", nameof( PipworksStringConstantGate ), "Constant", "String" );

[Title( "String Constant Gate" )]
public sealed class PipworksStringConstantGate : PipworksGate
{
	[Property, ClientEditable, Title( "String Constant" )]
	public string Text { get; set; } = "Text";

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

		Emit( Out, Text ?? "" );
	}

	protected override void TurnOff()
	{
		Emit( Out, "" );
	}
}

PipworksGateRegistry.Add( "string_to_number", nameof( PipworksStringToNumberGate ), "To Number", "String" );

[Title( "String To Number Gate" )]
public sealed class PipworksStringToNumberGate : PipworksGate
{
	[Property, Hide, SignalInput]
	public PipworksStringPort Text { get; set; }

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Analog( Default = true )]
	public SignalOutput Out { get; set; } = new();

	[Property, Sync( SyncFlags.FromHost ), Hide, SignalOutput.Bool]
	public SignalOutput Valid { get; set; } = new();

	protected override void Tick()
	{
		var valid = float.TryParse( Read( Text ).Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var value ) && float.IsFinite( value );

		Emit( Out, valid ? value : 0f );
		Emit( Valid, valid );
	}

	protected override void TurnOff()
	{
		Emit( Out, 0f );
		Emit( Valid, false );
	}
}

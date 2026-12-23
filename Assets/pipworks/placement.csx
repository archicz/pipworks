public static class PipworksPlacement
{
	public static Transform Get( SelectionPoint select, GameObject prefab )
	{
		var surface = select.WorldTransform();
		var lift = 0f;
		var renderer = prefab.GetComponentInChildren<ModelRenderer>( true );

		if ( renderer.IsValid() && renderer.Model is not null )
		{
			lift = -renderer.Model.Bounds.Transform( renderer.WorldTransform ).Mins.z;
		}

		return new Transform( surface.Position + surface.Rotation.Forward * lift, surface.Rotation * new Angles( 90, 0, 0 ) );
	}

	public static void Weld( GameObject go, SelectionPoint point )
	{
		var body = go.GetComponentInChildren<Rigidbody>( true );
		var host = body.IsValid() ? body.GameObject : go;

		var joint = host.AddComponent<FixedJoint>();
		joint.Attachment = Joint.AttachmentMode.LocalFrames;
		joint.LocalFrame2 = point.GetWeldFrame( host.WorldTransform );
		joint.LocalFrame1 = new Transform();
		joint.AngularFrequency = 0;
		joint.LinearFrequency = 0;
		joint.Body = point.GameObject;
		joint.EnableCollision = false;
	}
}

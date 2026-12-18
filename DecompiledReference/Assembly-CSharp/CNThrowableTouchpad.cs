using UnityEngine;

public class CNThrowableTouchpad : CNTouchpad
{
	[SerializeField]
	[HideInInspector]
	private float _speedDecay = 0.9f;

	public float SpeedDecay
	{
		get
		{
			return _speedDecay;
		}
		set
		{
			_speedDecay = value;
		}
	}

	protected override void ResetControlState()
	{
		IsCurrentlyTweaking = false;
		OnFingerLifted();
	}

	protected override void Update()
	{
		base.Update();
		if (CurrentAxisValues.sqrMagnitude <= 0.001f)
		{
			CurrentAxisValues = Vector2.zero;
			return;
		}
		CurrentAxisValues *= SpeedDecay;
		OnControllerMoved(CurrentAxisValues);
	}
}

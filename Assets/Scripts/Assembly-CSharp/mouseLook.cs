using UnityEngine;

public class mouseLook : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		float axis = (MobileInput.TouchMode ? 0f : Input.GetAxis("Mouse X")) + MobileInput.Look.x;
		Vector3 eulers = new Vector3(0f, axis, 0f);
		base.transform.Rotate(eulers);
	}
}

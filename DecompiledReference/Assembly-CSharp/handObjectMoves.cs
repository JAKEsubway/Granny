using UnityEngine;

public class handObjectMoves : MonoBehaviour
{
	private Vector3 vectOffset;

	public GameObject goFollow;

	[SerializeField]
	private float speed = 3f;

	private void Start()
	{
		vectOffset = transform.position - goFollow.transform.position;
	}

	private void Update()
	{
		transform.position = goFollow.transform.position + vectOffset;
		transform.rotation = Quaternion.Slerp(transform.rotation, goFollow.transform.rotation, speed * Time.deltaTime);
	}
}

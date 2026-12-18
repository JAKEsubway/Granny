using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(CharacterController))]
public class FPSControllerNEW : MonoBehaviour
{
	public Joystick moveTouchPad;

	public Joystick rotateTouchPad;

	public Transform cameraPivot;

	public float forwardSpeed;

	public float backwardSpeed;

	public float sidestepSpeed;

	public float jumpSpeed;

	public float inAirMultiplier;

	public Vector2 rotationSpeed;

	public float tiltPositiveYAxis;

	public float tiltNegativeYAxis;

	public float tiltXAxisMinimum;

	private Transform thisTransform;

	private CharacterController character;

	private Vector3 cameraVelocity;

	private Vector3 velocity;

	private bool canJump;

	public GameObject rotateControll;

	public GameObject footstepScriptHolder;

	public GameObject headBobAnimHolder;

	public bool day2;

	public bool day3;

	public bool playerCrouch;

	public int startingPitch;

	public object audio;

	public FPSControllerNEW()
	{
		forwardSpeed = 4f;
		backwardSpeed = 1f;
		sidestepSpeed = 1f;
		jumpSpeed = 8f;
		inAirMultiplier = 0.25f;
		rotationSpeed = new Vector2(50f, 25f);
		tiltPositiveYAxis = 0.6f;
		tiltNegativeYAxis = 0.4f;
		tiltXAxisMinimum = 0.1f;
		canJump = true;
		startingPitch = 4;
	}

	public virtual void Start()
	{
		thisTransform = (Transform)GetComponent(typeof(Transform));
		character = (CharacterController)GetComponent(typeof(CharacterController));
		GameObject gameObject = GameObject.Find("PlayerSpawn");
		if ((bool)gameObject)
		{
			thisTransform.position = gameObject.transform.position;
		}
	}

	public virtual void OnEndGame()
	{
		moveTouchPad.Disable();
		if ((bool)rotateTouchPad)
		{
			rotateTouchPad.Disable();
		}
		enabled = false;
	}

	public virtual void FixedUpdate()
	{
		Vector3 motion = thisTransform.TransformDirection(new Vector3(moveTouchPad.position.x, 0f, moveTouchPad.position.y));
		int num = 0;
		Vector3 eulerAngles = transform.eulerAngles;
		float num2 = (eulerAngles.x = num);
		Vector3 vector = (transform.eulerAngles = eulerAngles);
		int num3 = 0;
		Vector3 eulerAngles2 = transform.eulerAngles;
		float num4 = (eulerAngles2.z = num3);
		Vector3 vector3 = (transform.eulerAngles = eulerAngles2);
		motion.y = 0f;
		motion.Normalize();
		Vector2 vector5 = new Vector2(Mathf.Abs(moveTouchPad.position.x), Mathf.Abs(moveTouchPad.position.y));
		if (!(vector5.y <= vector5.x))
		{
			if (!(moveTouchPad.position.y <= -0.3f) && !(moveTouchPad.position.y >= 0.4f))
			{
				motion *= forwardSpeed * vector5.y;
				if (day2)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.6f;
				}
				else if (day3)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.6f;
				}
				else
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.6f;
				}
			}
			else if (!(moveTouchPad.position.y < 0.4f) && !(moveTouchPad.position.y >= 0.8f))
			{
				motion *= forwardSpeed * vector5.y;
				if (playerCrouch)
				{
					if (day2)
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.6f;
					}
					else if (day3)
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.6f;
					}
					else
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.6f;
					}
				}
				else if (day2)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.7f;
				}
				else if (day3)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.7f;
				}
				else
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.7f;
				}
			}
			else if (!(moveTouchPad.position.y < 0.8f) && !(moveTouchPad.position.y >= 1.5f))
			{
				motion *= forwardSpeed * vector5.y;
				if (playerCrouch)
				{
					if (day2)
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.6f;
					}
					else if (day3)
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.6f;
					}
					else
					{
						headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.6f;
					}
				}
				else if (day2)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 1f;
				}
				else if (day3)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 1f;
				}
				else
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 1f;
				}
			}
			else if (!(moveTouchPad.position.y <= -1.5f) && !(moveTouchPad.position.y >= -0.3f))
			{
				motion *= backwardSpeed * vector5.y;
				if (day2)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.6f;
				}
				else if (day3)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.6f;
				}
				else
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.6f;
				}
			}
		}
		else if (!(vector5.y >= vector5.x))
		{
			motion *= sidestepSpeed * vector5.x;
			if (playerCrouch)
			{
				if (day2)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.6f;
				}
				else if (day3)
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.6f;
				}
				else
				{
					headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.6f;
				}
			}
			else if (day2)
			{
				headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation2"].speed = 0.7f;
			}
			else if (day3)
			{
				headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation3"].speed = 0.7f;
			}
			else
			{
				headBobAnimHolder.GetComponent<Animation>()["HeadBobAnimation"].speed = 0.7f;
			}
		}
		else if (vector5.y != 1f && moveTouchPad.position.y != 0f)
		{
		}
		if (character.isGrounded)
		{
			bool flag = false;
			Joystick joystick = null;
			joystick = ((!rotateTouchPad) ? moveTouchPad : rotateTouchPad);
			if (!joystick.IsFingerDown())
			{
				canJump = true;
			}
			if (canJump && joystick.tapCount >= 2)
			{
				flag = true;
				canJump = false;
			}
			if (flag)
			{
				velocity = character.velocity;
				velocity.y = jumpSpeed;
			}
		}
		else
		{
			velocity.y += Physics.gravity.y * Time.deltaTime;
			motion.x *= inAirMultiplier;
			motion.z *= inAirMultiplier;
		}
		motion += velocity;
		motion += Physics.gravity;
		motion *= Time.deltaTime;
		character.Move(motion);
		if (character.isGrounded)
		{
			velocity = Vector3.zero;
		}
		if (character.isGrounded)
		{
			Vector2 vector6 = Vector2.zero;
			if ((bool)rotateTouchPad)
			{
				vector6 = rotateTouchPad.position;
			}
			else
			{
				Vector3 acceleration = Input.acceleration;
				float num5 = Mathf.Abs(acceleration.x);
				if (!(acceleration.z >= 0f) && !(acceleration.x >= 0f))
				{
					if (!(num5 < tiltPositiveYAxis))
					{
						vector6.y = (num5 - tiltPositiveYAxis) / (1f - tiltPositiveYAxis);
					}
					else if (!(num5 > tiltNegativeYAxis))
					{
						vector6.y = (0f - (tiltNegativeYAxis - num5)) / tiltNegativeYAxis;
					}
				}
				if (!(Mathf.Abs(acceleration.y) < tiltXAxisMinimum))
				{
					vector6.x = (0f - (acceleration.y - tiltXAxisMinimum)) / (1f - tiltXAxisMinimum);
				}
			}
			vector6.x *= rotationSpeed.x;
			vector6.y *= rotationSpeed.y;
			vector6 *= Time.deltaTime;
			thisTransform.Rotate(0f, vector6.x, 0f, Space.World);
			cameraPivot.Rotate(0f - vector6.y, 0f, 0f);
		}
		CharacterController component = GetComponent<CharacterController>();
		Vector3 vector7 = component.velocity;
		float magnitude = new Vector3(component.velocity.x, 0f, component.velocity.z).magnitude;
		if (!(magnitude <= 0f))
		{
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).isWalking = true;
		}
		else
		{
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).isWalking = false;
		}
	}

	public virtual void Main()
	{
	}
}

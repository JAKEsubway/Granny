using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class AIfollow : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024stopAndAttack_0024298 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024relativePos_0024299;

			internal Quaternion _0024rotation_0024300;

			internal AIfollow _0024self__0024301;

			public _0024(AIfollow self_)
			{
				_0024self__0024301 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				case 2:
					if (!_0024self__0024301.stopAndAttackPlayer)
					{
						_0024relativePos_0024299 = _0024self__0024301.target.position - _0024self__0024301.transform.position;
						_0024rotation_0024300 = Quaternion.LookRotation(_0024relativePos_0024299);
						_0024self__0024301.transform.rotation = Quaternion.RotateTowards(_0024self__0024301.transform.rotation, _0024rotation_0024300, Time.deltaTime * _0024self__0024301.RobotRotatespeed);
						_0024self__0024301.stopAndAttackPlayer = true;
						result = (Yield(3, new WaitForSeconds(6f)) ? 1 : 0);
						break;
					}
					goto IL_00e1;
				case 3:
					_0024self__0024301.stopAndAttackPlayer = false;
					goto IL_00e1;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00e1:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal AIfollow _0024self__0024302;

		public _0024stopAndAttack_0024298(AIfollow self_)
		{
			_0024self__0024302 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024302);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024stopfollowPlayer_0024303 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AIfollow _0024self__0024304;

			public _0024(AIfollow self_)
			{
				_0024self__0024304 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!_0024self__0024304.monsterIsFreezed)
					{
						if (_0024self__0024304.maniacSeePlayer)
						{
							_0024self__0024304.maniacSeePlayer = false;
							((maniacBreath)_0024self__0024304.breathSoundHolder.GetComponent(typeof(maniacBreath))).maniacBreathSlow();
						}
						_0024self__0024304.waypointWaitTime = true;
						_0024self__0024304.timerStop = false;
						result = (Yield(2, new WaitForSeconds(5f)) ? 1 : 0);
						break;
					}
					goto IL_00b9;
				case 2:
					_0024self__0024304.StartCoroutine(_0024self__0024304.randomNavAfterAttack());
					_0024self__0024304.FollowPlayer = false;
					goto IL_00b9;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b9:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal AIfollow _0024self__0024305;

		public _0024stopfollowPlayer_0024303(AIfollow self_)
		{
			_0024self__0024305 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024305);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024attackPlayer_0024306 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AIfollow _0024self__0024307;

			public _0024(AIfollow self_)
			{
				_0024self__0024307 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!_0024self__0024307.monsterIsFreezed)
					{
						_0024self__0024307.FollowPlayer = false;
						if (_0024self__0024307.PlayerVisible || !_0024self__0024307.PlayerVisible)
						{
							if (!_0024self__0024307.stopHittingPlayer)
							{
								_0024self__0024307.animationHolder.GetComponent<Animation>()["attack"].speed = 1.2f;
								_0024self__0024307.animationHolder.GetComponent<Animation>().CrossFade("attack");
								result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
								break;
							}
							_0024self__0024307.startHittingPlayer = false;
							_0024self__0024307.GetComponent<AudioSource>().Stop();
							goto IL_00f5;
						}
						if (!_0024self__0024307.PlayerVisible)
						{
							_0024self__0024307.stopHittingPlayer = true;
							_0024self__0024307.startHittingPlayer = false;
							_0024self__0024307.GetComponent<AudioSource>().Stop();
						}
					}
					goto IL_0144;
				case 2:
					_0024self__0024307.GetComponent<AudioSource>().Stop();
					_0024self__0024307.startHittingPlayer = true;
					goto IL_00f5;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00f5:
					_0024self__0024307.navComponent.speed = 0f;
					goto IL_0144;
					IL_0144:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal AIfollow _0024self__0024308;

		public _0024attackPlayer_0024306(AIfollow self_)
		{
			_0024self__0024308 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024308);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024randomNavAfterAttack_0024309 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal AIfollow _0024self__0024310;

			public _0024(AIfollow self_)
			{
				_0024self__0024310 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!_0024self__0024310.monsterIsFreezed)
					{
						_0024self__0024310.stopFollow = true;
						_0024self__0024310.FollowPlayer = false;
						_0024self__0024310.number = UnityEngine.Random.Range(1, 40);
						if (_0024self__0024310.number == 1f || _0024self__0024310.number == 2f)
						{
							_0024self__0024310.target = GameObject.Find("Nav1").transform;
						}
						if (_0024self__0024310.number == 3f || _0024self__0024310.number == 4f)
						{
							_0024self__0024310.target = GameObject.Find("Nav2").transform;
						}
						if (_0024self__0024310.number == 5f || _0024self__0024310.number == 6f)
						{
							_0024self__0024310.target = GameObject.Find("Nav3").transform;
						}
						if (_0024self__0024310.number == 7f || _0024self__0024310.number == 8f)
						{
							_0024self__0024310.target = GameObject.Find("Nav4").transform;
						}
						if (_0024self__0024310.number == 9f || _0024self__0024310.number == 10f)
						{
							_0024self__0024310.target = GameObject.Find("Nav5").transform;
						}
						if (_0024self__0024310.number == 11f || _0024self__0024310.number == 12f)
						{
							_0024self__0024310.target = GameObject.Find("Nav6").transform;
						}
						if (_0024self__0024310.number == 13f || _0024self__0024310.number == 14f)
						{
							_0024self__0024310.target = GameObject.Find("Nav7").transform;
						}
						if (_0024self__0024310.number == 15f || _0024self__0024310.number == 16f)
						{
							_0024self__0024310.target = GameObject.Find("Nav8").transform;
						}
						if (_0024self__0024310.number == 17f || _0024self__0024310.number == 18f)
						{
							_0024self__0024310.target = GameObject.Find("Nav9").transform;
						}
						if (_0024self__0024310.number == 19f || _0024self__0024310.number == 20f)
						{
							_0024self__0024310.target = GameObject.Find("Nav10").transform;
						}
						if (_0024self__0024310.number == 21f || _0024self__0024310.number == 22f)
						{
							_0024self__0024310.target = GameObject.Find("Nav11").transform;
						}
						if (_0024self__0024310.number == 23f || _0024self__0024310.number == 24f)
						{
							_0024self__0024310.target = GameObject.Find("Nav12").transform;
						}
						if (_0024self__0024310.number == 25f || _0024self__0024310.number == 26f)
						{
							_0024self__0024310.target = GameObject.Find("Nav13").transform;
						}
						if (_0024self__0024310.number == 27f || _0024self__0024310.number == 28f)
						{
							_0024self__0024310.target = GameObject.Find("Nav14").transform;
						}
						if (_0024self__0024310.number == 29f || _0024self__0024310.number == 30f)
						{
							_0024self__0024310.target = GameObject.Find("Nav15").transform;
						}
						if (_0024self__0024310.number == 31f || _0024self__0024310.number == 32f)
						{
							_0024self__0024310.target = GameObject.Find("Nav16").transform;
						}
						if (_0024self__0024310.number == 33f || _0024self__0024310.number == 34f)
						{
							_0024self__0024310.target = GameObject.Find("Nav17").transform;
						}
						if (_0024self__0024310.number == 35f || _0024self__0024310.number == 36f)
						{
							_0024self__0024310.target = GameObject.Find("Nav18").transform;
						}
						if (_0024self__0024310.number == 37f || _0024self__0024310.number == 39f)
						{
							_0024self__0024310.target = GameObject.Find("Nav19").transform;
						}
						result = (Yield(2, new WaitForSeconds(10f)) ? 1 : 0);
						break;
					}
					goto IL_062f;
				case 2:
					_0024self__0024310.navComponent.speed = 3.8f;
					if (_0024self__0024310.maniacMoving)
					{
						if (_0024self__0024310.navComponent.velocity != Vector3.zero)
						{
							_0024self__0024310.animationHolder.GetComponent<Animation>().CrossFade("Walk");
						}
						_0024self__0024310.animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
						_0024self__0024310.GetComponent<AudioSource>().clip = _0024self__0024310.maniacFootstepsWalk;
						_0024self__0024310.GetComponent<AudioSource>().Play();
					}
					else if (!_0024self__0024310.maniacMoving)
					{
						_0024self__0024310.animationHolder.GetComponent<Animation>().CrossFade("idle");
						_0024self__0024310.GetComponent<AudioSource>().Stop();
					}
					_0024self__0024310.attackingPlayer = false;
					Debug.Log("Now Move On!!");
					_0024self__0024310.Stucktimer = 0f;
					goto IL_062f;
				case 1:
					{
						result = 0;
						break;
					}
					IL_062f:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal AIfollow _0024self__0024311;

		public _0024randomNavAfterAttack_0024309(AIfollow self_)
		{
			_0024self__0024311 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024311);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024afterFollow_0024312 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(8f)) ? 1 : 0);
					break;
				case 2:
					Debug.Log("Now Move On!!");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			//yield-return decompiler failed: Method not found
			return new _0024();
		}
	}

	public Transform myTransform;

	public GameObject slendrina;

	public GameObject slendrinaBody;

	public Transform target;

	public Transform nav1;

	public Transform nav2;

	public Transform nav3;

	public Transform nav4;

	public Transform nav5;

	public Transform nav6;

	public Transform nav7;

	public Transform nav8;

	public Transform nav9;

	public Transform nav10;

	public Transform nav11;

	public Transform nav12;

	public Transform nav13;

	public Transform nav14;

	public Transform nav15;

	public Transform nav16;

	public Transform nav17;

	public Transform nav18;

	public Transform nav19;

	public Transform player;

	public NavMeshAgent navComponent;

	public bool timerOnOff;

	public bool timerStop;

	public bool seePlayer;

	public bool attackingPlayer;

	public bool FollowPlayer;

	public bool stopFollow;

	public bool robotdead;

	public bool playerHiding;

	public bool monsterSearch;

	public bool waypointWaitTime;

	public bool breakDoor;

	public bool startHittingPlayer;

	public bool stopHittingPlayer;

	public bool PlayerVisible;

	public bool DoorOpenVisible;

	public bool DoorClosedVisible;

	public bool garderobVisible;

	public bool stopAndAttackPlayer;

	public bool slendrinaActive;

	public bool waypointStop;

	public bool huntingPlayer;

	public float timer;

	public float Stucktimer;

	public bool StucktimerOnOff;

	public float Huntingtimer;

	public bool HuntingtimerOn;

	public float number;

	public float numberRoar;

	public GameObject animationHolder;

	public float damping;

	public int damp;

	public float rotationSpeed;

	public float seeRange;

	public float attackRange;

	public float stopFollowRange;

	public float distance;

	public float distanceWaypoint;

	private bool soundEffectPlay;

	public float RobotRotatespeed;

	public GameObject robotEyes;

	public GameObject yellowRay1;

	public GameObject yellowRay2;

	public GameObject RedRay;

	public GameObject monsterAnimHandDoor;

	public GameObject roboteyeBack;

	public GameObject monsterHeadAnim;

	public GameObject followSoundHolder;

	public GameObject roarSoundHolder;

	public GameObject FootstepSoundHolder;

	public GameObject BreathingSoundHolder;

	public GameObject musicHolder;

	public GameObject HuntmusicHolder;

	public bool PlayerDead;

	public bool ManiacSeeLocker;

	public bool ManiacOpenLocker;

	public bool seeLockerDoor;

	public bool seeSmashDoor;

	public GameObject LockerButtons;

	public float playerVisibleTimer;

	public float yellowRayLenght;

	public GameObject maniacHandSmash;

	public bool reduseraTimerHiding;

	public GameObject soundeffectsHolder;

	public AudioClip maniacFootstepsWalk;

	public AudioClip maniacFootstepsFollow;

	public bool maniacSeePlayer;

	public GameObject breathSoundHolder;

	public GameObject screamSoundHolder;

	public bool maniacMoving;

	public bool footstepPlaying;

	public float seeOpenDoorTimer;

	public float seeClosedDoorTimer;

	public float seeClosedGarderobDoorTimer;

	public bool monsterHurt;

	public GameObject monsterHand;

	public float timerCount2;

	public bool monsterIsFreezed;

	public bool disableMonster;

	public GameObject gameController;

	public AIfollow()
	{
		timerOnOff = true;
		damp = 5;
		seeRange = 10f;
		attackRange = 4f;
		stopFollowRange = 4f;
		RobotRotatespeed = 0.1f;
		seeOpenDoorTimer = 5f;
		seeClosedDoorTimer = 3f;
		seeClosedGarderobDoorTimer = 3f;
		timerCount2 = 2f;
	}

	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
		component.clip = maniacFootstepsWalk;
		component.Play();
		stopFollow = true;
		number = UnityEngine.Random.Range(1, 39);
		if (number == 1f || number == 2f)
		{
			target = GameObject.Find("Nav1").transform;
		}
		if (number == 3f || number == 4f)
		{
			target = GameObject.Find("Nav2").transform;
		}
		if (number == 5f || number == 6f)
		{
			target = GameObject.Find("Nav3").transform;
		}
		if (number == 7f || number == 8f)
		{
			target = GameObject.Find("Nav4").transform;
		}
		if (number == 9f || number == 10f)
		{
			target = GameObject.Find("Nav5").transform;
		}
		if (number == 11f || number == 12f)
		{
			target = GameObject.Find("Nav6").transform;
		}
		if (number == 13f || number == 14f)
		{
			target = GameObject.Find("Nav7").transform;
		}
		if (number == 15f || number == 16f)
		{
			target = GameObject.Find("Nav8").transform;
		}
		if (number == 17f || number == 18f)
		{
			target = GameObject.Find("Nav9").transform;
		}
		if (number == 19f || number == 20f)
		{
			target = GameObject.Find("Nav10").transform;
		}
		if (number == 21f || number == 22f)
		{
			target = GameObject.Find("Nav11").transform;
		}
		if (number == 23f || number == 24f)
		{
			target = GameObject.Find("Nav12").transform;
		}
		if (number == 25f || number == 26f)
		{
			target = GameObject.Find("Nav13").transform;
		}
		if (number == 27f || number == 28f)
		{
			target = GameObject.Find("Nav14").transform;
		}
		if (number == 29f || number == 30f)
		{
			target = GameObject.Find("Nav15").transform;
		}
		if (number == 31f || number == 32f)
		{
			target = GameObject.Find("Nav16").transform;
		}
		if (number == 33f || number == 34f)
		{
			target = GameObject.Find("Nav17").transform;
		}
		if (number == 35f || number == 36f)
		{
			target = GameObject.Find("Nav18").transform;
		}
		if (number == 37f || number == 38f)
		{
			target = GameObject.Find("Nav19").transform;
		}
		monsterHeadAnim.GetComponent<Animation>().Play("ManiacHeadAnim");
		animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
		if (navComponent.velocity != Vector3.zero)
		{
			animationHolder.GetComponent<Animation>().CrossFade("Walk");
		}
		timer = 15f;
		navComponent = (NavMeshAgent)transform.GetComponent(typeof(NavMeshAgent));
		player = GameObject.Find("Player").transform;
		nav1 = GameObject.Find("Nav1").transform;
		nav2 = GameObject.Find("Nav2").transform;
		nav3 = GameObject.Find("Nav3").transform;
		nav4 = GameObject.Find("Nav4").transform;
		nav5 = GameObject.Find("Nav5").transform;
		nav6 = GameObject.Find("Nav6").transform;
		nav7 = GameObject.Find("Nav7").transform;
		nav8 = GameObject.Find("Nav8").transform;
		nav9 = GameObject.Find("Nav9").transform;
		nav10 = GameObject.Find("Nav10").transform;
		nav11 = GameObject.Find("Nav11").transform;
		nav12 = GameObject.Find("Nav12").transform;
		nav13 = GameObject.Find("Nav13").transform;
		nav14 = GameObject.Find("Nav14").transform;
		nav15 = GameObject.Find("Nav15").transform;
		nav16 = GameObject.Find("Nav16").transform;
		nav17 = GameObject.Find("Nav17").transform;
		nav18 = GameObject.Find("Nav18").transform;
		nav19 = GameObject.Find("Nav19").transform;
		StucktimerOnOff = true;
		((maniacBreath)breathSoundHolder.GetComponent(typeof(maniacBreath))).maniacBreathSlow();
	}

	public virtual void Update()
	{
		if (monsterIsFreezed && !disableMonster)
		{
			disableMonster = true;
			navComponent.speed = 0f;
			animationHolder.GetComponent<Animation>()["attack"].speed = 0f;
			animationHolder.GetComponent<Animation>()["Walk"].speed = 0f;
			((maniacBreath)breathSoundHolder.GetComponent(typeof(maniacBreath))).maniafreezed();
			Debug.Log("NOS!!!");
		}
		if (monsterHurt && !monsterIsFreezed)
		{
			if (timerCount2 == 2f)
			{
				animationHolder.GetComponent<Animation>().CrossFade("hurt");
				monsterHand.GetComponent<Collider>().enabled = false;
			}
			navComponent.speed = 0f;
		}
		if (monsterHurt)
		{
			timerCount2 -= Time.deltaTime;
			if (!(timerCount2 >= 0f))
			{
				monsterHurt = false;
				monsterHand.GetComponent<Collider>().enabled = true;
				timerCount2 = 2f;
			}
		}
		if (monsterHurt || monsterIsFreezed)
		{
			return;
		}
		if (!stopFollow)
		{
		}
		navComponent.updateRotation = true;
		distance = Vector3.Distance(player.position, transform.position);
		distanceWaypoint = Vector3.Distance(target.position, transform.position);
		if (navComponent.velocity != Vector3.zero)
		{
			maniacMoving = true;
			if (stopFollow)
			{
				if (navComponent.velocity != Vector3.zero)
				{
					animationHolder.GetComponent<Animation>().CrossFade("Walk");
				}
				animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
				if (!footstepPlaying)
				{
					footstepPlaying = true;
					GetComponent<AudioSource>().clip = maniacFootstepsWalk;
					GetComponent<AudioSource>().Play();
				}
			}
			else if (!stopFollow)
			{
				if (navComponent.velocity != Vector3.zero)
				{
					animationHolder.GetComponent<Animation>().CrossFade("Walk");
				}
				animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
				if (!footstepPlaying)
				{
					footstepPlaying = true;
					GetComponent<AudioSource>().clip = maniacFootstepsFollow;
					GetComponent<AudioSource>().Play();
				}
			}
		}
		else if (navComponent.velocity == Vector3.zero)
		{
			maniacMoving = false;
			if (stopFollow)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
				if (footstepPlaying)
				{
					footstepPlaying = false;
					GetComponent<AudioSource>().Stop();
				}
			}
			else if (!stopFollow)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
				if (footstepPlaying)
				{
					footstepPlaying = false;
					GetComponent<AudioSource>().Stop();
				}
			}
		}
		if (seePlayer)
		{
			maniacHandSmash.SetActive(value: true);
		}
		else if (!seePlayer)
		{
			maniacHandSmash.SetActive(value: false);
		}
		if (seePlayer && !attackingPlayer)
		{
			playerVisibleTimer -= Time.deltaTime;
		}
		if (!(playerVisibleTimer > 0f))
		{
			seePlayer = false;
			if (!seePlayer)
			{
				Debug.Log("Timer på 0");
				seePlayer = false;
				playerVisibleTimer = 10f;
			}
		}
		if (playerHiding)
		{
			if (!reduseraTimerHiding && !(playerVisibleTimer <= 4f))
			{
				reduseraTimerHiding = true;
				playerVisibleTimer = 4f;
			}
		}
		else if (!playerHiding)
		{
			reduseraTimerHiding = false;
		}
		if (playerHiding)
		{
			if (seePlayer)
			{
				if (!PlayerVisible)
				{
					attackingPlayer = false;
					followPlayer();
					if (!ManiacSeeLocker)
					{
						stopHittingPlayer = true;
					}
					else if (ManiacSeeLocker)
					{
						ManiacOpenLocker = true;
						Debug.Log("Står vid skåpet");
					}
				}
				else if (PlayerVisible)
				{
					if (!(distance >= attackRange))
					{
						stopHittingPlayer = false;
						attackingPlayer = true;
						StartCoroutine(attackPlayer());
					}
					else if (seeLockerDoor)
					{
						stopHittingPlayer = true;
					}
				}
				else if (PlayerVisible)
				{
					if (ManiacSeeLocker)
					{
					}
				}
				else if (!PlayerVisible && !ManiacSeeLocker)
				{
				}
			}
			else if (!seePlayer && !PlayerVisible)
			{
				if (seeLockerDoor)
				{
					stopHittingPlayer = true;
				}
				attackingPlayer = false;
			}
		}
		else if (!playerHiding)
		{
			if (!(distance >= attackRange) && seePlayer)
			{
				if (!seeLockerDoor)
				{
					attackingPlayer = true;
					target = player;
					StartCoroutine(attackPlayer());
					stopHittingPlayer = false;
				}
			}
			else if (!(distance <= attackRange) && !(distance >= seeRange) && seePlayer)
			{
				attackingPlayer = false;
				followPlayer();
				if (!FollowPlayer)
				{
					FollowPlayer = true;
					GetComponent<AudioSource>().Play();
				}
			}
		}
		if (!timerStop && timerOnOff)
		{
			timer += Time.deltaTime;
		}
		if (!(distanceWaypoint >= 7f) && !attackingPlayer && stopFollow)
		{
			timerOnOff = true;
			randomNav();
		}
		if (!(timer < 10f))
		{
			timerOnOff = false;
			timer = 0f;
		}
		if ((bool)target)
		{
			navComponent.SetDestination(target.position);
			if (!seePlayer)
			{
				if (!(distanceWaypoint >= 3f))
				{
					if (timerOnOff && waypointStop)
					{
						Debug.Log("15");
						if (!maniacMoving)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
						}
						else if (maniacMoving)
						{
							if (navComponent.velocity != Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
							}
							animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
							GetComponent<AudioSource>().clip = maniacFootstepsWalk;
							GetComponent<AudioSource>().Play();
						}
						waypointStop = false;
					}
				}
				else if (!(distanceWaypoint <= 3f) && !timerOnOff && !seePlayer && !waypointStop)
				{
					if (maniacMoving)
					{
						if (navComponent.velocity != Vector3.zero)
						{
							animationHolder.GetComponent<Animation>().CrossFade("Walk");
						}
						animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
						GetComponent<AudioSource>().clip = maniacFootstepsWalk;
						GetComponent<AudioSource>().Play();
					}
					else if (!maniacMoving)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
						GetComponent<AudioSource>().Stop();
					}
					waypointStop = true;
				}
			}
		}
		if (seePlayer)
		{
			target = player;
			if (!(distance >= seeRange))
			{
				stopFollow = false;
				if (!attackingPlayer)
				{
					followPlayer();
				}
			}
		}
		else if (!seePlayer && !stopFollow)
		{
			StartCoroutine(stopfollowPlayer());
			stopFollow = true;
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			GetComponent<AudioSource>().Stop();
			navComponent.speed = 0f;
			FollowPlayer = false;
		}
		RaycastHit hitInfo;
		Vector3 vector2 = default;
		if (!monsterIsFreezed)
		{
			hitInfo = default;
			Vector3 vector = yellowRay1.transform.TransformDirection(Vector3.forward);
			vector2 = yellowRay2.transform.TransformDirection(Vector3.forward);
			Debug.DrawRay(yellowRay1.transform.position, vector * 40f, Color.yellow);
			Debug.DrawRay(yellowRay2.transform.position, vector2 * 6f, Color.green);
			if (Physics.Raycast(yellowRay1.transform.position, vector, out hitInfo, yellowRayLenght) && seePlayer)
			{
				if (hitInfo.collider.gameObject.tag == "Player")
				{
					PlayerVisible = true;
					DoorClosedVisible = false;
					DoorOpenVisible = false;
					playerVisibleTimer = 10f;
				}
				if (hitInfo.collider.gameObject.tag != "Player")
				{
					PlayerVisible = false;
				}
				if (!(hitInfo.collider.gameObject.tag == "doorClosed") && !(hitInfo.collider.gameObject.tag == "doorOpen") && !(hitInfo.collider.gameObject.tag == "lockerDoor"))
				{
				}
			}
		}
		if (Physics.Raycast(yellowRay2.transform.position, vector2, out hitInfo, 6f))
		{
			if (seePlayer)
			{
				if (hitInfo.collider.gameObject.tag == "doorClosed")
				{
					seeClosedDoorTimer -= 1f * Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
						GetComponent<AudioSource>().Stop();
					}
					if (!(seeClosedDoorTimer >= 0f))
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorOpen");
						if (stopFollow)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
							seeClosedDoorTimer = 3f;
						}
					}
					if (!stopFollow)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
						GetComponent<AudioSource>().Stop();
					}
				}
				else if (hitInfo.collider.gameObject.tag == "garderobDoorV")
				{
					seeClosedGarderobDoorTimer -= 1f * Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					if (!(seeClosedGarderobDoorTimer >= 0f))
					{
						seeClosedGarderobDoorTimer = 3f;
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VgarderobDoorOpen");
						if (stopFollow)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
							seeClosedGarderobDoorTimer = 3f;
						}
					}
					if (!stopFollow)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
						GetComponent<AudioSource>().Stop();
					}
				}
				else if (hitInfo.collider.gameObject.tag == "garderobDoorH")
				{
					MonoBehaviour.print("See garderobDoor");
					seeClosedGarderobDoorTimer -= 1f * Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					if (!(seeClosedGarderobDoorTimer >= 0f))
					{
						seeClosedGarderobDoorTimer = 3f;
						MonoBehaviour.print("See Closed Door");
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("HgarderobDoorOpen");
						MonoBehaviour.print("Öppnar flera ggr!!!");
						if (stopFollow)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
							seeClosedGarderobDoorTimer = 3f;
						}
					}
					if (!stopFollow)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
						GetComponent<AudioSource>().Stop();
					}
				}
				else
				{
					seeClosedDoorTimer = 3f;
				}
			}
			else if (!seePlayer)
			{
				if (hitInfo.collider.gameObject.tag == "doorClosed")
				{
					seeClosedDoorTimer -= 1f * Time.deltaTime;
					animationHolder.GetComponent<Animation>().CrossFade("idle");
					if (!(seeClosedDoorTimer >= 0f))
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorOpen");
						if (stopFollow)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
							seeClosedDoorTimer = 3f;
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "doorLeftClosed")
				{
					seeClosedDoorTimer -= 1f * Time.deltaTime;
					if (!(seeClosedDoorTimer >= 0f))
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorLeftOpen");
						if (stopFollow)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
							GetComponent<AudioSource>().Stop();
							seeClosedDoorTimer = 3f;
						}
					}
				}
			}
		}
		if (seePlayer && !PlayerVisible && !(distance >= attackRange))
		{
			Vector3 normalized = (target.position - transform.position).normalized;
			Quaternion b = Quaternion.LookRotation(normalized);
			transform.rotation = Quaternion.Slerp(transform.rotation, b, Time.deltaTime * RobotRotatespeed);
			navComponent.stoppingDistance = 4.5f;
		}
		if (StucktimerOnOff)
		{
			Stucktimer += Time.deltaTime;
		}
		if (!(Stucktimer <= 40f) && !FollowPlayer)
		{
			Stucktimer += Time.deltaTime;
			Stucktimer = 0f;
			StartCoroutine(randomNavAfterAttack());
		}
	}

	public virtual void letMomSwing()
	{
	}

	public virtual IEnumerator stopAndAttack()
	{
		return new _0024stopAndAttack_0024298(this).GetEnumerator();
	}

	public virtual void playerStillHiding()
	{
	}

	public virtual void followPlayer()
	{
		if (monsterIsFreezed)
		{
			return;
		}
		if (!maniacSeePlayer)
		{
			maniacSeePlayer = true;
			((maniacBreath)breathSoundHolder.GetComponent(typeof(maniacBreath))).maniacBreathFast();
			((maniacScream)screamSoundHolder.GetComponent(typeof(maniacScream))).maniacSeePlayer();
		}
		GetComponent<AudioSource>().clip = maniacFootstepsFollow;
		navComponent.stoppingDistance = 4.5f;
		navComponent.speed = 7.6f;
		if (maniacMoving)
		{
			if (navComponent.velocity != Vector3.zero)
			{
				animationHolder.GetComponent<Animation>().CrossFade("Walk");
			}
			animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
		}
		else if (!maniacMoving)
		{
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			GetComponent<AudioSource>().Stop();
		}
		if (startHittingPlayer)
		{
			startHittingPlayer = false;
		}
		if (playerHiding)
		{
		}
	}

	public virtual IEnumerator stopfollowPlayer()
	{
		return new _0024stopfollowPlayer_0024303(this).GetEnumerator();
	}

	public virtual IEnumerator attackPlayer()
	{
		return new _0024attackPlayer_0024306(this).GetEnumerator();
	}

	public virtual IEnumerator randomNavAfterAttack()
	{
		return new _0024randomNavAfterAttack_0024309(this).GetEnumerator();
	}

	public virtual void randomNav()
	{
		if (monsterIsFreezed || !timerOnOff)
		{
			return;
		}
		waypointWaitTime = true;
		if (timer < 10f)
		{
			return;
		}
		navComponent.speed = 0f;
		if (!maniacMoving)
		{
			animationHolder.GetComponent<Animation>().CrossFade("idle");
			GetComponent<AudioSource>().Stop();
		}
		else if (maniacMoving)
		{
			if (navComponent.velocity != Vector3.zero)
			{
				animationHolder.GetComponent<Animation>().CrossFade("Walk");
			}
			animationHolder.GetComponent<Animation>()["Walk"].speed = 1.4f;
			GetComponent<AudioSource>().clip = maniacFootstepsWalk;
			GetComponent<AudioSource>().Play();
		}
		number = UnityEngine.Random.Range(1, 8);
		newNav();
	}

	public virtual void newNav()
	{
		navComponent.speed = 3.8f;
		waypointWaitTime = false;
		if (number == 1f)
		{
			target = nav1;
		}
		if (number == 2f)
		{
			target = nav2;
		}
		if (number == 3f)
		{
			target = nav3;
		}
		if (number == 4f)
		{
			target = nav4;
		}
		if (number == 5f)
		{
			target = nav5;
		}
		if (number == 6f)
		{
			target = nav6;
		}
		if (number == 7f)
		{
			target = nav7;
		}
		if (number == 8f)
		{
			target = nav8;
		}
		if (number == 9f)
		{
			target = nav9;
		}
		if (number == 10f)
		{
			target = nav10;
		}
		if (number == 11f)
		{
			target = nav11;
		}
		if (number == 12f)
		{
			target = nav12;
		}
		if (number == 13f)
		{
			target = nav13;
		}
		if (number == 14f)
		{
			target = nav14;
		}
		if (number == 15f)
		{
			target = nav15;
		}
		if (number == 16f)
		{
			target = nav16;
		}
		if (number == 17f)
		{
			target = nav17;
		}
		if (number == 18f)
		{
			target = nav18;
		}
		if (number == 19f)
		{
			target = nav19;
		}
	}

	public virtual IEnumerator afterFollow()
	{
		return new _0024afterFollow_0024312().GetEnumerator();
	}

	public virtual void Main()
	{
	}
}

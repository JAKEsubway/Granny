using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class EnemyAIGranny : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024dropBearTrap_0024313 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyAIGranny _0024self__0024314;

			public _0024(EnemyAIGranny self_)
			{
				_0024self__0024314 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(10f)) ? 1 : 0);
					break;
				case 2:
					if (!_0024self__0024314.grannyIsFollow)
					{
						_0024self__0024314.navComponent.speed = 0f;
						_0024self__0024314.droppingBeartrap = true;
						_0024self__0024314.animationHolder.GetComponent<Animation>().CrossFade("idle");
						result = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
						break;
					}
					goto IL_0153;
				case 3:
					UnityEngine.Object.Instantiate(_0024self__0024314.bearTrap, _0024self__0024314.bearTrapSP.position, _0024self__0024314.bearTrapSP.rotation);
					result = (Yield(4, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024314.droppingBeartrap = false;
					_0024self__0024314.navComponent.speed = 1.2f;
					if (_0024self__0024314.navComponent.velocity != Vector3.zero)
					{
						_0024self__0024314.animationHolder.GetComponent<Animation>().CrossFade("Walk");
					}
					else
					{
						_0024self__0024314.animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					goto IL_0153;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0153:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal EnemyAIGranny _0024self__0024315;

		public _0024dropBearTrap_0024313(EnemyAIGranny self_)
		{
			_0024self__0024315 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024315);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Playercaught_0024316 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyAIGranny _0024self__0024317;

			public _0024(EnemyAIGranny self_)
			{
				_0024self__0024317 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024self__0024317.playerCaughtLastTime)
					{
						if (!_0024self__0024317.playerHidingUnderBed)
						{
							_0024self__0024317.navComponent.speed = 0f;
							((playerCrawl)_0024self__0024317.playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
							_0024self__0024317.playerHukaKnappParent.SetActive(value: false);
							_0024self__0024317.animationHolder.GetComponent<Animation>().CrossFade("Hit");
							((playerCaught)_0024self__0024317.player.GetComponent(typeof(playerCaught))).startFOV = true;
							((playerCaught)_0024self__0024317.player.GetComponent(typeof(playerCaught))).grannyTakePlayer = true;
							result = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
							break;
						}
					}
					else if (!_0024self__0024317.playerHidingUnderBed)
					{
						((playerCrawl)_0024self__0024317.playerHukaKnapp.GetComponent(typeof(playerCrawl))).standUp();
						_0024self__0024317.playerHukaKnappParent.SetActive(value: false);
						if (_0024self__0024317.navComponent.velocity == Vector3.zero)
						{
							_0024self__0024317.animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
						((playerCaught)_0024self__0024317.player.GetComponent(typeof(playerCaught))).startFOV = true;
						((playerCaught)_0024self__0024317.player.GetComponent(typeof(playerCaught))).grannyTakePlayer = true;
					}
					goto IL_0234;
				case 2:
					((soundEffects)_0024self__0024317.playerSounds.GetComponent(typeof(soundEffects))).playerGetHit();
					result = (Yield(3, new WaitForSeconds(0.3f)) ? 1 : 0);
					break;
				case 3:
					((playerInBeartrap)_0024self__0024317.gameController.GetComponent(typeof(playerInBeartrap))).playerHit();
					goto IL_0234;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0234:
					_0024self__0024317.navComponent.speed = 0f;
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal EnemyAIGranny _0024self__0024318;

		public _0024Playercaught_0024316(EnemyAIGranny self_)
		{
			_0024self__0024318 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024318);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024cleaning_0024319 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal EnemyAIGranny _0024self__0024320;

			public _0024(EnemyAIGranny self_)
			{
				_0024self__0024320 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(15f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024320.StartCoroutine(((furnitureControlls)_0024self__0024320.gameController.GetComponent(typeof(furnitureControlls))).cleanUp());
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal EnemyAIGranny _0024self__0024321;

		public _0024cleaning_0024319(EnemyAIGranny self_)
		{
			_0024self__0024321 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024321);
		}
	}

	public Transform myTransform;

	public Transform grannyEye;

	public Transform target;

	public Transform bedtargetTemp1;

	public Transform bedtargetTemp2;

	public Transform bedtargetTemp3;

	public GameObject bedCam1;

	public GameObject bedCam2;

	public GameObject bedCam3;

	public bool hidingUnderBed1;

	public bool hidingUnderBed2;

	public bool hidingUnderBed3;

	public bool playerHiding;

	public Transform player;

	public NavMeshAgent navComponent;

	public float number;

	public float speed;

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

	public bool seePlayer;

	public bool seePlayerTimer;

	public float offScreenDot;

	public bool waypointStop;

	public bool waypointStart;

	public float distanceWaypoint;

	public float distance;

	public float attackDistance;

	public bool waypointWaitTime;

	public bool timerOnOff;

	public float timer;

	public float timerSee;

	public float timerSearch;

	public float timerBed;

	public float safeTimer;

	public bool startTimerSearch;

	public bool GrannySearching;

	public bool GrannySearch;

	public bool GrannyMoving;

	public bool attackingPlayer;

	public bool huntPlayer;

	public bool grannyIsFollow;

	public GameObject animationHolder;

	public bool startWalk;

	public bool stopWalk;

	public bool startAttack;

	public bool grannyHearPlayer;

	public bool grannyHearObject;

	public bool playerHidingUnderBed;

	public bool grannyLookUnderBed;

	public GameObject allBedButtons;

	public bool playerGetCaught;

	public bool checkInstansName;

	public GameObject doorRay;

	public float seeClosedDoorTimer;

	public bool grannySeeDoor;

	public bool grannySeeLockedDoor;

	public bool stopSeeLockedDoor;

	public GameObject gameController;

	public bool playerCaughtLastTime;

	public GameObject playerHukaKnapp;

	public GameObject playerHukaKnappParent;

	public GameObject optionButton;

	public GameObject bearTrap;

	public Transform bearTrapSP;

	public bool droppingBeartrap;

	public bool soundPlaying;

	public GameObject soundHolder1;

	public GameObject soundHolder2;

	public GameObject soundHolder3;

	public GameObject playerSounds;

	public GameObject grannySounds;

	public EnemyAIGranny()
	{
		offScreenDot = 0.8f;
		waypointStart = true;
		timerOnOff = true;
	}

	public virtual void Start()
	{
		target = nav1;
		number = UnityEngine.Random.Range(1, 23);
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
		navComponent = (NavMeshAgent)transform.GetComponent(typeof(NavMeshAgent));
		player = GameObject.Find("Player").transform;
		nav1 = GameObject.Find("Nav1").transform;
		nav2 = GameObject.Find("Nav2").transform;
		nav3 = GameObject.Find("Nav3").transform;
		nav4 = GameObject.Find("Nav4").transform;
		nav4 = GameObject.Find("Nav5").transform;
		nav4 = GameObject.Find("Nav6").transform;
		nav4 = GameObject.Find("Nav7").transform;
		nav4 = GameObject.Find("Nav8").transform;
		nav4 = GameObject.Find("Nav9").transform;
		nav4 = GameObject.Find("Nav10").transform;
		nav4 = GameObject.Find("Nav11").transform;
		navComponent.speed = 1.2f;
	}

	public virtual void FixedUpdate()
	{
		int num = 0;
		Quaternion rotation = transform.rotation;
		float num2 = (rotation.x = num);
		Quaternion quaternion = (transform.rotation = rotation);
		distanceWaypoint = Vector3.Distance(target.position, transform.position);
		distance = Vector3.Distance(player.position, grannyEye.transform.position);
		if (!playerGetCaught)
		{
			if (target == null)
			{
				target = nav1;
			}
			if (!grannyIsFollow && !grannyLookUnderBed && !playerGetCaught)
			{
				safeTimer += Time.deltaTime;
				if (!(safeTimer < 60f))
				{
					safeTimer = 0f;
					if (target.name != "Player")
					{
						grannyHearObject = false;
						grannyHearPlayer = false;
						number = UnityEngine.Random.Range(1, 23);
						newNav();
					}
				}
			}
			if (navComponent.velocity != Vector3.zero)
			{
				if (!grannyLookUnderBed && !playerGetCaught)
				{
					stopWalk = false;
					GrannyMoving = true;
					if (!startWalk)
					{
						if (!grannyIsFollow)
						{
							if (!grannySeeDoor && !grannySeeLockedDoor && !droppingBeartrap)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
								animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
								navComponent.speed = 1.2f;
							}
						}
						else if (seePlayer)
						{
							animationHolder.GetComponent<Animation>().CrossFade("Walk");
							animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
							navComponent.stoppingDistance = 2f;
						}
					}
				}
			}
			else if (navComponent.velocity == Vector3.zero && !grannyLookUnderBed)
			{
				startWalk = false;
				GrannyMoving = false;
				if (!stopWalk)
				{
					stopWalk = true;
					if (!attackingPlayer && !GrannySearch && !huntPlayer)
					{
						if (grannyHearPlayer)
						{
							if (navComponent.velocity == Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Look");
							}
						}
						else if (grannyHearObject)
						{
							if (navComponent.velocity == Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Look");
							}
						}
						else if (navComponent.velocity == Vector3.zero)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
					}
				}
			}
			if ((bool)target && !grannyLookUnderBed)
			{
				navComponent.SetDestination(target.position);
				if (!seePlayer && !grannyIsFollow && !GrannySearching)
				{
					if (!(distanceWaypoint >= 4f))
					{
						if (waypointStart && !waypointStop)
						{
							waypointStart = false;
							waypointStop = true;
							timer = 0f;
							if (target.name == "TempNavObjects(Clone)")
							{
								startTimerSearch = true;
								GrannySearching = true;
								StartCoroutine(cleaning());
							}
							if (target.name == "TempNav(Clone)")
							{
								startTimerSearch = true;
								GrannySearching = true;
							}
						}
					}
					else if (!(distanceWaypoint <= 3f) && !waypointStop)
					{
						waypointStart = true;
					}
				}
			}
			if (waypointStop && !startTimerSearch && (!grannyHearObject || !grannyHearPlayer))
			{
				timer += Time.deltaTime;
			}
			if (!(timer < 10f) && !grannyLookUnderBed)
			{
				waypointStop = false;
				waypointStart = true;
				timer = 0f;
				if (!grannyIsFollow)
				{
					number = UnityEngine.Random.Range(1, 23);
					if (!grannyHearPlayer || !grannyHearObject)
					{
						newNav();
					}
				}
			}
			if (seePlayer && !grannyLookUnderBed)
			{
				grannyHearPlayer = false;
				grannyHearObject = false;
				timerSee = 0f;
				safeTimer = 0f;
				if (!huntPlayer)
				{
					huntPlayer = true;
					if (!grannyIsFollow)
					{
						grannyIsFollow = true;
						followPlayer();
					}
				}
			}
			if (grannyIsFollow)
			{
				if (!seePlayer)
				{
					seePlayerTimer = true;
				}
				else
				{
					seePlayerTimer = false;
					timerSee = 0f;
					safeTimer = 0f;
				}
			}
			if (seePlayerTimer)
			{
				timerSee += Time.deltaTime;
				if (!(timerSee < 5f))
				{
					seePlayerTimer = false;
					grannyIsFollow = false;
					huntPlayer = false;
					timerSee = 0f;
					safeTimer = 0f;
					startTimerSearch = true;
					GrannySearching = true;
				}
			}
			if (startTimerSearch && !grannyLookUnderBed)
			{
				if (GrannySearching)
				{
					navComponent.speed = 0f;
					if (!GrannySearch && navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("Look");
					}
				}
				timerSearch += Time.deltaTime;
				if (!(timerSearch < 8f))
				{
					if (navComponent.velocity != Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("Walk");
					}
					else
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
					grannyHearPlayer = false;
					grannyHearObject = false;
					if (!grannyIsFollow)
					{
						startTimerSearch = false;
						GrannySearching = false;
						GrannySearch = false;
						timerSearch = 0f;
						if (!grannySeeDoor && !grannySeeLockedDoor)
						{
							navComponent.speed = 1.2f;
						}
						number = UnityEngine.Random.Range(1, 23);
						if (!grannyHearPlayer || !grannyHearObject)
						{
							newNav();
							StartCoroutine(dropBearTrap());
							((GrannySounds)grannySounds.GetComponent(typeof(GrannySounds))).startGrannySound();
						}
					}
				}
			}
			RaycastHit hitInfo = default;
			Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
			if (Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 3f))
			{
				Debug.DrawRay(doorRay.transform.position, transform.forward, Color.green);
				if (hitInfo.collider.gameObject.tag == "innerdoorClosed")
				{
					grannySeeDoor = true;
					if (!seePlayer)
					{
						navComponent.speed = 0f;
					}
					seeClosedDoorTimer += Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					if (!(seeClosedDoorTimer < 2f))
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorOpen");
						if (!grannyIsFollow)
						{
							navComponent.speed = 1.2f;
							if (navComponent.velocity != Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
							}
							else
							{
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
							animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
						}
						else
						{
							navComponent.speed = 4.3f;
							if (navComponent.velocity != Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
							}
							else
							{
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
							animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
						}
						seeClosedDoorTimer = 0f;
					}
				}
				else if (hitInfo.collider.gameObject.tag == "innerdoorLocked")
				{
					if (!stopSeeLockedDoor)
					{
						grannySeeLockedDoor = true;
						seeClosedDoorTimer += Time.deltaTime;
						if (grannySeeLockedDoor && !seePlayer)
						{
							navComponent.speed = 0f;
						}
						if (navComponent.velocity == Vector3.zero)
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
						if (!(seeClosedDoorTimer > 2f))
						{
							hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorLocked");
						}
						if (!(seeClosedDoorTimer < 7f))
						{
							hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorOpen");
							if (!grannyIsFollow)
							{
								navComponent.speed = 1.2f;
								if (navComponent.velocity != Vector3.zero)
								{
									animationHolder.GetComponent<Animation>().CrossFade("Walk");
								}
								else
								{
									animationHolder.GetComponent<Animation>().CrossFade("idle");
								}
								animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
							}
							else
							{
								navComponent.speed = 4.3f;
								if (navComponent.velocity != Vector3.zero)
								{
									animationHolder.GetComponent<Animation>().CrossFade("Walk");
								}
								else
								{
									animationHolder.GetComponent<Animation>().CrossFade("idle");
								}
								animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
							}
							if (grannySeeLockedDoor && !(seeClosedDoorTimer < 10f))
							{
								grannySeeLockedDoor = false;
								stopSeeLockedDoor = true;
								seeClosedDoorTimer = 0f;
								grannyHearPlayer = false;
								grannyHearObject = false;
								number = UnityEngine.Random.Range(1, 23);
								newNav();
							}
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "smalldoorClosed")
				{
					grannySeeDoor = true;
					if (!seePlayer)
					{
						navComponent.speed = 0f;
					}
					seeClosedDoorTimer += Time.deltaTime;
					if (navComponent.velocity == Vector3.zero)
					{
						animationHolder.GetComponent<Animation>().CrossFade("idle");
					}
					if (!(seeClosedDoorTimer < 2f))
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("SmallDoorOpen");
						if (navComponent.velocity != Vector3.zero)
						{
							animationHolder.GetComponent<Animation>().CrossFade("Walk");
						}
						else
						{
							animationHolder.GetComponent<Animation>().CrossFade("idle");
						}
						if (!grannyIsFollow)
						{
							navComponent.speed = 1.2f;
							if (navComponent.velocity != Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
								animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
							}
							else
							{
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
						}
						else
						{
							navComponent.speed = 4.3f;
							if (navComponent.velocity != Vector3.zero)
							{
								animationHolder.GetComponent<Animation>().CrossFade("Walk");
								animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
							}
							else
							{
								animationHolder.GetComponent<Animation>().CrossFade("idle");
							}
						}
						seeClosedDoorTimer = 0f;
					}
				}
				else if (hitInfo.collider.gameObject.tag == "garde1Closed")
				{
					grannySeeDoor = true;
					if (grannyIsFollow)
					{
						if (!seePlayer)
						{
							if (playerHiding)
							{
								navComponent.speed = 0f;
								seeClosedDoorTimer += Time.deltaTime;
								if (navComponent.velocity == Vector3.zero)
								{
									animationHolder.GetComponent<Animation>().CrossFade("idle");
								}
								if (!(seeClosedDoorTimer < 2f))
								{
									hitInfo.collider.gameObject.GetComponent<Animation>().Play("Garde1Open");
									if (navComponent.velocity != Vector3.zero)
									{
										animationHolder.GetComponent<Animation>().CrossFade("Walk");
									}
									else
									{
										animationHolder.GetComponent<Animation>().CrossFade("idle");
									}
									if (!grannyIsFollow)
									{
										navComponent.speed = 1.2f;
										if (navComponent.velocity != Vector3.zero)
										{
											animationHolder.GetComponent<Animation>().CrossFade("Walk");
											animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
										}
										else
										{
											animationHolder.GetComponent<Animation>().CrossFade("idle");
										}
									}
									else
									{
										navComponent.speed = 4.3f;
										if (navComponent.velocity != Vector3.zero)
										{
											animationHolder.GetComponent<Animation>().CrossFade("Walk");
											animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
										}
										else
										{
											animationHolder.GetComponent<Animation>().CrossFade("idle");
										}
									}
									seeClosedDoorTimer = 0f;
								}
							}
							seePlayerTimer = true;
						}
						else
						{
							seePlayerTimer = false;
							timerSee = 0f;
							safeTimer = 0f;
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "Untagged")
				{
					grannySeeDoor = false;
					grannySeeLockedDoor = false;
					stopSeeLockedDoor = false;
				}
			}
			else
			{
				grannySeeDoor = false;
				grannySeeLockedDoor = false;
				stopSeeLockedDoor = false;
			}
		}
		if (!(distance >= attackDistance) && seePlayer && !grannyLookUnderBed && !playerGetCaught)
		{
			playerGetCaught = true;
			attackingPlayer = true;
			StartCoroutine(Playercaught());
			transform.LookAt(player);
		}
		if (playerGetCaught)
		{
			return;
		}
		if (!(distanceWaypoint >= 4f) && playerHidingUnderBed && grannyIsFollow)
		{
			if (!grannyLookUnderBed && navComponent.velocity != Vector3.zero)
			{
				animationHolder.GetComponent<Animation>().CrossFade("idle");
			}
			navComponent.speed = 0f;
			facePlayerBed();
			if (!grannyLookUnderBed)
			{
				timerBed += Time.deltaTime;
			}
			if (!(timerBed < 3f) && playerHidingUnderBed)
			{
				optionButton.SetActive(value: false);
				animationHolder.GetComponent<Animation>().CrossFade("lookBed");
				grannyLookUnderBed = true;
				timerBed = 0f;
				safeTimer = 0f;
				allBedButtons.SetActive(value: false);
				if (hidingUnderBed1)
				{
					((bedEyes)bedCam1.GetComponent(typeof(bedEyes))).lookAtGranny = true;
					if (!soundPlaying)
					{
						soundPlaying = true;
						((soundEffectsBeds)soundHolder1.GetComponent(typeof(soundEffectsBeds))).playerCaught();
					}
				}
				if (hidingUnderBed2)
				{
					((bedEyes2)bedCam2.GetComponent(typeof(bedEyes2))).lookAtGranny = true;
					if (!soundPlaying)
					{
						soundPlaying = true;
						((soundEffectsBeds)soundHolder2.GetComponent(typeof(soundEffectsBeds))).playerCaught();
					}
				}
				if (hidingUnderBed3)
				{
					((bedEyes3)bedCam3.GetComponent(typeof(bedEyes3))).lookAtGranny = true;
					if (!soundPlaying)
					{
						soundPlaying = true;
						((soundEffectsBeds)soundHolder3.GetComponent(typeof(soundEffectsBeds))).playerCaught();
					}
				}
				StartCoroutine(((playerCaughtUnderBed)gameController.GetComponent(typeof(playerCaughtUnderBed))).EndDayUnderBed());
				soundPlaying = false;
			}
		}
		else if (!playerHidingUnderBed && grannyIsFollow)
		{
			followPlayer();
		}
		if (grannyHearPlayer && !seePlayer && !grannyIsFollow)
		{
			if ((bool)GameObject.Find("TempNav(Clone)Old"))
			{
				target = GameObject.Find("TempNav(Clone)").transform;
			}
			else
			{
				target = GameObject.Find("TempNav(Clone)").transform;
			}
			if (!grannySeeDoor && !grannySeeLockedDoor)
			{
				navComponent.speed = 4.9f;
			}
			animationHolder.GetComponent<Animation>()["Walk"].speed = 2.3f;
			grannyHearObject = false;
		}
		if (grannyHearObject && !seePlayer && !grannyIsFollow)
		{
			if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
			{
				target = GameObject.Find("TempNavObjects(Clone)").transform;
			}
			else
			{
				target = GameObject.Find("TempNavObjects(Clone)").transform;
			}
			if (!grannySeeDoor && !grannySeeLockedDoor)
			{
				navComponent.speed = 4.9f;
			}
			animationHolder.GetComponent<Animation>()["Walk"].speed = 2.3f;
			grannyHearPlayer = false;
		}
		if (playerHidingUnderBed && seePlayer && grannyIsFollow)
		{
			if (hidingUnderBed1)
			{
				target = bedtargetTemp1;
			}
			if (hidingUnderBed2)
			{
				target = bedtargetTemp2;
			}
			if (hidingUnderBed3)
			{
				target = bedtargetTemp3;
			}
			seePlayer = false;
			navComponent.stoppingDistance = 2f;
		}
		GrannyDecisions();
	}

	public virtual IEnumerator dropBearTrap()
	{
		return new _0024dropBearTrap_0024313(this).GetEnumerator();
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.gameObject.tag == "Player" && !playerHiding)
		{
			target = player;
			facePlayer();
		}
	}

	public virtual void GrannyDecisions()
	{
		if (grannyIsFollow && !(distance >= 4f))
		{
			facePlayer();
		}
	}

	public virtual void facePlayer()
	{
		Vector3 vector = player.position - transform.position;
		float maxRadiansDelta = speed * Time.deltaTime;
		Vector3 forward = Vector3.RotateTowards(transform.forward, vector, maxRadiansDelta, 0f);
		transform.rotation = Quaternion.LookRotation(forward);
	}

	public virtual void facePlayerBed()
	{
		float maxRadiansDelta = speed * Time.deltaTime;
		if (hidingUnderBed1)
		{
			Vector3 vector = bedtargetTemp1.position - transform.position;
			transform.LookAt(bedtargetTemp1);
			Vector3 forward = Vector3.RotateTowards(transform.forward, vector, maxRadiansDelta, 0f);
			transform.rotation = Quaternion.LookRotation(forward);
		}
		if (hidingUnderBed2)
		{
			Vector3 vector2 = bedtargetTemp2.position - transform.position;
			transform.LookAt(bedtargetTemp2);
			Vector3 forward2 = Vector3.RotateTowards(transform.forward, vector2, maxRadiansDelta, 0f);
			transform.rotation = Quaternion.LookRotation(forward2);
		}
		if (hidingUnderBed3)
		{
			Vector3 vector3 = bedtargetTemp3.position - transform.position;
			transform.LookAt(bedtargetTemp3);
			Vector3 forward3 = Vector3.RotateTowards(transform.forward, vector3, maxRadiansDelta, 0f);
			transform.rotation = Quaternion.LookRotation(forward3);
		}
	}

	public virtual IEnumerator Playercaught()
	{
		return new _0024Playercaught_0024316(this).GetEnumerator();
	}

	public virtual void followPlayer()
	{
		navComponent.speed = 4.3f;
		navComponent.stoppingDistance = 2f;
		if (navComponent.velocity != Vector3.zero)
		{
			animationHolder.GetComponent<Animation>().CrossFade("Walk");
		}
		else
		{
			animationHolder.GetComponent<Animation>().CrossFade("idle");
		}
		animationHolder.GetComponent<Animation>()["Walk"].speed = 2f;
		target = player;
		GrannySearching = false;
		startTimerSearch = false;
		timerSearch = 0f;
	}

	public virtual void newNav()
	{
		if (!grannyHearPlayer)
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)"));
			UnityEngine.Object.Destroy(GameObject.Find("TempNav(Clone)Old"));
		}
		if (!grannyHearObject)
		{
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)"));
			UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			StartCoroutine(cleaning());
		}
		animationHolder.GetComponent<Animation>()["Walk"].speed = 0.9f;
		navComponent.SetDestination(target.position);
		navComponent.speed = 1.2f;
		waypointWaitTime = false;
		if (number == 1f || number == 2f)
		{
			target = nav1;
		}
		if (number == 3f || number == 4f)
		{
			target = nav2;
		}
		if (number == 5f || number == 6f)
		{
			target = nav3;
		}
		if (number == 7f || number == 8f)
		{
			target = nav4;
		}
		if (number == 9f || number == 10f)
		{
			target = nav5;
		}
		if (number == 11f || number == 12f)
		{
			target = nav6;
		}
		if (number == 13f || number == 14f)
		{
			target = nav7;
		}
		if (number == 15f || number == 16f)
		{
			target = nav8;
		}
		if (number == 17f || number == 18f)
		{
			target = nav9;
		}
		if (number == 19f || number == 20f)
		{
			target = nav10;
		}
		if (number == 21f || number == 22f)
		{
			target = nav11;
		}
	}

	public virtual IEnumerator cleaning()
	{
		return new _0024cleaning_0024319(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}

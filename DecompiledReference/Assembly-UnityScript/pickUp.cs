using System;
using UnityEngine;

[Serializable]
public class pickUp : MonoBehaviour
{
	public GameObject SeeRay;

	public int layerMask;

	public bool playerTaken;

	public bool pickUp;

	public bool dropObject;

	public GameObject pickUpButton;

	public GameObject dropPoint;

	public GameObject dropObjectButton;

	public GameObject mittenRing;

	public GameObject avklipptKabelCellar;

	public GameObject avklipptKabel;

	public bool playSound;

	public AudioClip klippKabel;

	public AudioClip taBortPlanka;

	public AudioClip doorLocked;

	public AudioClip safeDoordoorLocked;

	public AudioClip safeDoorOpen;

	public AudioClip plockaUppObject;

	public AudioClip plockaUppNyckel;

	public GameObject LampaDoor1;

	public GameObject LampaDoor2;

	public GameObject gameController;

	public GameObject Bom;

	public GameObject DdoorLock;

	public GameObject avbitare;

	public Transform newAvbitare;

	public bool haveAvbitare;

	public GameObject hammare;

	public Transform newHammare;

	public bool haveHammare;

	public GameObject vas;

	public Transform newvas;

	public bool havevas;

	public GameObject safeKey;

	public Transform newsafeKey;

	public bool havesafeKey;

	public GameObject exitKey;

	public Transform newexitKey;

	public bool haveexitKey;

	public GameObject hanglockKey;

	public Transform newhanglockKey;

	public bool havehanglockKey;

	public GameObject padlockCode;

	public Transform newpadlockCode;

	public bool havepadlockCode;

	public GameObject hangLockKeyText;

	public GameObject padlockCodeText;

	public GameObject hammerText;

	public GameObject safeKeyText;

	public GameObject AvbitarTongText;

	public GameObject HusnyckelText;

	public GameObject NeedhangLockKeyText;

	public GameObject NeedpadlockCodeText;

	public GameObject NeedhammerText;

	public GameObject NeedsafeKeyText;

	public GameObject NeedAvbitarTongText;

	public GameObject NeedHusnyckelText;

	public GameObject CantopenDoorYetText;

	public bool textTimerOnOff;

	public float textTimer;

	public pickUp()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		layerMask = ~layerMask;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default;
		Vector3 direction = SeeRay.transform.TransformDirection(Vector3.forward);
		if (!playerTaken)
		{
			if (Physics.Raycast(SeeRay.transform.position, direction, out hitInfo, 5f, layerMask))
			{
				if (hitInfo.collider.gameObject.tag == "avbitare")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					AvbitarTongText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						avbitare.SetActive(value: true);
						haveAvbitare = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						AvbitarTongText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppObject);
						if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "hammer")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					hammerText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						hammare.SetActive(value: true);
						haveHammare = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						hammerText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppObject);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vas")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						vas.SetActive(value: true);
						havevas = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppObject);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "safekey")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					safeKeyText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						safeKey.SetActive(value: true);
						havesafeKey = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						safeKeyText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppNyckel);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "exitkey")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					HusnyckelText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						exitKey.SetActive(value: true);
						haveexitKey = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						HusnyckelText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppNyckel);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "hanglockkey")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					hangLockKeyText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						hanglockKey.SetActive(value: true);
						havehanglockKey = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						hangLockKeyText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppNyckel);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havepadlockCode)
						{
							padlockCode.SetActive(value: false);
							havepadlockCode = false;
							UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "dpadlockCode")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					padlockCodeText.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						padlockCode.SetActive(value: true);
						havepadlockCode = true;
						dropObjectButton.SetActive(value: true);
						mittenRing.SetActive(value: false);
						padlockCodeText.SetActive(value: false);
						GetComponent<AudioSource>().PlayOneShot(plockaUppObject);
						if (haveAvbitare)
						{
							avbitare.SetActive(value: false);
							haveAvbitare = false;
							UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveHammare)
						{
							hammare.SetActive(value: false);
							haveHammare = false;
							UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havevas)
						{
							vas.SetActive(value: false);
							havevas = false;
							UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havesafeKey)
						{
							safeKey.SetActive(value: false);
							havesafeKey = false;
							UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (haveexitKey)
						{
							exitKey.SetActive(value: false);
							haveexitKey = false;
							UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
						else if (havehanglockKey)
						{
							hanglockKey.SetActive(value: false);
							havehanglockKey = false;
							UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
						}
					}
				}
				else if (hitInfo.collider.gameObject.tag == "bluekabel")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (haveAvbitare)
						{
							if (!playSound)
							{
								playSound = true;
								GetComponent<AudioSource>().PlayOneShot(klippKabel);
								LampaDoor1.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f);
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).lampa1ok = true;
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter = ((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter + 1f;
							}
							UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
							avklipptKabel.SetActive(value: true);
						}
						else
						{
							textTimer = 0f;
							NeedAvbitarTongText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhangLockKeyText.SetActive(value: false);
							NeedhammerText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "bluekabelcellar")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (haveAvbitare)
						{
							if (!playSound)
							{
								playSound = true;
								GetComponent<AudioSource>().PlayOneShot(klippKabel);
								LampaDoor2.gameObject.GetComponent<Renderer>().material.color = new Color(0f, 1f, 0f);
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).lampa2ok = true;
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter = ((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter + 1f;
							}
							UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
							avklipptKabelCellar.SetActive(value: true);
						}
						else
						{
							textTimer = 0f;
							NeedAvbitarTongText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhangLockKeyText.SetActive(value: false);
							NeedhammerText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "planka")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (haveHammare)
						{
							if (!playSound)
							{
								if (((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).planka1Bort)
								{
									playSound = true;
									UnityEngine.Object.Destroy((HingeJoint)hitInfo.collider.gameObject.GetComponent(typeof(HingeJoint)));
									GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
									((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).planka2Bort = true;
									((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter = ((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter + 1f;
									hitInfo.collider.gameObject.tag = "Untagged";
								}
								else
								{
									((Rigidbody)hitInfo.collider.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
									playSound = true;
									GetComponent<AudioSource>().PlayOneShot(taBortPlanka);
									((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).planka1Bort = true;
								}
							}
						}
						else
						{
							textTimer = 0f;
							NeedhammerText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhangLockKeyText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedAvbitarTongText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "exitdoor")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (haveexitKey)
						{
							if (!playSound)
							{
								playSound = true;
								StartCoroutine(((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).openExitdoor());
							}
						}
						else
						{
							textTimer = 0f;
							GetComponent<AudioSource>().PlayOneShot(doorLocked);
							NeedHusnyckelText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhangLockKeyText.SetActive(value: false);
							NeedhammerText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedAvbitarTongText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "hanglock")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (havehanglockKey)
						{
							if (!playSound)
							{
								playSound = true;
								((Rigidbody)hitInfo.collider.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
								((Rigidbody)Bom.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).hangLockBort = true;
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter = ((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).counter + 1f;
								GetComponent<AudioSource>().PlayOneShot(klippKabel);
								hitInfo.collider.gameObject.tag = "Untagged";
							}
						}
						else
						{
							textTimer = 0f;
							NeedhangLockKeyText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhammerText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedAvbitarTongText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "dpadlock")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (havepadlockCode)
						{
							if (!playSound)
							{
								playSound = true;
								((Rigidbody)hitInfo.collider.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
								DdoorLock.GetComponent<Animation>().Play("DlockAnim");
								((CheckExitDoor)gameController.GetComponent(typeof(CheckExitDoor))).DpadlockBort = true;
								GetComponent<AudioSource>().PlayOneShot(klippKabel);
								hitInfo.collider.gameObject.tag = "Untagged";
							}
						}
						else
						{
							textTimer = 0f;
							NeedpadlockCodeText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhammerText.SetActive(value: false);
							NeedsafeKeyText.SetActive(value: false);
							NeedAvbitarTongText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedhangLockKeyText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "safedoor")
				{
					pickUpButton.SetActive(value: true);
					mittenRing.SetActive(value: true);
					if (pickUp)
					{
						pickUp = false;
						if (havesafeKey)
						{
							if (!playSound)
							{
								playSound = true;
								hitInfo.collider.gameObject.GetComponent<Animation>().Play("safeDoorOpen");
								hitInfo.collider.gameObject.tag = "Untagged";
								GetComponent<AudioSource>().PlayOneShot(safeDoorOpen);
							}
						}
						else
						{
							textTimer = 0f;
							GetComponent<AudioSource>().PlayOneShot(safeDoordoorLocked);
							NeedsafeKeyText.SetActive(value: true);
							textTimerOnOff = true;
							NeedhangLockKeyText.SetActive(value: false);
							NeedhammerText.SetActive(value: false);
							NeedAvbitarTongText.SetActive(value: false);
							NeedHusnyckelText.SetActive(value: false);
							NeedpadlockCodeText.SetActive(value: false);
						}
					}
					audio();
				}
				else if (hitInfo.collider.gameObject.tag == "Untagged")
				{
					pickUpButton.SetActive(value: false);
					mittenRing.SetActive(value: false);
					hangLockKeyText.SetActive(value: false);
					hammerText.SetActive(value: false);
					safeKeyText.SetActive(value: false);
					AvbitarTongText.SetActive(value: false);
					HusnyckelText.SetActive(value: false);
					padlockCodeText.SetActive(value: false);
				}
			}
			else
			{
				pickUpButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
				hangLockKeyText.SetActive(value: false);
				hammerText.SetActive(value: false);
				safeKeyText.SetActive(value: false);
				AvbitarTongText.SetActive(value: false);
				HusnyckelText.SetActive(value: false);
				padlockCodeText.SetActive(value: false);
				pickUp = false;
			}
		}
		else
		{
			pickUpButton.SetActive(value: false);
			mittenRing.SetActive(value: false);
			hangLockKeyText.SetActive(value: false);
			hammerText.SetActive(value: false);
			safeKeyText.SetActive(value: false);
			AvbitarTongText.SetActive(value: false);
			HusnyckelText.SetActive(value: false);
			padlockCodeText.SetActive(value: false);
			pickUp = false;
		}
		if (dropObject)
		{
			if (haveAvbitare)
			{
				avbitare.SetActive(value: false);
				haveAvbitare = false;
				hammare.SetActive(value: false);
				haveHammare = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newAvbitare, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (haveHammare)
			{
				hammare.SetActive(value: false);
				haveHammare = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newHammare, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (havevas)
			{
				vas.SetActive(value: false);
				havevas = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newvas, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (havesafeKey)
			{
				safeKey.SetActive(value: false);
				havesafeKey = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newsafeKey, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (haveexitKey)
			{
				exitKey.SetActive(value: false);
				haveexitKey = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newexitKey, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (havehanglockKey)
			{
				hanglockKey.SetActive(value: false);
				havehanglockKey = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newhanglockKey, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
			if (havepadlockCode)
			{
				padlockCode.SetActive(value: false);
				havepadlockCode = false;
				pickUp = false;
				dropObject = false;
				UnityEngine.Object.Instantiate(newpadlockCode, dropPoint.transform.position, dropPoint.transform.rotation);
				dropObjectButton.SetActive(value: false);
				mittenRing.SetActive(value: false);
			}
		}
		if (textTimerOnOff)
		{
			textTimer += Time.deltaTime;
			if (!(textTimer <= 3f))
			{
				textTimerOnOff = false;
				textTimer = 0f;
				NeedhangLockKeyText.SetActive(value: false);
				NeedhammerText.SetActive(value: false);
				NeedsafeKeyText.SetActive(value: false);
				NeedAvbitarTongText.SetActive(value: false);
				NeedHusnyckelText.SetActive(value: false);
				NeedpadlockCodeText.SetActive(value: false);
				CantopenDoorYetText.SetActive(value: false);
			}
		}
	}

	public virtual void audio()
	{
		playSound = false;
	}

	public virtual void Main()
	{
	}
}

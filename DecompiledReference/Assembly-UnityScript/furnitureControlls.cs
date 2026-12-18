using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class furnitureControlls : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024cleanUp_0024328 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal furnitureControlls _0024self__0024329;

			public _0024(furnitureControlls self_)
			{
				_0024self__0024329 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if ((bool)GameObject.Find("LitetBordVR(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LitetBordVR(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.bordVR, _0024self__0024329.bordVRPos.position, _0024self__0024329.bordVRPos.rotation);
						result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_00f2;
				case 2:
					GameObject.Find("LitetBordVR(Clone)").transform.name = "LitetBordVR";
					goto IL_00f2;
				case 3:
					GameObject.Find("LampaVR(Clone)").transform.name = "LampaVR";
					goto IL_0175;
				case 4:
					GameObject.Find("TavlaVR(Clone)").transform.name = "TavlaVR";
					goto IL_01f8;
				case 5:
					GameObject.Find("RumBVTavla(Clone)").transform.name = "RumBVTavla";
					goto IL_027b;
				case 6:
					GameObject.Find("RumBVLampa(Clone)").transform.name = "RumBVLampa";
					goto IL_02fe;
				case 7:
					GameObject.Find("LjusstakeHall(Clone)").transform.name = "LjusstakeHall";
					goto IL_0381;
				case 8:
					GameObject.Find("LjusstakeHall2(Clone)").transform.name = "LjusstakeHall2";
					goto IL_0404;
				case 9:
					GameObject.Find("LitenTavla1(Clone)").transform.name = "LitenTavla1";
					goto IL_0488;
				case 10:
					GameObject.Find("LitenTavla2(Clone)").transform.name = "LitenTavla2";
					goto IL_050c;
				case 11:
					GameObject.Find("LitenTavla3(Clone)").transform.name = "LitenTavla3";
					goto IL_0590;
				case 12:
					GameObject.Find("TavlaSR1(Clone)").transform.name = "TavlaSR1";
					goto IL_0614;
				case 13:
					GameObject.Find("ChairSR1(Clone)").transform.name = "ChairSR1";
					goto IL_0698;
				case 14:
					GameObject.Find("Galge(Clone)").transform.name = "Galge";
					goto IL_071c;
				case 15:
					GameObject.Find("LampaSR2(Clone)").transform.name = "LampaSR2";
					goto IL_07a0;
				case 16:
					GameObject.Find("LitetBordSR3(Clone)").transform.name = "LitetBordSR3";
					goto IL_0824;
				case 17:
					GameObject.Find("TavlaSR3(Clone)").transform.name = "TavlaSR3";
					goto IL_08a8;
				case 18:
					GameObject.Find("TavlaKitchen(Clone)").transform.name = "TavlaKitchen";
					goto IL_092c;
				case 19:
					GameObject.Find("Tallrik1(Clone)").transform.name = "Tallrik1";
					goto IL_09b0;
				case 20:
					GameObject.Find("Tallrik2(Clone)").transform.name = "Tallrik2";
					goto IL_0a34;
				case 21:
					GameObject.Find("Tallrik3(Clone)").transform.name = "Tallrik3";
					goto IL_0ab8;
				case 22:
					GameObject.Find("GallerDoor(Clone)").transform.name = "GallerDoor";
					goto IL_0b3c;
				case 23:
					GameObject.Find("WoodenBox(Clone)").transform.name = "WoodenBox";
					goto IL_0bc0;
				case 24:
					GameObject.Find("Pedistal(Clone)").transform.name = "Pedistal";
					goto IL_0c44;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0c44:
					YieldDefault(1);
					goto case 1;
					IL_00f2:
					if ((bool)GameObject.Find("LampaVR(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LampaVR(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.lampaVR, _0024self__0024329.lampaVRPos.position, _0024self__0024329.lampaVRPos.rotation);
						result = (Yield(3, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0175;
					IL_071c:
					if ((bool)GameObject.Find("LampaSR2(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LampaSR2(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LampaSR2, _0024self__0024329.LampaSR2Pos.position, _0024self__0024329.LampaSR2Pos.rotation);
						result = (Yield(15, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_07a0;
					IL_0175:
					if ((bool)GameObject.Find("TavlaVR(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("TavlaVR(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.TavlaVR, _0024self__0024329.TavlaVRPos.position, _0024self__0024329.TavlaVRPos.rotation);
						result = (Yield(4, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_01f8;
					IL_0a34:
					if ((bool)GameObject.Find("Tallrik3(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("Tallrik3(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.Tallrik3, _0024self__0024329.Tallrik3Pos.position, _0024self__0024329.Tallrik3Pos.rotation);
						result = (Yield(21, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0ab8;
					IL_01f8:
					if ((bool)GameObject.Find("RumBVTavla(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("RumBVTavla(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.TavlaRumBV, _0024self__0024329.TavlaRumBVPos.position, _0024self__0024329.TavlaRumBVPos.rotation);
						result = (Yield(5, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_027b;
					IL_07a0:
					if ((bool)GameObject.Find("LitetBordSR3(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LitetBordSR3(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LitetBordSR3, _0024self__0024329.LitetBordSR3Pos.position, _0024self__0024329.LitetBordSR3Pos.rotation);
						result = (Yield(16, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0824;
					IL_027b:
					if ((bool)GameObject.Find("RumBVLampa(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("RumBVLampa(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LampaRumBV, _0024self__0024329.LampaRumBVPos.position, _0024self__0024329.LampaRumBVPos.rotation);
						result = (Yield(6, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_02fe;
					IL_0bc0:
					if ((bool)GameObject.Find("Pedistal(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("Pedistal(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.Pedistal, _0024self__0024329.PedistalPos.position, _0024self__0024329.PedistalPos.rotation);
						result = (Yield(24, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0c44;
					IL_02fe:
					if ((bool)GameObject.Find("LjusstakeHall(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LjusstakeHall(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LjusstakeHall, _0024self__0024329.LjusstakeHallPos.position, _0024self__0024329.LjusstakeHallPos.rotation);
						result = (Yield(7, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0381;
					IL_0824:
					if ((bool)GameObject.Find("TavlaSR3(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("TavlaSR3(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.TavlaSR3, _0024self__0024329.TavlaSR3Pos.position, _0024self__0024329.TavlaSR3Pos.rotation);
						result = (Yield(17, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_08a8;
					IL_0381:
					if ((bool)GameObject.Find("LjusstakeHall2(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LjusstakeHall2(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LjusstakeHall2, _0024self__0024329.LjusstakeHallPos2.position, _0024self__0024329.LjusstakeHallPos2.rotation);
						result = (Yield(8, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0404;
					IL_0ab8:
					if ((bool)GameObject.Find("GallerDoor(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("GallerDoor(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.GallerDoor, _0024self__0024329.GallerDoorPos.position, _0024self__0024329.GallerDoorPos.rotation);
						result = (Yield(22, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0b3c;
					IL_0404:
					if ((bool)GameObject.Find("LitenTavla1(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LitenTavla1(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LitenTavla1, _0024self__0024329.LitenTavla1Pos.position, _0024self__0024329.LitenTavla1Pos.rotation);
						result = (Yield(9, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0488;
					IL_08a8:
					if ((bool)GameObject.Find("TavlaKitchen(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("TavlaKitchen(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.TavlaKitchen, _0024self__0024329.TavlaKitchenPos.position, _0024self__0024329.TavlaKitchenPos.rotation);
						result = (Yield(18, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_092c;
					IL_0488:
					if ((bool)GameObject.Find("LitenTavla2(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LitenTavla2(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LitenTavla2, _0024self__0024329.LitenTavla2Pos.position, _0024self__0024329.LitenTavla2Pos.rotation);
						result = (Yield(10, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_050c;
					IL_050c:
					if ((bool)GameObject.Find("LitenTavla3(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("LitenTavla3(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.LitenTavla3, _0024self__0024329.LitenTavla3Pos.position, _0024self__0024329.LitenTavla3Pos.rotation);
						result = (Yield(11, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0590;
					IL_092c:
					if ((bool)GameObject.Find("Tallrik1(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("Tallrik1(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.Tallrik1, _0024self__0024329.Tallrik1Pos.position, _0024self__0024329.Tallrik1Pos.rotation);
						result = (Yield(19, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_09b0;
					IL_0590:
					if ((bool)GameObject.Find("TavlaSR1(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("TavlaSR1(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.TavlaSR1, _0024self__0024329.TavlaSR1Pos.position, _0024self__0024329.TavlaSR1Pos.rotation);
						result = (Yield(12, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0614;
					IL_0b3c:
					if ((bool)GameObject.Find("WoodenBox(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("WoodenBox(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.WoodenBox, _0024self__0024329.WoodenBoxPos.position, _0024self__0024329.WoodenBoxPos.rotation);
						result = (Yield(23, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0bc0;
					IL_0614:
					if ((bool)GameObject.Find("ChairSR1(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("ChairSR1(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.ChairSR1, _0024self__0024329.ChairSR1Pos.position, _0024self__0024329.ChairSR1Pos.rotation);
						result = (Yield(13, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0698;
					IL_09b0:
					if ((bool)GameObject.Find("Tallrik2(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("Tallrik2(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.Tallrik2, _0024self__0024329.Tallrik2Pos.position, _0024self__0024329.Tallrik2Pos.rotation);
						result = (Yield(20, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_0a34;
					IL_0698:
					if ((bool)GameObject.Find("Galge(Clone)"))
					{
						UnityEngine.Object.Destroy(GameObject.Find("Galge(Clone)"));
						UnityEngine.Object.Instantiate(_0024self__0024329.Galge, _0024self__0024329.GalgePos.position, _0024self__0024329.GalgePos.rotation);
						result = (Yield(14, new WaitForSeconds(0.5f)) ? 1 : 0);
						break;
					}
					goto IL_071c;
				}
				return (byte)result != 0;
			}
		}

		internal furnitureControlls _0024self__0024330;

		public _0024cleanUp_0024328(furnitureControlls self_)
		{
			_0024self__0024330 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024330);
		}
	}

	public GameObject bordVR;

	public Transform bordVRPos;

	public GameObject lampaVR;

	public Transform lampaVRPos;

	public GameObject TavlaVR;

	public Transform TavlaVRPos;

	public GameObject TavlaRumBV;

	public Transform TavlaRumBVPos;

	public GameObject LampaRumBV;

	public Transform LampaRumBVPos;

	public GameObject LjusstakeHall;

	public Transform LjusstakeHallPos;

	public GameObject LjusstakeHall2;

	public Transform LjusstakeHallPos2;

	public GameObject LitenTavla1;

	public Transform LitenTavla1Pos;

	public GameObject LitenTavla2;

	public Transform LitenTavla2Pos;

	public GameObject LitenTavla3;

	public Transform LitenTavla3Pos;

	public GameObject TavlaSR1;

	public Transform TavlaSR1Pos;

	public GameObject ChairSR1;

	public Transform ChairSR1Pos;

	public GameObject Galge;

	public Transform GalgePos;

	public GameObject LampaSR2;

	public Transform LampaSR2Pos;

	public GameObject LitetBordSR3;

	public Transform LitetBordSR3Pos;

	public GameObject TavlaSR3;

	public Transform TavlaSR3Pos;

	public GameObject TavlaKitchen;

	public Transform TavlaKitchenPos;

	public GameObject Tallrik1;

	public Transform Tallrik1Pos;

	public GameObject Tallrik2;

	public Transform Tallrik2Pos;

	public GameObject Tallrik3;

	public Transform Tallrik3Pos;

	public GameObject GallerDoor;

	public Transform GallerDoorPos;

	public GameObject WoodenBox;

	public Transform WoodenBoxPos;

	public GameObject Pedistal;

	public Transform PedistalPos;

	public virtual void Start()
	{
	}

	public virtual IEnumerator cleanUp()
	{
		return new _0024cleanUp_0024328(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}

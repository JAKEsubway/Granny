using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using Heyzap;
using UnityEngine;

[Serializable]
public class startNewDay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024549 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal saveSensitivityData _0024SlideData_0024550;

			internal float _0024_0024190_0024551;

			internal Color _0024_0024191_0024552;

			internal float _0024_0024192_0024553;

			internal Color _0024_0024193_0024554;

			internal startNewDay _0024self__0024555;

			public _0024(startNewDay self_)
			{
				_0024self__0024555 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024SlideData_0024550 = (saveSensitivityData)_0024self__0024555.savedValue.GetComponent(typeof(saveSensitivityData));
					if (PlayerPrefs.GetInt("slideData") == 0)
					{
						_0024SlideData_0024550.sliderValue = 150f;
					}
					else
					{
						_0024SlideData_0024550.sliderValue = PlayerPrefs.GetInt("slideData");
					}
					MonoBehaviour.print(PlayerPrefs.GetInt("slideData"));
					if (PlayerPrefs.GetInt("randomNR") == 0)
					{
						_0024self__0024555.RandomNR = UnityEngine.Random.Range(1, 5);
						if (_0024self__0024555.RandomNR == 1f)
						{
							_0024self__0024555.OP1.SetActive(value: true);
							_0024self__0024555.OP1_2.SetActive(value: true);
							_0024self__0024555.OP1_3.SetActive(value: true);
							PlayerPrefs.SetInt("randomNR", 1);
						}
						else if (_0024self__0024555.RandomNR == 2f)
						{
							_0024self__0024555.OP2.SetActive(value: true);
							_0024self__0024555.OP2_2.SetActive(value: true);
							PlayerPrefs.SetInt("randomNR", 2);
						}
						else if (_0024self__0024555.RandomNR == 3f)
						{
							_0024self__0024555.OP3.SetActive(value: true);
							_0024self__0024555.OP3_2.SetActive(value: true);
							PlayerPrefs.SetInt("randomNR", 3);
						}
						else if (_0024self__0024555.RandomNR == 4f)
						{
							_0024self__0024555.OP4.SetActive(value: true);
							_0024self__0024555.OP4_2.SetActive(value: true);
							PlayerPrefs.SetInt("randomNR", 4);
						}
					}
					else if (PlayerPrefs.GetInt("randomNR") == 1)
					{
						_0024self__0024555.OP1.SetActive(value: true);
						_0024self__0024555.OP1_2.SetActive(value: true);
						_0024self__0024555.OP1_3.SetActive(value: true);
						PlayerPrefs.SetInt("randomNR", 2);
					}
					else if (PlayerPrefs.GetInt("randomNR") == 2)
					{
						_0024self__0024555.OP2.SetActive(value: true);
						_0024self__0024555.OP2_2.SetActive(value: true);
						PlayerPrefs.SetInt("randomNR", 3);
					}
					else if (PlayerPrefs.GetInt("randomNR") == 3)
					{
						_0024self__0024555.OP3.SetActive(value: true);
						_0024self__0024555.OP3_2.SetActive(value: true);
						PlayerPrefs.SetInt("randomNR", 4);
					}
					else if (PlayerPrefs.GetInt("randomNR") == 4)
					{
						_0024self__0024555.OP4.SetActive(value: true);
						_0024self__0024555.OP4_2.SetActive(value: true);
						PlayerPrefs.SetInt("randomNR", 1);
					}
					if (_0024self__0024555.daysCounter == 0f)
					{
						_0024self__0024555.daysCounter = 1f;
					}
					result = (Yield(2, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				case 2:
					((SoundEffectsPlayerInBed)_0024self__0024555.soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
					result = (Yield(3, _0024self__0024555.StartCoroutine(_0024self__0024555.FadeText1(0f, 1f, 2f))) ? 1 : 0);
					break;
				case 3:
					result = (Yield(4, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024555.fadeTextSpeed = 1f;
					((backgroundSound)_0024self__0024555.soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
					result = (Yield(5, _0024self__0024555.StartCoroutine(_0024self__0024555.FadeText1(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 5:
					_0024self__0024555.day1Text.SetActive(value: false);
					_0024self__0024555.animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed");
					_0024self__0024555.kliverUrBedLjud.SetActive(value: true);
					if (PlayerPrefs.GetInt("musikOnOff") == 0)
					{
						_0024self__0024555.musicHolder.SetActive(value: true);
					}
					result = (Yield(6, _0024self__0024555.StartCoroutine(_0024self__0024555.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 6:
					_0024self__0024555.blackScreenTexture.SetActive(value: false);
					result = (Yield(7, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				case 7:
					_0024self__0024555.playerInBed.SetActive(value: false);
					_0024self__0024555.Player.SetActive(value: true);
					_0024self__0024555.joystick.SetActive(value: true);
					result = (Yield(8, _0024self__0024555.StartCoroutine(_0024self__0024555.FadeJoy(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 8:
				{
					float num = (_0024_0024190_0024551 = 0.5f);
					Color color = (_0024_0024191_0024552 = _0024self__0024555.joystickTexture.color);
					float num2 = (_0024_0024191_0024552.a = _0024_0024190_0024551);
					Color color2 = (_0024self__0024555.joystickTexture.color = _0024_0024191_0024552);
					float num3 = (_0024_0024192_0024553 = 0.5f);
					Color color4 = (_0024_0024193_0024554 = _0024self__0024555.joystickRingTexture.color);
					float num4 = (_0024_0024193_0024554.a = _0024_0024192_0024553);
					Color color5 = (_0024self__0024555.joystickRingTexture.color = _0024_0024193_0024554);
					_0024self__0024555.crouchButton.SetActive(value: true);
					_0024self__0024555.optionButton.SetActive(value: true);
					((EnemyAIGranny)_0024self__0024555.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
					_0024self__0024555.mittPrick.SetActive(value: true);
					_0024self__0024555.kliverUrBedLjud.SetActive(value: false);
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal startNewDay _0024self__0024556;

		public _0024Start_0024549(startNewDay self_)
		{
			_0024self__0024556 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024556);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeText1_0024557 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024558;

			internal float _0024_0024194_0024559;

			internal Color _0024_0024195_0024560;

			internal float _0024startLevel_0024561;

			internal float _0024endLevel_0024562;

			internal startNewDay _0024self__0024563;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024561 = startLevel;
				_0024endLevel_0024562 = endLevel;
				_0024self__0024563 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024558 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024558 += Time.deltaTime * _0024self__0024563.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024558 < 1f)
					{
						float num = (_0024_0024194_0024559 = Mathf.Lerp(_0024startLevel_0024561, _0024endLevel_0024562, _0024t_0024558));
						Color color = (_0024_0024195_0024560 = _0024self__0024563.day1.color);
						float num2 = (_0024_0024195_0024560.a = _0024_0024194_0024559);
						Color color2 = (_0024self__0024563.day1.color = _0024_0024195_0024560);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024564;

		internal float _0024endLevel_0024565;

		internal startNewDay _0024self__0024566;

		public _0024FadeText1_0024557(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024564 = startLevel;
			_0024endLevel_0024565 = endLevel;
			_0024self__0024566 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024564, _0024endLevel_0024565, _0024self__0024566);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeText2_0024567 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024568;

			internal float _0024_0024196_0024569;

			internal Color _0024_0024197_0024570;

			internal float _0024startLevel_0024571;

			internal float _0024endLevel_0024572;

			internal startNewDay _0024self__0024573;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024571 = startLevel;
				_0024endLevel_0024572 = endLevel;
				_0024self__0024573 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024568 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024568 += Time.deltaTime * _0024self__0024573.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024568 < 1f)
					{
						float num = (_0024_0024196_0024569 = Mathf.Lerp(_0024startLevel_0024571, _0024endLevel_0024572, _0024t_0024568));
						Color color = (_0024_0024197_0024570 = _0024self__0024573.day2.color);
						float num2 = (_0024_0024197_0024570.a = _0024_0024196_0024569);
						Color color2 = (_0024self__0024573.day2.color = _0024_0024197_0024570);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024574;

		internal float _0024endLevel_0024575;

		internal startNewDay _0024self__0024576;

		public _0024FadeText2_0024567(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024574 = startLevel;
			_0024endLevel_0024575 = endLevel;
			_0024self__0024576 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024574, _0024endLevel_0024575, _0024self__0024576);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeText3_0024577 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024578;

			internal float _0024_0024198_0024579;

			internal Color _0024_0024199_0024580;

			internal float _0024startLevel_0024581;

			internal float _0024endLevel_0024582;

			internal startNewDay _0024self__0024583;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024581 = startLevel;
				_0024endLevel_0024582 = endLevel;
				_0024self__0024583 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024578 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024578 += Time.deltaTime * _0024self__0024583.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024578 < 1f)
					{
						float num = (_0024_0024198_0024579 = Mathf.Lerp(_0024startLevel_0024581, _0024endLevel_0024582, _0024t_0024578));
						Color color = (_0024_0024199_0024580 = _0024self__0024583.day3.color);
						float num2 = (_0024_0024199_0024580.a = _0024_0024198_0024579);
						Color color2 = (_0024self__0024583.day3.color = _0024_0024199_0024580);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024584;

		internal float _0024endLevel_0024585;

		internal startNewDay _0024self__0024586;

		public _0024FadeText3_0024577(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024584 = startLevel;
			_0024endLevel_0024585 = endLevel;
			_0024self__0024586 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024584, _0024endLevel_0024585, _0024self__0024586);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeText4_0024587 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024588;

			internal float _0024_0024200_0024589;

			internal Color _0024_0024201_0024590;

			internal float _0024startLevel_0024591;

			internal float _0024endLevel_0024592;

			internal startNewDay _0024self__0024593;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024591 = startLevel;
				_0024endLevel_0024592 = endLevel;
				_0024self__0024593 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024588 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024588 += Time.deltaTime * _0024self__0024593.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024588 < 1f)
					{
						float num = (_0024_0024200_0024589 = Mathf.Lerp(_0024startLevel_0024591, _0024endLevel_0024592, _0024t_0024588));
						Color color = (_0024_0024201_0024590 = _0024self__0024593.day4.color);
						float num2 = (_0024_0024201_0024590.a = _0024_0024200_0024589);
						Color color2 = (_0024self__0024593.day4.color = _0024_0024201_0024590);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024594;

		internal float _0024endLevel_0024595;

		internal startNewDay _0024self__0024596;

		public _0024FadeText4_0024587(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024594 = startLevel;
			_0024endLevel_0024595 = endLevel;
			_0024self__0024596 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024594, _0024endLevel_0024595, _0024self__0024596);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeText5_0024597 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024598;

			internal float _0024_0024202_0024599;

			internal Color _0024_0024203_0024600;

			internal float _0024startLevel_0024601;

			internal float _0024endLevel_0024602;

			internal startNewDay _0024self__0024603;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024601 = startLevel;
				_0024endLevel_0024602 = endLevel;
				_0024self__0024603 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024598 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024598 += Time.deltaTime * _0024self__0024603.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024598 < 1f)
					{
						float num = (_0024_0024202_0024599 = Mathf.Lerp(_0024startLevel_0024601, _0024endLevel_0024602, _0024t_0024598));
						Color color = (_0024_0024203_0024600 = _0024self__0024603.day5.color);
						float num2 = (_0024_0024203_0024600.a = _0024_0024202_0024599);
						Color color2 = (_0024self__0024603.day5.color = _0024_0024203_0024600);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024604;

		internal float _0024endLevel_0024605;

		internal startNewDay _0024self__0024606;

		public _0024FadeText5_0024597(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024604 = startLevel;
			_0024endLevel_0024605 = endLevel;
			_0024self__0024606 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024604, _0024endLevel_0024605, _0024self__0024606);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024607 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024608;

			internal float _0024_0024204_0024609;

			internal Color _0024_0024205_0024610;

			internal float _0024startLevel_0024611;

			internal float _0024endLevel_0024612;

			internal startNewDay _0024self__0024613;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024611 = startLevel;
				_0024endLevel_0024612 = endLevel;
				_0024self__0024613 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024608 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024608 += Time.deltaTime * _0024self__0024613.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024608 < 1f)
					{
						float num = (_0024_0024204_0024609 = Mathf.Lerp(_0024startLevel_0024611, _0024endLevel_0024612, _0024t_0024608));
						Color color = (_0024_0024205_0024610 = _0024self__0024613.blackScreen.color);
						float num2 = (_0024_0024205_0024610.a = _0024_0024204_0024609);
						Color color2 = (_0024self__0024613.blackScreen.color = _0024_0024205_0024610);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024614;

		internal float _0024endLevel_0024615;

		internal startNewDay _0024self__0024616;

		public _0024Fade_0024607(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024614 = startLevel;
			_0024endLevel_0024615 = endLevel;
			_0024self__0024616 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024614, _0024endLevel_0024615, _0024self__0024616);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeJoy_0024617 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024618;

			internal float _0024_0024206_0024619;

			internal Color _0024_0024207_0024620;

			internal float _0024startLevel_0024621;

			internal float _0024endLevel_0024622;

			internal startNewDay _0024self__0024623;

			public _0024(float startLevel, float endLevel, startNewDay self_)
			{
				_0024startLevel_0024621 = startLevel;
				_0024endLevel_0024622 = endLevel;
				_0024self__0024623 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024618 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024618 += Time.deltaTime * _0024self__0024623.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024618 < 1f)
					{
						float num = (_0024_0024206_0024619 = Mathf.Lerp(_0024startLevel_0024621, _0024endLevel_0024622, _0024t_0024618));
						Color color = (_0024_0024207_0024620 = _0024self__0024623.joystickTexture.color);
						float num2 = (_0024_0024207_0024620.a = _0024_0024206_0024619);
						Color color2 = (_0024self__0024623.joystickTexture.color = _0024_0024207_0024620);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024624;

		internal float _0024endLevel_0024625;

		internal startNewDay _0024self__0024626;

		public _0024FadeJoy_0024617(float startLevel, float endLevel, startNewDay self_)
		{
			_0024startLevel_0024624 = startLevel;
			_0024endLevel_0024625 = endLevel;
			_0024self__0024626 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024624, _0024endLevel_0024625, _0024self__0024626);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024newDay_0024627 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal float _0024_0024208_0024628;

			internal Color _0024_0024209_0024629;

			internal float _0024_0024210_0024630;

			internal Color _0024_0024211_0024631;

			internal float _0024_0024212_0024632;

			internal Color _0024_0024213_0024633;

			internal float _0024_0024214_0024634;

			internal Color _0024_0024215_0024635;

			internal float _0024_0024216_0024636;

			internal Color _0024_0024217_0024637;

			internal float _0024_0024218_0024638;

			internal Color _0024_0024219_0024639;

			internal float _0024_0024220_0024640;

			internal Color _0024_0024221_0024641;

			internal float _0024_0024222_0024642;

			internal Color _0024_0024223_0024643;

			internal startNewDay _0024self__0024644;

			public _0024(startNewDay self_)
			{
				_0024self__0024644 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024644.daysCounter++;
					if (_0024self__0024644.daysCounter == 2f)
					{
						_0024self__0024644.fadeTextSpeed = 3f;
						((SoundEffectsPlayerInBed)_0024self__0024644.soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
						result = (Yield(2, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText2(0f, 1f, 2f))) ? 1 : 0);
						break;
					}
					if (_0024self__0024644.daysCounter == 3f)
					{
						if (PlayerPrefs.GetInt("ADSon") == 0)
						{
							if (HZVideoAd.IsAvailable())
							{
								HZVideoAd.Show();
							}
							else
							{
								HZInterstitialAd.Show();
							}
						}
						_0024self__0024644.fadeTextSpeed = 3f;
						((SoundEffectsPlayerInBed)_0024self__0024644.soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
						result = (Yield(8, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText3(0f, 1f, 2f))) ? 1 : 0);
						break;
					}
					if (_0024self__0024644.daysCounter == 4f)
					{
						_0024self__0024644.fadeTextSpeed = 3f;
						((SoundEffectsPlayerInBed)_0024self__0024644.soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
						result = (Yield(14, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText4(0f, 1f, 2f))) ? 1 : 0);
						break;
					}
					if (_0024self__0024644.daysCounter == 5f)
					{
						_0024self__0024644.fadeTextSpeed = 3f;
						((SoundEffectsPlayerInBed)_0024self__0024644.soundHolder.GetComponent(typeof(SoundEffectsPlayerInBed))).startTextSound();
						result = (Yield(20, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText5(0f, 1f, 2f))) ? 1 : 0);
						break;
					}
					if (_0024self__0024644.daysCounter == 6f)
					{
						_0024self__0024644.StartCoroutine(((playerDead)_0024self__0024644.gameController.GetComponent(typeof(playerDead))).startEndScene());
					}
					goto IL_1024;
				case 2:
					result = (Yield(3, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024644.fadeTextSpeed = 1f;
					((backgroundSound)_0024self__0024644.soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
					result = (Yield(4, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText2(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 4:
					_0024self__0024644.day2Text.SetActive(value: false);
					_0024self__0024644.doorRoom1.gameObject.tag = "innerdoorLocked";
					_0024self__0024644.animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed2");
					_0024self__0024644.animationHolder.GetComponent<Animation>()["PlayerInBed"].speed = 1f;
					_0024self__0024644.kliverUrBedLjud.SetActive(value: true);
					result = (Yield(5, _0024self__0024644.StartCoroutine(_0024self__0024644.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 5:
					_0024self__0024644.blackScreenTexture.SetActive(value: false);
					result = (Yield(6, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				case 6:
					_0024self__0024644.playerInBed.SetActive(value: false);
					_0024self__0024644.Player.SetActive(value: true);
					_0024self__0024644.haveToLeaveText.SetActive(value: true);
					((FPSControllerNEW)_0024self__0024644.Player.GetComponent(typeof(FPSControllerNEW))).day2 = true;
					((Footsteps)_0024self__0024644.playerCam.GetComponent(typeof(Footsteps))).day2 = true;
					_0024self__0024644.joystick.SetActive(value: true);
					result = (Yield(7, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeJoy(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 7:
				{
					float num13 = (_0024_0024208_0024628 = 0.5f);
					Color color19 = (_0024_0024209_0024629 = _0024self__0024644.joystickTexture.color);
					float num14 = (_0024_0024209_0024629.a = _0024_0024208_0024628);
					Color color20 = (_0024self__0024644.joystickTexture.color = _0024_0024209_0024629);
					float num15 = (_0024_0024210_0024630 = 0.5f);
					Color color22 = (_0024_0024211_0024631 = _0024self__0024644.joystickRingTexture.color);
					float num16 = (_0024_0024211_0024631.a = _0024_0024210_0024630);
					Color color23 = (_0024self__0024644.joystickRingTexture.color = _0024_0024211_0024631);
					_0024self__0024644.crouchButton.SetActive(value: true);
					_0024self__0024644.optionButton.SetActive(value: true);
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
					((EnemyEye)_0024self__0024644.GrannyEye.GetComponent(typeof(EnemyEye))).seeRange = 200f;
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).timerBed = 0f;
					_0024self__0024644.mittPrick.SetActive(value: true);
					_0024self__0024644.kliverUrBedLjud.SetActive(value: false);
					goto IL_1024;
				}
				case 8:
					result = (Yield(9, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 9:
					_0024self__0024644.fadeTextSpeed = 1f;
					((backgroundSound)_0024self__0024644.soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
					result = (Yield(10, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText3(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 10:
					_0024self__0024644.day3Text.SetActive(value: false);
					_0024self__0024644.doorRoom2.gameObject.tag = "innerdoorLocked";
					_0024self__0024644.animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed3");
					_0024self__0024644.animationHolder.GetComponent<Animation>()["PlayerInBed"].speed = 1f;
					_0024self__0024644.kliverUrBedLjud.SetActive(value: true);
					result = (Yield(11, _0024self__0024644.StartCoroutine(_0024self__0024644.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 11:
					_0024self__0024644.blackScreenTexture.SetActive(value: false);
					result = (Yield(12, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				case 12:
					_0024self__0024644.playerInBed.SetActive(value: false);
					_0024self__0024644.Player.SetActive(value: true);
					((FPSControllerNEW)_0024self__0024644.Player.GetComponent(typeof(FPSControllerNEW))).day2 = false;
					((Footsteps)_0024self__0024644.playerCam.GetComponent(typeof(Footsteps))).day2 = false;
					((FPSControllerNEW)_0024self__0024644.Player.GetComponent(typeof(FPSControllerNEW))).day3 = true;
					((Footsteps)_0024self__0024644.playerCam.GetComponent(typeof(Footsteps))).day3 = true;
					_0024self__0024644.joystick.SetActive(value: true);
					result = (Yield(13, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeJoy(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 13:
				{
					float num9 = (_0024_0024212_0024632 = 0.5f);
					Color color13 = (_0024_0024213_0024633 = _0024self__0024644.joystickTexture.color);
					float num10 = (_0024_0024213_0024633.a = _0024_0024212_0024632);
					Color color14 = (_0024self__0024644.joystickTexture.color = _0024_0024213_0024633);
					float num11 = (_0024_0024214_0024634 = 0.5f);
					Color color16 = (_0024_0024215_0024635 = _0024self__0024644.joystickRingTexture.color);
					float num12 = (_0024_0024215_0024635.a = _0024_0024214_0024634);
					Color color17 = (_0024self__0024644.joystickRingTexture.color = _0024_0024215_0024635);
					_0024self__0024644.crouchButton.SetActive(value: true);
					_0024self__0024644.optionButton.SetActive(value: true);
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
					((EnemyEye)_0024self__0024644.GrannyEye.GetComponent(typeof(EnemyEye))).seeRange = 200f;
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).timerBed = 0f;
					_0024self__0024644.mittPrick.SetActive(value: true);
					_0024self__0024644.kliverUrBedLjud.SetActive(value: false);
					goto IL_1024;
				}
				case 14:
					result = (Yield(15, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 15:
					_0024self__0024644.fadeTextSpeed = 1f;
					((backgroundSound)_0024self__0024644.soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
					result = (Yield(16, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText4(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 16:
					_0024self__0024644.day4Text.SetActive(value: false);
					_0024self__0024644.animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed2");
					_0024self__0024644.animationHolder.GetComponent<Animation>()["PlayerInBed"].speed = 1f;
					_0024self__0024644.kliverUrBedLjud.SetActive(value: true);
					_0024self__0024644.bloodscreen.SetActive(value: true);
					_0024self__0024644.bloodOnBed.SetActive(value: true);
					result = (Yield(17, _0024self__0024644.StartCoroutine(_0024self__0024644.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 17:
					_0024self__0024644.blackScreenTexture.SetActive(value: false);
					result = (Yield(18, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				case 18:
					_0024self__0024644.playerInBed.SetActive(value: false);
					_0024self__0024644.Player.SetActive(value: true);
					_0024self__0024644.joystick.SetActive(value: true);
					result = (Yield(19, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeJoy(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 19:
				{
					float num5 = (_0024_0024216_0024636 = 0.5f);
					Color color7 = (_0024_0024217_0024637 = _0024self__0024644.joystickTexture.color);
					float num6 = (_0024_0024217_0024637.a = _0024_0024216_0024636);
					Color color8 = (_0024self__0024644.joystickTexture.color = _0024_0024217_0024637);
					float num7 = (_0024_0024218_0024638 = 0.5f);
					Color color10 = (_0024_0024219_0024639 = _0024self__0024644.joystickRingTexture.color);
					float num8 = (_0024_0024219_0024639.a = _0024_0024218_0024638);
					Color color11 = (_0024self__0024644.joystickRingTexture.color = _0024_0024219_0024639);
					_0024self__0024644.crouchButton.SetActive(value: true);
					_0024self__0024644.optionButton.SetActive(value: true);
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
					((EnemyEye)_0024self__0024644.GrannyEye.GetComponent(typeof(EnemyEye))).seeRange = 200f;
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).timerBed = 0f;
					_0024self__0024644.mittPrick.SetActive(value: true);
					_0024self__0024644.kliverUrBedLjud.SetActive(value: false);
					goto IL_1024;
				}
				case 20:
					result = (Yield(21, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 21:
					_0024self__0024644.fadeTextSpeed = 1f;
					((backgroundSound)_0024self__0024644.soundHolder2.GetComponent(typeof(backgroundSound))).fadeUp = true;
					result = (Yield(22, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeText5(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 22:
					_0024self__0024644.day5Text.SetActive(value: false);
					_0024self__0024644.animationHolder.GetComponent<Animation>().CrossFade("PlayerInBed");
					_0024self__0024644.animationHolder.GetComponent<Animation>()["PlayerInBed"].speed = 1f;
					_0024self__0024644.kliverUrBedLjud.SetActive(value: true);
					result = (Yield(23, _0024self__0024644.StartCoroutine(_0024self__0024644.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 23:
					_0024self__0024644.blackScreenTexture.SetActive(value: false);
					result = (Yield(24, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				case 24:
					_0024self__0024644.playerInBed.SetActive(value: false);
					_0024self__0024644.Player.SetActive(value: true);
					_0024self__0024644.joystick.SetActive(value: true);
					result = (Yield(25, _0024self__0024644.StartCoroutine(_0024self__0024644.FadeJoy(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 25:
				{
					float num = (_0024_0024220_0024640 = 0.5f);
					Color color = (_0024_0024221_0024641 = _0024self__0024644.joystickTexture.color);
					float num2 = (_0024_0024221_0024641.a = _0024_0024220_0024640);
					Color color2 = (_0024self__0024644.joystickTexture.color = _0024_0024221_0024641);
					float num3 = (_0024_0024222_0024642 = 0.5f);
					Color color4 = (_0024_0024223_0024643 = _0024self__0024644.joystickRingTexture.color);
					float num4 = (_0024_0024223_0024643.a = _0024_0024222_0024642);
					Color color5 = (_0024self__0024644.joystickRingTexture.color = _0024_0024223_0024643);
					_0024self__0024644.crouchButton.SetActive(value: true);
					_0024self__0024644.optionButton.SetActive(value: true);
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = true;
					((EnemyEye)_0024self__0024644.GrannyEye.GetComponent(typeof(EnemyEye))).seeRange = 200f;
					((EnemyAIGranny)_0024self__0024644.Granny.GetComponent(typeof(EnemyAIGranny))).timerBed = 0f;
					_0024self__0024644.mittPrick.SetActive(value: true);
					_0024self__0024644.kliverUrBedLjud.SetActive(value: false);
					goto IL_1024;
				}
				case 1:
					{
						result = 0;
						break;
					}
					IL_1024:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal startNewDay _0024self__0024645;

		public _0024newDay_0024627(startNewDay self_)
		{
			_0024self__0024645 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024645);
		}
	}

	public float fadeBlackSpeed;

	public float fadeTextSpeed;

	public GUITexture blackScreen;

	public GameObject blackScreenTexture;

	public GameObject bloodscreen;

	public GameObject bloodOnBed;

	public GUITexture day1;

	public GameObject day1Text;

	public GUITexture day2;

	public GameObject day2Text;

	public GUITexture day3;

	public GameObject day3Text;

	public GUITexture day4;

	public GameObject day4Text;

	public GUITexture day5;

	public GameObject day5Text;

	public GameObject animationHolder;

	public GameObject playerInBed;

	public GameObject Player;

	public Transform playerCam;

	public Transform playerHead;

	public GameObject joystick;

	public GUITexture joystickTexture;

	public GUITexture joystickRingTexture;

	public GameObject crouchButton;

	public GameObject optionButton;

	public GameObject mittPrick;

	public GameObject Granny;

	public GameObject GrannyEye;

	public float daysCounter;

	public GameObject doorRoom1;

	public GameObject doorRoom2;

	public GameObject doorklocka1;

	public GameObject doorklocka2;

	public GameObject gameController;

	public GameObject soundHolder;

	public GameObject soundHolder2;

	public GameObject musicHolder;

	public GameObject kliverUrBedLjud;

	public GameObject haveToLeaveText;

	public saveSensitivityData scriptC;

	public GameObject savedValue;

	public float RandomNR;

	public GameObject OP1;

	public GameObject OP1_2;

	public GameObject OP1_3;

	public GameObject OP2;

	public GameObject OP2_2;

	public GameObject OP3;

	public GameObject OP3_2;

	public GameObject OP4;

	public GameObject OP4_2;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024549(this).GetEnumerator();
	}

	public virtual void Update()
	{
	}

	public virtual IEnumerator FadeText1(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeText1_0024557(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeText2(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeText2_0024567(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeText3(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeText3_0024577(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeText4(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeText4_0024587(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeText5(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeText5_0024597(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024607(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeJoy(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeJoy_0024617(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator newDay()
	{
		return new _0024newDay_0024627(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Touch controls for the mobile port.
// Left half of the screen = movement joystick, right half = look (drag),
// on-screen buttons stand in for the keyboard/mouse keys the PC code reads.
// Game scripts call MobileInput.GetKeyDown(...) etc. instead of Input.*;
// on desktop the real keyboard still works.
[DefaultExecutionOrder(-1000)]
public class MobileInput : MonoBehaviour
{
	public static Vector2 Move;          // -1..1, joystick
	public static Vector2 Look;          // degrees-ish per frame, look drag
	public static bool TouchMode;

	static readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
	static readonly HashSet<KeyCode> down = new HashSet<KeyCode>();
	static readonly HashSet<KeyCode> up = new HashSet<KeyCode>();
	static int downFrame = -1;

	class Btn
	{
		public KeyCode key; public string label; public Rect rect; public bool hold;
		public Btn(KeyCode k, string l) { key = k; label = l; }
	}

	readonly List<Btn> buttons = new List<Btn>();
	int moveFinger = -1, lookFinger = -1;
	Vector2 moveOrigin, movePos;
	readonly Dictionary<int, Btn> fingerBtn = new Dictionary<int, Btn>();
	Texture2D circle, solid;
	GUIStyle labelStyle;
	float unit;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	static void Boot()
	{
		TouchMode = Application.isMobilePlatform || Input.touchSupported && !Application.isEditor;
		if (!TouchMode) return;
		// mouse simulation stays on so IMGUI menus (sensitivity slider) still work with touch;
		// gameplay mouse reads go through MobileInput and ignore simulated mouse.
		Screen.sleepTimeout = SleepTimeout.NeverSleep;
		var go = new GameObject("MobileInput");
		DontDestroyOnLoad(go);
		go.AddComponent<MobileInput>();
	}

	// ---- API used by game scripts ----
	public static bool GetKeyDown(KeyCode k) { return Input.GetKeyDown(k) || down.Contains(k); }
	public static bool GetKey(KeyCode k) { return Input.GetKey(k) || held.Contains(k); }
	public static bool GetKeyUp(KeyCode k) { return Input.GetKeyUp(k) || up.Contains(k); }
	public static float HwAxis(string axis) { return TouchMode ? 0f : UnityStandardAssets.CrossPlatformInput.CrossPlatformInputManager.GetAxis(axis); }

	public static bool GetMouseButtonDown(int b)
	{
		if (TouchMode) return b == 0 && down.Contains(KeyCode.Mouse0);
		return Input.GetMouseButtonDown(b);
	}
	public static bool GetMouseButtonUp(int b)
	{
		if (TouchMode) return false;
		return Input.GetMouseButtonUp(b);
	}

	void Awake()
	{
		circle = MakeCircle(128);
		solid = new Texture2D(1, 1); solid.SetPixel(0, 0, Color.white); solid.Apply();
		buttons.Add(new Btn(KeyCode.E, "撿/開\nE"));
		buttons.Add(new Btn(KeyCode.Space, "丟下"));
		buttons.Add(new Btn(KeyCode.Mouse0, "射擊"));
		buttons.Add(new Btn(KeyCode.C, "蹲下"));
		buttons.Add(new Btn(KeyCode.LeftShift, "跑步") { hold = true });
		buttons.Add(new Btn(KeyCode.F, "使用\nF") { hold = true });
		buttons.Add(new Btn(KeyCode.R, "躲藏\nR"));
		buttons.Add(new Btn(KeyCode.W, "車前進"));
		buttons.Add(new Btn(KeyCode.S, "車後退"));
		buttons.Add(new Btn(KeyCode.Escape, "選單"));
	}

	void Layout()
	{
		unit = Mathf.Min(Screen.width, Screen.height) / 7f;
		float s = unit * 1.15f, g = unit * 0.15f;
		float right = Screen.width - g, bottom = Screen.height - g;
		// main cluster bottom-right (2 rows x 3)
		Place(0, right - s, bottom - s, s);             // E
		Place(2, right - s, bottom - 2 * s - g, s);     // shoot
		Place(1, right - 2 * s - g, bottom - s, s);     // drop
		Place(3, right - 3 * s - 2 * g, bottom - s, s); // crouch
		Place(5, right - 2 * s - g, bottom - 2 * s - g, s); // F
		Place(6, right - 3 * s - 2 * g, bottom - 2 * s - g, s); // R
		float sm = s * 0.75f;
		Place(4, g, Screen.height * 0.35f, sm);         // run toggle, left side
		Place(7, right - sm, g + sm + g, sm);           // car fwd
		Place(8, right - 2 * sm - g, g + sm + g, sm);   // car back
		Place(9, right - sm, g, sm);                    // menu top-right
	}

	void Place(int i, float x, float y, float s) { buttons[i].rect = new Rect(x, y, s, s); }

	void Update()
	{
		Layout();
		if (downFrame != Time.frameCount) { down.Clear(); up.Clear(); downFrame = Time.frameCount; }
		Look = Vector2.zero;

		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch t = Input.GetTouch(i);
			Vector2 gp = new Vector2(t.position.x, Screen.height - t.position.y); // GUI coords
			switch (t.phase)
			{
				case TouchPhase.Began:
					Btn hit = null;
					foreach (var b in buttons) if (b.rect.Contains(gp)) { hit = b; break; }
					if (hit != null)
					{
						fingerBtn[t.fingerId] = hit;
						if (hit.key == KeyCode.LeftShift)
						{
							// toggle run
							if (held.Contains(KeyCode.LeftShift)) held.Remove(KeyCode.LeftShift); else held.Add(KeyCode.LeftShift);
						}
						else { down.Add(hit.key); held.Add(hit.key); }
					}
					else if (gp.x < Screen.width * 0.4f && moveFinger < 0)
					{
						moveFinger = t.fingerId; moveOrigin = movePos = t.position;
					}
					else if (lookFinger < 0)
					{
						lookFinger = t.fingerId;
					}
					break;
				case TouchPhase.Moved:
				case TouchPhase.Stationary:
					if (t.fingerId == moveFinger) movePos = t.position;
					else if (t.fingerId == lookFinger)
						Look += t.deltaPosition / Screen.height * 90f;
					break;
				case TouchPhase.Ended:
				case TouchPhase.Canceled:
					Btn b2;
					if (fingerBtn.TryGetValue(t.fingerId, out b2))
					{
						if (b2.key != KeyCode.LeftShift) { held.Remove(b2.key); up.Add(b2.key); }
						fingerBtn.Remove(t.fingerId);
					}
					if (t.fingerId == moveFinger) { moveFinger = -1; }
					if (t.fingerId == lookFinger) lookFinger = -1;
					break;
			}
		}

		if (moveFinger >= 0)
		{
			Vector2 d = (movePos - moveOrigin) / (unit * 1.2f);
			Move = Vector2.ClampMagnitude(d, 1f);
		}
		else Move = Vector2.zero;
	}

	void OnGUI()
	{
		if (labelStyle == null)
		{
			labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = true };
			labelStyle.normal.textColor = Color.white;
		}
		labelStyle.fontSize = Mathf.RoundToInt(unit * 0.22f);
		GUI.depth = -100;
		Color old = GUI.color;
		// joystick
		if (moveFinger >= 0)
		{
			float r = unit * 1.2f;
			Vector2 o = new Vector2(moveOrigin.x, Screen.height - moveOrigin.y);
			GUI.color = new Color(1, 1, 1, 0.25f);
			GUI.DrawTexture(new Rect(o.x - r, o.y - r, 2 * r, 2 * r), circle);
			Vector2 k = o + new Vector2(Move.x, -Move.y) * r;
			GUI.color = new Color(1, 1, 1, 0.5f);
			GUI.DrawTexture(new Rect(k.x - r * 0.45f, k.y - r * 0.45f, r * 0.9f, r * 0.9f), circle);
		}
		foreach (var b in buttons)
		{
			bool on = held.Contains(b.key);
			GUI.color = on ? new Color(1f, 0.8f, 0.3f, 0.55f) : new Color(0f, 0f, 0f, 0.35f);
			GUI.DrawTexture(b.rect, circle);
			GUI.color = new Color(1, 1, 1, 0.85f);
			GUI.Label(b.rect, b.label, labelStyle);
		}
		GUI.color = old;
	}

	static Texture2D MakeCircle(int n)
	{
		var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
		float c = (n - 1) / 2f;
		for (int y = 0; y < n; y++)
			for (int x = 0; x < n; x++)
			{
				float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
				t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1f - d) * n * 0.5f)));
			}
		t.Apply();
		return t;
	}
}

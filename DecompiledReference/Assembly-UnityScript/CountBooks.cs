using System;
using UnityEngine;

[Serializable]
public class CountBooks : MonoBehaviour
{
	public int books;

	public GUIText bookText;

	public bool findAllBooks;

	public GameObject allaBooksSkylt;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		bookText.text = books.ToString() + " / 8";
		if (books == 8 && !findAllBooks)
		{
			findAllBooks = true;
			allaBooksSkylt.SetActive(value: true);
			((TextInactivate)allaBooksSkylt.GetComponent(typeof(TextInactivate))).travelDown = true;
		}
	}

	public virtual void countUpBooks()
	{
		books++;
	}

	public virtual void Main()
	{
	}
}

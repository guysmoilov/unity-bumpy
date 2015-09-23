using UnityEngine;
using System.Collections;

public interface IMyTouch {
	TouchPhase phase {get; set;}
	Vector2 position {get; set;}
	int fingerId {get; set;}
}

public class MyTouchImpl : IMyTouch  {
	public TouchPhase phase
	{
		get;
		set;
	}

	public Vector2 position
	{
		get;
		set;
	}

	public int fingerId
	{
		get;
		set;
	}

	public MyTouchImpl(Touch orig) {
		phase = orig.phase;
		position = orig.position;
		fingerId = orig.fingerId;
	}
}

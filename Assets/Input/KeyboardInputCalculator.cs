using UnityEngine;
using UniRx;

public class KeyboardInputCalculator : IObservable<Direction> {

	private Subject<Direction> DirectionStream {
		get;
		set;
	}

	public KeyboardInputCalculator (IObservable<Vector2> inputAxisStream)
	{
		DirectionStream = new Subject<Direction>();

		inputAxisStream.Subscribe(axes =>
		                          DirectionStream.OnNext(CalculateDirection(axes)));
	}

	private Direction CalculateDirection(Vector2 axes) {

		if (axes == Vector2.zero) {
			return Direction.Neutral;	
		}

		float x = axes.x;
		float y = axes.y;

		if (Mathf.Abs(x) < Mathf.Abs(y)) {
			return y > 0 ? Direction.Up : Direction.Down;
		}
		else {
			return x > 0 ? Direction.Right : Direction.Left;
		}
	}

	public System.IDisposable Subscribe(IObserver<Direction> observer)
	{
		return DirectionStream.Subscribe(observer);
	}
}

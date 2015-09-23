using UnityEngine;
using System.Collections;
using UniRx;

public class TouchInputCalculator : IObservable<Direction> {

	private Subject<Direction> DirectionStream {
		get;
		set;
	}

	private IObservable<IMyTouch> TouchStartStream 
	{
		get;
		set;
	}

	private static readonly TouchPhase[] ongoingTouchPhases = new TouchPhase[] {TouchPhase.Moved, TouchPhase.Moved};
	private IObservable<IMyTouch> TouchOnGoingStream 
	{
		get;
		set;
	}

	private static readonly TouchPhase[] endTouchPhases = new TouchPhase[] {TouchPhase.Ended, TouchPhase.Canceled};
	private IObservable<IMyTouch> TouchEndStream 
	{
		get;
		set;
	}

	public TouchInputCalculator(IObservable<IMyTouch[]> touchStream) {
		var firstTouchStream = touchStream.SelectMany(touches => {
			var firstFingerIndex = System.Array.FindIndex(touches, t => t.fingerId == 0);

			if (firstFingerIndex == -1) 
			{
				return Observable.Empty<IMyTouch>();
			}
			else 
			{
				return Observable.Return<IMyTouch>(touches[firstFingerIndex]);
			}
		});

		TouchStartStream = firstTouchStream.Where(touch => TouchPhase.Began == touch.phase);
		TouchOnGoingStream = firstTouchStream.Where(touch => ongoingTouchPhases.Contains(touch.phase));
		TouchEndStream = firstTouchStream.Where(touch => endTouchPhases.Contains(touch.phase));

		DirectionStream = new Subject<Direction>();
	}

	private Direction CalculateDirection(IMyTouch[] touches) {
		throw new System.NotImplementedException();
	}

	public System.IDisposable Subscribe(IObserver<Direction> observer)
	{
		return DirectionStream.Subscribe(observer);
	}
}

using UnityEngine;
using System.Collections;
using UniRx;

public class TouchInputCalculator : IObservable<Direction> {

	private float DeadZone {
		get;
		set;
	}

	private float DPI {
		get; set;
	}

	private Subject<Direction> DirectionStream {
		get;
		set;
	}

	private IObservable<IMyTouch> TouchStartStream 
	{
		get;
		set;
	}

	private static readonly TouchPhase[] ongoingTouchPhases = new TouchPhase[] {TouchPhase.Moved, TouchPhase.Stationary};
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

	public TouchInputCalculator(IObservable<IMyTouch[]> touchStream, float deadZoneInInches, float dpi) {

		DeadZone = deadZoneInInches;
		DPI = dpi;
		DirectionStream = new Subject<Direction>();

		var firstFingerTouchStream = touchStream.SelectMany(touches => {
			var firstFingerIndex = System.Array.FindIndex(touches, t => t.fingerId == 0);

			return firstFingerIndex == -1 ? 
				Observable.Empty<IMyTouch>() : 
				Observable.Return<IMyTouch>(touches[firstFingerIndex]);
		});

		TouchStartStream = firstFingerTouchStream.Where(touch => TouchPhase.Began == touch.phase);
		TouchOnGoingStream = firstFingerTouchStream.Where(touch => ongoingTouchPhases.Contains(touch.phase));
		TouchEndStream = firstFingerTouchStream.Where(touch => endTouchPhases.Contains(touch.phase));

	}

	private Direction CalculateDirection(IMyTouch[] touches) {
		throw new System.NotImplementedException();
	}

	public System.IDisposable Subscribe(IObserver<Direction> observer)
	{
		return DirectionStream.Subscribe(observer);
	}
}

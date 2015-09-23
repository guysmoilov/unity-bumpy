using UnityEngine;
using System.Linq;
using UniRx;

public class InputLoader : PresenterBase {

	public IObservable<Direction> DirectionStream {
		get;
		private set;
	}

	protected override IPresenter[] Children
	{
		get
		{
			return EmptyChildren;
		}
	}

	protected override void BeforeInitialize()
	{
		var updates = Observable.EveryUpdate();

		if (Input.touchSupported) {
			DirectionStream = new TouchInputCalculator(updates.Select(_ => Input.touches.Select(t => new MyTouchImpl(t) as IMyTouch).ToArray()));
		}
		else {
			DirectionStream = new KeyboardInputCalculator();
		}
	}

	protected override void Initialize()
	{
	}
}

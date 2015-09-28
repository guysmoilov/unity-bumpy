using UnityEngine;
using System.Linq;
using UniRx;

public interface IInputProvider {
	IObservable<Direction> DirectionStream { get; }
}

public class InputLoader : PresenterBase, IInputProvider {

	public const float DEAD_ZONE_INCHES = 0.25f;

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
			var touchStream = updates.Select(_ => Input.touches.Select(t => new MyTouchImpl(t) as IMyTouch).ToArray());
			DirectionStream = new TouchInputCalculator(touchStream, DEAD_ZONE_INCHES, Screen.dpi);
		}
		else {
			var axesStream = updates.Select(_ => new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")));
			DirectionStream = new KeyboardInputCalculator(axesStream);
		}
	}

	protected override void Initialize()
	{
	}
}

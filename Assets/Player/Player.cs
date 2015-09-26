using UniRx;
using UnityEngine;

public enum PlayerState {
	Idle,
	Rising,
	Falling,
	MovingRight,
	MovingLeft,
	Dying
}

public interface IPlayer {

	ReactiveProperty<IObservable<Direction>> DirectionStream { get; set; }

	ReactiveProperty<PlayerState> State { get; set; }

	ReactiveProperty<Vector2> Position {get; set;}

	ReactiveProperty<IObservable<Unit>> AnimationFinishStream { get; set; }
}

public class PlayerImpl : IPlayer{

	public ReactiveProperty<PlayerState> State{ get; set; }
	public ReactiveProperty<Vector2> Position{ get; set; }
	public ReactiveProperty<IObservable<Direction>> DirectionStream{ get; set; }
	public ReactiveProperty<IObservable<Unit>> AnimationFinishStream { get; set; }

	public PlayerImpl () : this(Vector2.zero)
	{
	}

	public PlayerImpl (Vector2 position)
	{
		this.State = new ReactiveProperty<PlayerState>(PlayerState.Idle);
		this.Position = new ReactiveProperty<Vector2>(position);

		this.DirectionStream = new ReactiveProperty<IObservable<Direction>>(Observable.Empty<Direction>());
		this.DirectionStream
			.SelectMany(dirStream => dirStream)
			.DistinctUntilChanged()
			.Subscribe(dir => Debug.Log(string.Format("player detected direction change: {0}", dir.ToString())));

		this.AnimationFinishStream = new ReactiveProperty<IObservable<Unit>>(Observable.Empty<Unit>());
		this.AnimationFinishStream
			.SelectMany(u => u)
			.Subscribe(_ => Debug.Log("player detected animation finish"));
	}

}

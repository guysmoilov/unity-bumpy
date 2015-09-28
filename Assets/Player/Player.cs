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

	private IObservable<Direction> workingDirectionStream;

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
		this.workingDirectionStream = 
			this.DirectionStream
			.SelectMany(dirStream => dirStream) // Flattens the reactive property
			.Replay(1); // Replay last direction input for the stream created for the duration of each animation

		this.AnimationFinishStream = new ReactiveProperty<IObservable<Unit>>(Observable.Empty<Unit>());

		var latestDirectionInAnimationStream = 
			this.AnimationFinishStream
			.SelectMany(u => u) // Flattens the reactive property
			.Select(_ => workingDirectionStream)
			.Switch();
	}
}

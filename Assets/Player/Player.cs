using UniRx;
using UnityEngine;
using System;
using System.Collections.Generic;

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

	static readonly IDictionary<PlayerState, Func<Direction, PlayerState>> stateMachine;

	private static PlayerState StandardGroundTransitions(Direction dir) {
		var retVal = PlayerState.Idle;
		
		switch (dir) 
		{
		case Direction.Right:
			retVal = PlayerState.MovingRight;
			break;
		case Direction.Left:
			retVal = PlayerState.MovingLeft;
			break;
		case Direction.Up:
			retVal = PlayerState.Rising;
			break;
		}
		
		return retVal;
	}

	private static PlayerState RisingTransitions(Direction dir) {
		var retVal = PlayerState.Rising;
		
		switch (dir) 
		{
		case Direction.Right:
			retVal = PlayerState.MovingRight;
			break;
		case Direction.Left:
			retVal = PlayerState.MovingLeft;
			break;
		case Direction.Down:
			retVal = PlayerState.Falling;
			break;
		}
		
		return retVal;
	}

	static PlayerImpl() {
		stateMachine = new Dictionary<PlayerState, Func<Direction, PlayerState>>();

		stateMachine.Add(PlayerState.Idle, StandardGroundTransitions);
		stateMachine.Add(PlayerState.MovingLeft, StandardGroundTransitions);
		stateMachine.Add(PlayerState.MovingRight, StandardGroundTransitions);
		stateMachine.Add(PlayerState.Rising, RisingTransitions);
	}

	private ReactiveProperty<Direction> latestDirection;

	public ReactiveProperty<PlayerState> State{ get; set; }
	public ReactiveProperty<Vector2> Position{ get; set; }
	public ReactiveProperty<IObservable<Direction>> DirectionStream{ get; set; }
	public ReactiveProperty<IObservable<Unit>> AnimationFinishStream { get; set; }


	public PlayerImpl () : this(Vector2.zero)
	{
	}

	public PlayerImpl (Vector2 position)
	{
		this.Position = new ReactiveProperty<Vector2>(position);

		this.DirectionStream = new ReactiveProperty<IObservable<Direction>>(Observable.Empty<Direction>());
		var directions = 
			this.DirectionStream
				.SelectMany(dirStream => dirStream)
				.DistinctUntilChanged(); // Flattens the reactive property

		latestDirection = new ReactiveProperty<Direction>(directions.StartWith(Direction.Neutral));

		this.AnimationFinishStream = new ReactiveProperty<IObservable<Unit>>(Observable.Empty<Unit>());
		var animationFinishes =
			this.AnimationFinishStream
				.SelectMany(u => u);

		this.State = new ReactiveProperty<PlayerState>(
			animationFinishes.Select(u => stateMachine[State.Value](latestDirection.Value) )
			.StartWith(PlayerState.Idle));
	}
}

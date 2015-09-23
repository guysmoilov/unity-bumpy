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

	ReactiveProperty<PlayerState> State 
	{
		get;
		set;
	}

	ReactiveProperty<Vector2> Position 
	{
		get;
		set;
	}
}

public class PlayerImpl : IPlayer{

	public PlayerImpl () : this(Vector2.zero)
	{
	}

	public PlayerImpl (Vector2 position)
	{
		this.State = new ReactiveProperty<PlayerState>(PlayerState.Idle);
		this.Position = new ReactiveProperty<Vector2>(position);
	}

	public ReactiveProperty<PlayerState> State
	{
		get;
		set;
	}

	public ReactiveProperty<Vector2> Position
	{
		get;
		set;
	}
}

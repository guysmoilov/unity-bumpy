using UnityEngine;
using UniRx;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading;

[TestFixture, Timeout(500)]
public class PlayerImplTest {

	IDictionary<Direction, PlayerState> directionsToStates = new Dictionary<Direction, PlayerState>();

	[TestFixtureSetUp]
	public void init() {
		directionsToStates.Add(Direction.Right, PlayerState.MovingRight);
		directionsToStates.Add(Direction.Left, PlayerState.MovingLeft);
		directionsToStates.Add(Direction.Up, PlayerState.Rising);
		directionsToStates.Add(Direction.Down, PlayerState.Falling);
	}

	#region ctor

	[Test]
	public void testPlayerCtor_default() {
		var player = new PlayerImpl();

		Assert.AreEqual(player.Position.Value, Vector2.zero);
		Assert.AreEqual(player.State.Value, PlayerState.Idle);
	}
	
	[Test]
	public void testPlayerCtor_initPosition() {
		var player = new PlayerImpl(new Vector2(1,2));
		
		Assert.AreEqual(player.Position.Value, new Vector2(1,2));
		Assert.AreEqual(player.State.Value, PlayerState.Idle);
	}

	#endregion

	#region setup

	private void setupPlayerObservables(IPlayer player, IObservable<Direction> directionStream, IObservable<Unit> animationFinishStream, Action<PlayerState> subscribeAction) {
		player.DirectionStream.Value = directionStream;
		player.AnimationFinishStream.Value = animationFinishStream;
		player.State.Skip(1).SubscribeOn(Scheduler.Immediate).ObserveOn(Scheduler.Immediate).Subscribe(subscribeAction);
	}

	private PlayerImpl setupPlayer(IObservable<Direction> directionStream, IObservable<Unit> animationFinishStream, Action<PlayerState> subscribeAction) {
		var player = new PlayerImpl();
		setupPlayerObservables(player, directionStream, animationFinishStream, subscribeAction);
		return player;
	}

	#endregion

	#region animation finish wait

	[Test]
	public void testPlayerState_singleDirection_animationNotFinished() {
		var directionStream = new Subject<Direction>();

		var resultReceived = false;
		setupPlayer(directionStream, Observable.Empty<Unit>(), playerState => {
			resultReceived = true;
		});

		directionStream.OnNext(Direction.Right);

		Assert.That(!resultReceived);
	}
	
	[Test]
	public void testPlayerState_singleDirection_animationFinished() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultReceived = false;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			resultReceived = true;
		});
		
		directionStream.OnNext(Direction.Right);
		Assert.That(!resultReceived);

		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultReceived);
		Assert.That(result, Is.EqualTo(PlayerState.MovingRight));
	}
	
	[Test]
	public void testPlayerState_multipleDirection_animationFinished() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultReceived = false;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			resultReceived = true;
		});
		
		directionStream.OnNext(Direction.Right);
		directionStream.OnNext(Direction.Neutral);
		directionStream.OnNext(Direction.Up);
		directionStream.OnNext(Direction.Left);
		Assert.That(!resultReceived);
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultReceived);
		Assert.That(result, Is.EqualTo(PlayerState.MovingLeft));
	}
	
	[Test]
	public void testPlayerState_MoveRightToNeutral() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultCount = 0;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			++resultCount;
		});
		
		directionStream.OnNext(Direction.Neutral);
		directionStream.OnNext(Direction.Right);
		Assert.That(resultCount, Is.EqualTo(0));
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(1));
		Assert.That(result, Is.EqualTo(PlayerState.MovingRight));

		directionStream.OnNext(Direction.Right);
		directionStream.OnNext(Direction.Neutral);
		Assert.That(resultCount, Is.EqualTo(1));
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(2));
		Assert.That(result, Is.EqualTo(PlayerState.Idle));
	}

	[Test]
	public void testPlayerState_NeutralRightNeutral() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultCount = 0;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			++resultCount;
		});
		
		directionStream.OnNext(Direction.Neutral);
		directionStream.OnNext(Direction.Right);
		directionStream.OnNext(Direction.Neutral);
		Assert.That(resultCount, Is.EqualTo(0));
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(1));
		Assert.That(result, Is.EqualTo(PlayerState.MovingRight));
	}
	
	[Test]
	public void testPlayerState_RightNeutralRight() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultCount = 0;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			++resultCount;
		});
		
		directionStream.OnNext(Direction.Neutral);
		directionStream.OnNext(Direction.Right);
		Assert.That(resultCount, Is.EqualTo(0));

		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(1));
		Assert.That(result, Is.EqualTo(PlayerState.MovingRight));

		directionStream.OnNext(Direction.Neutral);
		directionStream.OnNext(Direction.Right);
		Assert.That(resultCount, Is.EqualTo(1));
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(2));
		Assert.That(result, Is.EqualTo(PlayerState.MovingRight));
	}
	
	[Test]
	public void testPlayerState_directionThenNeutral() {
		
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultReceived = false;
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			resultReceived = true;
		});
		
		directionStream.OnNext(Direction.Right);
		directionStream.OnNext(Direction.Neutral);
		Assert.That(!resultReceived);
		
		animationFinishStream.OnNext(Unit.Default);
        Assert.That(resultReceived);
        Assert.That(result, Is.EqualTo(PlayerState.MovingRight));
    }

	#endregion

	#region back to neutral from moving sideways
	[Test]
	public void testPlayerState_backToNeutralAfterMovingRight() {
		testMoveTransitions(Direction.Right, Direction.Neutral, PlayerState.Idle);
	}	

	[Test]
	public void testPlayerState_backToNeutralAfterMovingLeft() {
		testMoveTransitions(Direction.Left, Direction.Neutral, PlayerState.Idle);
	}
	
	[Test]
	public void testPlayerState_continueMovingRight() {
		testMoveTransitions(Direction.Right, null, PlayerState.MovingRight);
	}	
	
	[Test]
	public void testPlayerState_continueMovingLeft() {
		testMoveTransitions(Direction.Left, null, PlayerState.MovingLeft);
	}

	#endregion

	#region moving sideways to other directions

	private void testMoveTransitions(Direction initial, Direction? after, bool afterDirectionCausesStateChange, PlayerState expectedState) {
		var directionStream = new Subject<Direction>();
		var animationFinishStream = new Subject<Unit>();
		
		var result = PlayerState.Idle;
		var resultCount = 0;
		var expectedResultCount = 0;
		
		setupPlayer(directionStream, animationFinishStream, playerState => {
			result = playerState;
			++resultCount;
		});
		
		directionStream.OnNext(initial);
		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
		
		animationFinishStream.OnNext(Unit.Default);
		++expectedResultCount;
		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
		Assert.That(result, Is.EqualTo(directionsToStates[initial]));
		
		if (after.HasValue) {
			directionStream.OnNext(after.Value);
			Assert.That(resultCount, Is.EqualTo(expectedResultCount));

			if (afterDirectionCausesStateChange) 
			{
				++expectedResultCount;
			}
		}
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
		Assert.That(result, Is.EqualTo(expectedState));
	}

	private void testMoveTransitions(Direction initial, Direction? after, PlayerState expectedState) {
		testMoveTransitions(initial, after, true, expectedState);
	}

	[Test]
	public void testPlayerState_movingLeftToRising() {
		testMoveTransitions(Direction.Left, Direction.Up, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_movingRightToRising() {
		testMoveTransitions(Direction.Right, Direction.Up, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_movingLeftToRight() {
		testMoveTransitions(Direction.Left, Direction.Right, PlayerState.MovingRight);
	}

	[Test]
	public void testPlayerState_movingRightToLeft() {
		testMoveTransitions(Direction.Right, Direction.Left, PlayerState.MovingLeft);
	}

	#endregion

	#region rising
	private void testMoveUp(Direction? afterUp, bool afterDirectionCausesStateChange, PlayerState expectedState) {
		testMoveTransitions(Direction.Up, afterUp, afterDirectionCausesStateChange, expectedState);
	}

	private void testMoveUp(Direction? afterUp, PlayerState expectedState) {
		testMoveUp(afterUp, true, expectedState);
	}

	[Test]
	public void testPlayerState_continueUpIfDirectionUp() {
		testMoveUp(Direction.Up, false, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_continueUpIfNeutral() {
		testMoveUp(Direction.Up, false, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_continueUpIfUnchanged() {
		testMoveUp(null, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_upToDown() {
		testMoveUp(Direction.Down, PlayerState.Falling);
	}

	[Test]
	public void testPlayerState_upToRight() {
		testMoveUp(Direction.Right, PlayerState.MovingRight);
	}

	[Test]
	public void testPlayerState_upToLeft() {
		testMoveUp(Direction.Left, PlayerState.MovingLeft);
	}

	#endregion

	#region falling

//	[Test]
//	public void testPlayerState_falling_ignoreInput([Values(Direction.Right, Direction.Left, Direction.Up, Direction.Down, Direction.Neutral)] Direction input) {
//		testMoveTransitions(Direction.Down, input, PlayerState.Falling);
//	}

	//TODO: make falling tests after figuring out interaction with level (fall when no floor present)

	#endregion
}

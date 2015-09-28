using UnityEngine;
using UniRx;
using NUnit.Framework;
using System;
using System.Collections.Generic;

[TestFixture, Timeout(500)]
public class PlayerImplTest {

	IDictionary<Direction, PlayerState> directionsToStates = new Dictionary<Direction, PlayerState>();

	[TestFixtureSetUp]
	public void init() {
		directionsToStates.Add(Direction.Right, PlayerState.MovingRight);
		directionsToStates.Add(Direction.Left, PlayerState.MovingLeft);
		directionsToStates.Add(Direction.Up, PlayerState.Rising);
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
		player.State.SubscribeOn(Scheduler.Immediate).ObserveOn(Scheduler.Immediate).Subscribe(subscribeAction);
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

	#endregion

	#region back to neutral from moving sideways

//	private void backToNeturalTest(bool right, bool backToNeutral) {
//		var directionStream = new Subject<Direction>();
//		var animationFinishStream = new Subject<Unit>();
//		
//		var result = PlayerState.Idle;
//		var expectedResult = right ? PlayerState.MovingRight : PlayerState.MovingLeft;
//		var resultCount = 0;
//		var expectedResultCount = 0;
//
//		setupPlayer(directionStream, animationFinishStream, playerState => {
//			result = playerState;
//			++resultCount;
//		});
//		
//		directionStream.OnNext(right ? Direction.Right : Direction.Left);
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		
//		animationFinishStream.OnNext(Unit.Default);
//		++expectedResultCount;
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		Assert.That(result, Is.EqualTo(expectedResult));
//
//		if (backToNeutral) {
//			directionStream.OnNext(Direction.Neutral);
//			Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//			++expectedResultCount;
//		}
//		
//		animationFinishStream.OnNext(Unit.Default);
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		Assert.That(result, Is.EqualTo(backToNeutral ? PlayerState.Idle : expectedResult));
//	}

	[Test]
	public void testPlayerState_backToNeutralAfterMovingRight() {
//		backToNeturalTest(true, true);
		testMoveTransitions(Direction.Right, Direction.Neutral, PlayerState.Idle);
	}	

	[Test]
	public void testPlayerState_backToNeutralAfterMovingLeft() {
//		backToNeturalTest(false, true);
		testMoveTransitions(Direction.Left, Direction.Neutral, PlayerState.Idle);
	}
	
	[Test]
	public void testPlayerState_continueMovingRight() {
//		backToNeturalTest(true, false);
		testMoveTransitions(Direction.Right, null, PlayerState.MovingRight);
	}	
	
	[Test]
	public void testPlayerState_continueMovingLeft() {
//		backToNeturalTest(false, false);
		testMoveTransitions(Direction.Left, null, PlayerState.MovingLeft);
	}

	#endregion

	#region moving sideways to other directions

	private void testMoveTransitions(Direction initial, Direction? after, PlayerState expectedState) {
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
			++expectedResultCount;
		}
		
		animationFinishStream.OnNext(Unit.Default);
		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
		Assert.That(result, Is.EqualTo(expectedState));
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

	private void testMoveUp(Direction? afterUp, PlayerState expectedState) {
		testMoveTransitions(Direction.Up, afterUp, expectedState);
//		var directionStream = new Subject<Direction>();
//		var animationFinishStream = new Subject<Unit>();
//		
//		var result = PlayerState.Idle;
//		var resultCount = 0;
//		var expectedResultCount = 0;
//		setupPlayer(directionStream, animationFinishStream, playerState => {
//			result = playerState;
//			++resultCount;
//		});
//		
//		directionStream.OnNext(Direction.Up);
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		
//		animationFinishStream.OnNext(Unit.Default);
//		++expectedResultCount;
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		Assert.That(result, Is.EqualTo(PlayerState.Rising));
//
//		if (afterUp.HasValue) {
//			directionStream.OnNext(afterUp.Value);
//			Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//			++expectedResultCount;
//		}
//		
//		animationFinishStream.OnNext(Unit.Default);
//		Assert.That(resultCount, Is.EqualTo(expectedResultCount));
//		Assert.That(result, Is.EqualTo(expectedState));
	}

	[Test]
	public void testPlayerState_continueUpIfDirectionUp() {
		testMoveUp(Direction.Up, PlayerState.Rising);
	}

	[Test]
	public void testPlayerState_continueUpIfNeutral() {
		testMoveUp(Direction.Up, PlayerState.Rising);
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

	//TODO: make falling tests after figuring out interaction with level (fall when no floor present)
}

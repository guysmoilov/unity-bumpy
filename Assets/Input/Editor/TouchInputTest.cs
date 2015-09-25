using UnityEngine;
using UniRx;
using NUnit.Framework;
using NSubstitute;
using System.Threading;

[TestFixture]
public class TouchInputTest {

	IMyTouch begin;
	IMyTouch move;
	IMyTouch end;

	int dpi;
	float deadZone;

	[SetUp]
	public void SetUp() {
		begin = Substitute.For<IMyTouch>();
		begin.phase = TouchPhase.Began;
		begin.position = Vector2.zero;
		begin.fingerId = 0;

		move = Substitute.For<IMyTouch>();
		move.phase = TouchPhase.Moved;
		move.position = Vector2.zero;
		move.fingerId = 0;

		end = Substitute.For<IMyTouch>();
		end.phase = TouchPhase.Ended;
		end.position = Vector2.zero;
		end.fingerId = 0;

		dpi = 1;
		deadZone = 0.5f;
	}

	private void AssertMove(Vector2[] movePositions, Direction[] expectedDirections, bool withEnd) {
		var touchStream = new Subject<IMyTouch[]>();
		var target = new TouchInputCalculator(touchStream, deadZone, dpi);
		
		int resultCount = 0;
		int expectedResultCount = withEnd ? expectedDirections.Length + 1 : expectedDirections.Length;
		Direction[] result = new Direction[expectedResultCount];
		
		target.ObserveOn(Scheduler.CurrentThread).Subscribe(dir => {
			result[resultCount] = dir;
			++resultCount;
		});
		
		touchStream.OnNext(new IMyTouch[] {begin});

		foreach (var position in movePositions) {
			var newMove = Substitute.For<IMyTouch>();
			newMove.position = position;
			newMove.phase = TouchPhase.Moved;
			newMove.fingerId = 0;

			touchStream.OnNext(new IMyTouch[] {newMove});
		}

		if (withEnd) {
			touchStream.OnNext(new IMyTouch[] {end});
		}
		
		while (resultCount < expectedResultCount) {
			Thread.Sleep(10);
		}

		Assert.That(resultCount, Is.EqualTo(expectedResultCount));

		for (int i = 0; i < expectedDirections.Length; i++) {
			Assert.That(result[i], Is.EqualTo(expectedDirections[i]));
		}
		
		if (withEnd) {
			Assert.That(result[resultCount - 1], Is.EqualTo(Direction.Neutral));
		}
	}

	private void AssertMove(Vector2 movePosition, Direction expectedDirection, bool withEnd) {
		AssertMove(new Vector2[] {movePosition}, new Direction[] {expectedDirection}, withEnd);
	}

	[Test, Timeout(500)]
	public void testRightWithEnd() {
		AssertMove(Vector2.right, Direction.Right, true);
	}
	
	[Test, Timeout(500)]
	public void testLeftWithEnd() {
		AssertMove(Vector2.left, Direction.Left, true);
	}
	
	[Test, Timeout(500)]
	public void testUpWithEnd() {
		AssertMove(Vector2.up, Direction.Up, true);
	}
	
	[Test, Timeout(500)]
	public void testDownWithEnd() {
		AssertMove(Vector2.down, Direction.Down, true);
	}
	
	[Test, Timeout(500)]
	public void testNeutralWithEnd() {
		AssertMove(Vector2.zero, Direction.Neutral, true);
	}

	private void deadZoneTestTemplate(bool below) {

		var smallXVector = new Vector2(1f, 0f) * (below ? 1 : -1);
		var smallYVector = new Vector2(0f, 1f) * (below ? 1 : -1);

		AssertMove((Vector2.right * dpi) - smallXVector, below ? Direction.Neutral : Direction.Right, false);
		AssertMove((Vector2.left * dpi) + smallXVector, below ? Direction.Neutral : Direction.Left, false);
		AssertMove((Vector2.up * dpi) - smallYVector, below ? Direction.Neutral : Direction.Up, false);
		AssertMove((Vector2.down * dpi) + smallYVector, below ? Direction.Neutral : Direction.Down, false);
		
		var diagonalVector = new Vector2(1f,1f).normalized;
		AssertMove(diagonalVector * dpi  - smallXVector, below ? Direction.Neutral : Direction.Up, false);
		AssertMove(diagonalVector * (dpi * (-1))  + smallXVector, below ? Direction.Neutral : Direction.Down, false);
	}

	[Test, Timeout(500)]
	public void testDeadZone_below() {
		deadZone = 1f;
		dpi = 400;

		deadZoneTestTemplate(true);
	}
	
	[Test, Timeout(500)]
	public void testDeadZone_above() {
		deadZone = 0.5f;
		dpi = 300;
		
		deadZoneTestTemplate(false);
	}
	
	[Test, Timeout(500)]
	public void testMovingTouch() {
		var movingTouches = new Vector2[] {
			Vector2.right,
			Vector2.up,
			Vector2.zero,
			Vector2.down,
			Vector2.left
		};

		var expectedDirections = new Direction[] {
			Direction.Right,
			Direction.Up,
			Direction.Neutral,
			Direction.Down,
			Direction.Left
		};

		AssertMove(movingTouches, expectedDirections, true);
	}
}

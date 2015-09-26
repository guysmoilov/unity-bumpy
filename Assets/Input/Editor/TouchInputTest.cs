using UnityEngine;
using UniRx;
using NUnit.Framework;
using NSubstitute;
using System.Threading;
using System;
using System.Linq;

[TestFixture, Timeout(500)]
public class TouchInputTest {

	int dpi;
	float deadZone;
	
	private IMyTouch TouchMock(TouchPhase phase, Vector2 position) {
		var touch = Substitute.For<IMyTouch>();
		touch.phase = phase;
		touch.position = position;
		touch.fingerId = 0;

		return touch;
	}

	[SetUp]
	public void SetUp() {
		dpi = 1;
		deadZone = 0.5f;
	}

	private class AssertData {
		public IMyTouch startTouch;
		public IMyTouch[] moveTouches;
		public Direction[] expectedDirections;
		public IMyTouch endTouch;
	}

	private void AssertMove(Func<AssertData> assertDataGenerator) {
		var touchStream = new Subject<IMyTouch[]>();
		var target = new TouchInputCalculator(touchStream, deadZone, dpi);

		var assertData = assertDataGenerator();

		while (assertData != null) {

			var expectedDirections = assertData.expectedDirections;
			bool withEnd = assertData.endTouch != null;
			
			int resultCount = 0;
			int expectedResultCount = withEnd ? expectedDirections.Length + 1 : expectedDirections.Length;
			Direction[] result = new Direction[expectedResultCount];
			
			var subscription = target.ObserveOn(Scheduler.CurrentThread).Subscribe(dir => {
				result[resultCount] = dir;
				++resultCount;
			});

			touchStream.OnNext(new IMyTouch[] {assertData.startTouch});

			foreach (var touch in assertData.moveTouches) 
			{
				touchStream.OnNext(new IMyTouch[] {touch});
			}

			if (withEnd) {
				touchStream.OnNext(new IMyTouch[] {assertData.endTouch});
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

			subscription.Dispose();

			// Check for more assert data
			assertData = assertDataGenerator();
		}
	}

	private void AssertMove(Vector2 startPosition, Vector2[] movePositions, Direction[] expectedDirections, Vector2? endPosition) {
		var callCount = 0;
		AssertMove(() => {
			if (callCount == 0) {
				++callCount;
				return new AssertData() {
					startTouch = TouchMock(TouchPhase.Began, startPosition),
					moveTouches = (from pos in movePositions select TouchMock(TouchPhase.Moved, pos)).ToArray(),
					expectedDirections = expectedDirections,
					endTouch = endPosition.HasValue ? TouchMock(TouchPhase.Ended, endPosition.Value) : null
				};
			}
			else 
			{
				return null;
			}
		});
	}

	private void AssertMove(Vector2 startPosition, Vector2[] movePositions, Direction[] expectedDirections, bool withEnd) {
		var endPosition = withEnd ? new Vector2?(Vector2.zero) : null;
		AssertMove(startPosition, movePositions, expectedDirections, endPosition);
	}

	private void AssertMove(Vector2[] movePositions, Direction[] expectedDirections, bool withEnd) {
		AssertMove(Vector2.zero, movePositions, expectedDirections, withEnd);
	}

	private void AssertMove(Vector2 movePosition, Direction expectedDirection, bool withEnd) {
		AssertMove(new Vector2[] {movePosition}, new Direction[] {expectedDirection}, withEnd);
	}

	[Test]
	public void testRightWithEnd() {
		AssertMove(Vector2.right, Direction.Right, true);
	}
	
	[Test]
	public void testLeftWithEnd() {
		AssertMove(Vector2.left, Direction.Left, true);
	}
	
	[Test]
	public void testUpWithEnd() {
		AssertMove(Vector2.up, Direction.Up, true);
	}
	
	[Test]
	public void testDownWithEnd() {
		AssertMove(Vector2.down, Direction.Down, true);
	}
	
	[Test]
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
		var smallDiagonalVector = new Vector2(1f, 2f) * (below ? -1 : 1);
		AssertMove(diagonalVector * dpi  + smallDiagonalVector, below ? Direction.Neutral : Direction.Up, false);
		AssertMove(diagonalVector * (dpi * (-1)) - smallDiagonalVector, below ? Direction.Neutral : Direction.Down, false);
	}

	[Test]
	public void testDeadZone_below() {
		deadZone = 1f;
		dpi = 400;

		deadZoneTestTemplate(true);
	}
	
	[Test]
	public void testDeadZone_above() {
		deadZone = 0.5f;
		dpi = 300;
		
		deadZoneTestTemplate(false);
	}
	
	[Test]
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
	
	[Test]
	public void testTouchStartingAtOffset() {
		var startPosition = new Vector2(100, 100);
		var rightPosition = new Vector2(200, 100);
		var downPosition = new Vector2(100,0);
		var movePositions = new Vector2[] { rightPosition, downPosition };
		var expectedDirections = new Direction[] { Direction.Right, Direction.Down };

		AssertMove(startPosition, movePositions, expectedDirections, true);
	}
	
	[Test]
	public void testTouchEndingAtOffset() {
		var rightPosition = new Vector2(200, 0);
		var downPosition = new Vector2(0,-200);
		var movePositions = new Vector2[] { rightPosition, downPosition };
		var expectedDirections = new Direction[] { Direction.Right, Direction.Down };
		var endPosition = new Vector2?(new Vector2(-300, -300));

		AssertMove(Vector2.zero, movePositions, expectedDirections, endPosition);
	}
	
	[Test]
	public void testMultipleTouches() {
		var touchStarts = new IMyTouch[] {
			TouchMock(TouchPhase.Began, Vector2.zero),
			TouchMock(TouchPhase.Began, new Vector2(100, 100))
		};

		var touchMoves = new IMyTouch[][] {
			new IMyTouch[] {
				TouchMock(TouchPhase.Moved, Vector2.left)
			},
			new IMyTouch[] {
				TouchMock(TouchPhase.Moved, new Vector2(100, 200))
			}
		};

		var expectedDirections = new Direction[][] {
			new Direction[] {
				Direction.Left
			},
			new Direction[] {
				Direction.Up
			}
		};

		var endPositions = new IMyTouch[] {
			TouchMock(TouchPhase.Ended, Vector2.left),
			null
		};

		var callCount = 0;
		AssertMove(() => {

			if (callCount >= touchStarts.Length) 
			{
				return null;
			}

			var assertData = new AssertData() {
				startTouch = touchStarts[callCount],
				moveTouches = touchMoves[callCount],
				expectedDirections = expectedDirections[callCount],
				endTouch = endPositions[callCount]
			};

			++callCount;
			return assertData;
		});
	}
	
	[Test]
	public void testStationaryTouch() {
		var callCount = 0;
		AssertMove(() => {

			if (callCount != 0) 
			{
				return null;
			}

			++callCount;
			return new AssertData() {
				startTouch = TouchMock(TouchPhase.Began, Vector2.zero),
				moveTouches = new IMyTouch[] {TouchMock(TouchPhase.Stationary, Vector2.up)},
				expectedDirections = new Direction[] {Direction.Up},
				endTouch = null
			};
		});
	}
	
	[Test]
	public void testCanceledTouch() {
		var callCount = 0;
		AssertMove(() => {
			
			if (callCount != 0) 
			{
				return null;
			}
			
			++callCount;
			return new AssertData() {
				startTouch = TouchMock(TouchPhase.Began, Vector2.zero),
				moveTouches = new IMyTouch[] {TouchMock(TouchPhase.Moved, Vector2.up)},
				expectedDirections = new Direction[] {Direction.Up},
				endTouch = TouchMock(TouchPhase.Canceled, Vector2.up)
			};
		});
	}
}

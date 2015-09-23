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
	}

	[Test, Timeout(500)]
	public void testRightWithEnd() {

		var touchStream = new Subject<IMyTouch[]>();
		var target = new TouchInputCalculator(touchStream);

		Direction result = Direction.Neutral;
		target.ObserveOn(Scheduler.CurrentThread).Subscribe(dir => result = dir);

		move.position = Vector2.right;

		touchStream.OnNext(new IMyTouch[] {begin});
		touchStream.OnNext(new IMyTouch[] {move});
		touchStream.OnNext(new IMyTouch[] {end});

		while (result == Direction.Neutral) {
			Thread.Sleep(10);
		}

		Assert.That(result, Is.EqualTo(Direction.Right));
	}
}

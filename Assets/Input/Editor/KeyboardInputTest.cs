using UnityEngine;
using UniRx;
using NUnit.Framework;
using NSubstitute;
using System.Threading;

[TestFixture, Timeout(500)]
public class KeyboardInputTest
{

	private void AssertVectors (Vector2[] axesList, Direction[] expectedDirections)
	{
		var axesStream = new Subject<Vector2> ();
		var target = new KeyboardInputCalculator (axesStream);

		var resultsCount = 0;
		var results = new Direction[expectedDirections.Length];
		target.ObserveOn (Scheduler.CurrentThread).Subscribe (dir => {
			results [resultsCount] = dir;
			++resultsCount;
		});

		foreach (var axes in axesList) {
			axesStream.OnNext (axes);
		}

		while (resultsCount < expectedDirections.Length) {
			Thread.Sleep (10);
		}

		for (int i = 0; i < results.Length; i++) {
			Assert.That (results [i], Is.EqualTo (expectedDirections [i]));
		}
	}

	private void AssertVector (Vector2 axes, Direction expectedDirection)
	{
		AssertVectors (new Vector2[] {axes}, new Direction[] {expectedDirection});
	}

	[Test]
	public void testRight ()
	{
		AssertVector (Vector2.right, Direction.Right);
	}
	
	[Test]
	public void testLeft ()
	{
		AssertVector (Vector2.left, Direction.Left);
	}
	
	[Test]
	public void testUp ()
	{
		AssertVector (Vector2.up, Direction.Up);
	}
	
	[Test]
	public void testDown ()
	{
		AssertVector (Vector2.down, Direction.Down);
	}
	
	[Test]
	public void testDiagonal ()
	{
		var diagonal = new Vector2 (0.7f, -0.5f);
		AssertVector (diagonal, Direction.Right);

		diagonal = new Vector2 (0.3f, 0.5f);
		AssertVector (diagonal, Direction.Up);

		diagonal = new Vector2 (-0.8f, 0.5f);
		AssertVector (diagonal, Direction.Left);

		diagonal = new Vector2 (-0.1f, -0.5f);
		AssertVector (diagonal, Direction.Down);
	}
	
	[Test]
	public void testNeutral() {
		AssertVector(Vector2.zero, Direction.Neutral);
	}
	
	[Test]
	public void testMultipleValues ()
	{
		AssertVectors (
			new Vector2[] {
					Vector2.left,
					Vector2.down,
					Vector2.zero,
					Vector2.up,
					Vector2.right
				},
			new  Direction[] {
					Direction.Left,
					Direction.Down,
					Direction.Neutral,
					Direction.Up,
					Direction.Right
				});
	}
}

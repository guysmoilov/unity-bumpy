using UnityEngine;
using UniRx;
using NUnit.Framework;

[TestFixture]
public class PlayerImplTest {
	[SetUp]
	public void setup() {
	}

	[Test]
	public void testtest() {
	}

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

}

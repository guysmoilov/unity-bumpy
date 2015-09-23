using UnityEngine;
using UniRx;
using System.Collections;

public class PlayerPresenter : PresenterBase {

	public IPlayer Player {
		get;
		private set;
	}

	protected override IPresenter[] Children
	{
		get
		{
			return EmptyChildren;
		}
	}

	protected override void BeforeInitialize()
	{
		Player = new PlayerImpl();
	}

	protected override void Initialize()
	{
		Player.State.Subscribe(s => Debug.Log(string.Format("Player state changed to: {0}", s)));
	}
}

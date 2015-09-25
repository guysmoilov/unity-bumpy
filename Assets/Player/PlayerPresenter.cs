using UnityEngine;
using UniRx;
using System.Collections;

public class PlayerPresenter : PresenterBase {

    private Subject<string> finishedAnimations;
    public IObservable<string> FinishedAnimations { get; private set; }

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
        finishedAnimations = new Subject<string>();
        FinishedAnimations = finishedAnimations;
	}

	protected override void Initialize()
	{
		Player.State.Subscribe(s => Debug.Log(string.Format("Player state changed to: {0}", s)));
        FinishedAnimations.Subscribe(animationName => Debug.Log(string.Format("Animation {0} finished", animationName)));
	}

    public void OnAnimationFinish(string animationName)
    {
        finishedAnimations.OnNext(animationName);
    }
}

using UnityEngine;
using UniRx;
using System.Collections;

public class PlayerPresenter : PresenterBase<IInputProvider> {

    private Subject<string> finishedAnimations;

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

	protected override void BeforeInitialize(IInputProvider inputProvider)
	{
	}

	protected override void Initialize(IInputProvider inputProvider)
	{
		finishedAnimations = new Subject<string>();

		Player = new PlayerImpl();
		Player.DirectionStream.Value = inputProvider.DirectionStream;
		Player.AnimationFinishStream.Value = finishedAnimations.Select(s => Unit.Default);

		Player.State.Subscribe(s => Debug.Log(string.Format("Player state changed to: {0}", s)));
        finishedAnimations.Subscribe(animationName => Debug.Log(string.Format("Animation {0} finished", animationName)));
	}

    public void OnAnimationFinish(string animationName)
    {
        finishedAnimations.OnNext(animationName);
    }
}

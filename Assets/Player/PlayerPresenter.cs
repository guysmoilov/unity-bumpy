using UnityEngine;
using UniRx;
using System.Collections;
using System.Collections.Generic;

public class PlayerPresenter : PresenterBase<IInputProvider> {

    private Subject<string> finishedAnimations;
	private Animator playerAnimator;

	private static readonly IDictionary<PlayerState, string> playerStatesToAnimationFlags;
	private static readonly string[] animationBoolFlags = new string[] {
		"BounceLeft",
		"BounceRight"
	};

	static PlayerPresenter() {
		playerStatesToAnimationFlags = new Dictionary<PlayerState, string>();

		playerStatesToAnimationFlags.Add(PlayerState.MovingLeft, animationBoolFlags[0]);
		playerStatesToAnimationFlags.Add(PlayerState.MovingRight, animationBoolFlags[1]);
	}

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
		playerAnimator = GetComponent<Animator>();
	}

	protected override void Initialize(IInputProvider inputProvider)
	{
		finishedAnimations = new Subject<string>();

		Player = new PlayerImpl();
		Player.DirectionStream.Value = inputProvider.DirectionStream;
		Player.AnimationFinishStream.Value = finishedAnimations.Select(s => Unit.Default);

		Player.State.Subscribe(state => {

			foreach (var flag in animationBoolFlags) 
			{
				playerAnimator.SetBool(flag, false);
			}

			string flagToSet = null;
			if (playerStatesToAnimationFlags.TryGetValue(state, out flagToSet)) 
			{
				playerAnimator.SetBool(flagToSet, true);
			}
		});
	}

    public void OnAnimationFinish(string animationName)
    {
		Debug.Log(string.Format("animation finished: {0}", animationName));
        finishedAnimations.OnNext(animationName);
    }
}

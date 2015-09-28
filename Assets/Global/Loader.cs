using UniRx;

public class Loader : PresenterBase {

	public InputLoader inputLoader;
	public PlayerPresenter playerPresenter;

	protected override IPresenter[] Children
	{
		get
		{
			return new IPresenter[] {
				inputLoader, playerPresenter
			};
		}
	}

	protected override void BeforeInitialize()
	{
		playerPresenter.PropagateArgument(inputLoader);
	}

	protected override void Initialize()
	{
	}
}

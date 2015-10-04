using UnityEngine;
using System.Collections;

public class SimplePlayer : MonoBehaviour {

	private Animator playerAnimator;
	private float onGoingMove = 0f;
	private bool isOnGoingMove = false;
	private bool applyMovement = true;

	void Awake() {
		playerAnimator = GetComponentInChildren<Animator>();
	}

	// Use this for initialization
	void Start () {
		BounceRightBehaviour bounceRight = playerAnimator.GetBehaviour<BounceRightBehaviour>();
		bounceRight.onAnimationFinishListeners.Add(() => {
			if (applyMovement) 
			{
				transform.Translate(Vector3.right, transform);
			}
			else 
			{
				applyMovement = true;
			}
		});

		bounceRight.onAnimationStartListeners.Add(() => {
			onGoingMove = Input.GetAxis("Horizontal");
			isOnGoingMove = onGoingMove != 0;
		});

		BounceLeftBehaviour bounceLeft = playerAnimator.GetBehaviour<BounceLeftBehaviour>();
		bounceLeft.onAnimationFinishListeners.Add(() => {
			if (applyMovement) 
			{
				transform.Translate(Vector3.left, transform);
			}
			else 
			{
				applyMovement = true;
			}
		});
		
		bounceLeft.onAnimationStartListeners.Add(() => {
			onGoingMove = Input.GetAxis("Horizontal");
			isOnGoingMove = onGoingMove != 0;
		});
	}
	
	// Update is called once per frame
	void Update () {
		float horiz = Input.GetAxis("Horizontal");

		if (horiz > 0) {
			playerAnimator.SetTrigger ("BounceRightTrigger");

			if (onGoingMove < 0) 
			{
				playerAnimator.ResetTrigger("BounceLeftTrigger");
				onGoingMove = 0;
				isOnGoingMove = false;
			}
		}
		else if (horiz < 0){
			playerAnimator.SetTrigger ("BounceLeftTrigger");

			if (onGoingMove > 0) 
			{
				playerAnimator.ResetTrigger("BounceRightTrigger");
				onGoingMove = 0;
				isOnGoingMove = false;
			}
		}
		else {
			if (isOnGoingMove) 
			{
				playerAnimator.ResetTrigger("BounceLeftTrigger");
				playerAnimator.ResetTrigger("BounceRightTrigger");
				onGoingMove = 0;
				isOnGoingMove = false;
			}
		}
	}

	public void OnHit(Collider2D other) {
		Debug.Log("hit");
		playerAnimator.SetTrigger("HitWall");
		applyMovement = false;
	}
}

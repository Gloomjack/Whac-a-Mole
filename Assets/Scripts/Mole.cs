using System.Collections;
using UnityEngine;

public class Mole : MonoBehaviour
{
    private Animator animator;
    public GameObject beatenMole;
    public int id;
    public GameController gameController;
    private bool isHit = false;

    private void Awake()
    {
        gameController = FindFirstObjectByType<GameController>();
        animator = GetComponent<Animator>();
    }

    public void Appear()
    {
        animator.SetTrigger("Appear");
        StartCoroutine(AutoDisappear());
    }

    public void Disappear()
    {
        animator.SetTrigger("Disappear");
    }

    private IEnumerator AutoDisappear()
    {
        yield return new WaitForSeconds(2f);
        Disappear();
        yield return new WaitForSeconds(0.833f);
        gameController.holes[id].mole=null;
        gameController.holes[id].isAppear=false;
        Destroy(gameObject);
    }

    public void OnMouseDown()
    {
        if (isHit)
            return;

        isHit = true;

        Instantiate(beatenMole, transform.position, Quaternion.identity);

        Destroy(gameObject);
        Debug.Log("OnMouseDown");
    }
}
using System.Collections;
using TMPro;
using UnityEngine;

public class Mole : MonoBehaviour
{
    private Animator animator;
    public GameObject beatenMole;
    public int id;
    public GameController gameController;
    private bool isHit = false;
    public TextMeshProUGUI scoreText;
    public static int score = 0;

    private void Awake()
    {
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        gameController = FindFirstObjectByType<GameController>();
        animator = GetComponent<Animator>();
    }

    public void Appear()
    {
        Debug.Log("地鼠开始计时：" + id);
        animator.SetTrigger("Appear");
        StartCoroutine(AutoDisappear());
    }

    public void Disappear()
    {
        animator.SetTrigger("Disappear");
    }

    private IEnumerator AutoDisappear()
    {
        yield return new WaitForSeconds(1.75f);
        var state = animator.GetCurrentAnimatorStateInfo(0);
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
        score++;
        scoreText.text = "Score:"+score;
        GameObject beaten = Instantiate(beatenMole, transform.position, Quaternion.identity);

        BeatenMole beatenScript = beaten.GetComponent<BeatenMole>();
        beatenScript.gameController = gameController;
        beatenScript.id = id;
        Destroy(gameObject);
    }
}
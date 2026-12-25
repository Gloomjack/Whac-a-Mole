using UnityEngine;

public class BeatenMole : MonoBehaviour
{
    public GameController gameController;
    public int id;

    private void Start()
    {
        Destroy(gameObject, 1f);
        Invoke(nameof(ReleaseHole), 1f);
    }

    private void ReleaseHole()
    {
        gameController.holes[id].mole = null;
        gameController.holes[id].isAppear = false;
    }
}
using UnityEngine;

public class GameController:MonoBehaviour
{
    [System.Serializable]
    public struct Hole
    {
        public bool isAppear;
        public int holeX;
        public int holeY;
        public GameObject mole;
    }

    public float appearFrequencey = 0.5f;
    private bool canIncreaseMole = true;

    public Timer timer;

    //Array not initialized yet.
    public Hole[] holes;

    private float intervalPosX=2,intervalPosY=2;
    public GameObject holeObj;
    public GameObject moleObj;

    void Start()
    {
        InitMap();
        MoleAppearFrequency(appearFrequencey);

        //InvokeRepeating("MoleAppear", 0f, 0.5f);

        timer.CountDown(true);
    }

    private void Update()
    {
        CleanHoleState();
        if (timer.time < 15 && canIncreaseMole == true)
        {
            appearFrequencey -= 0.25f;
            MoleAppearFrequency(appearFrequencey);
            canIncreaseMole=false;
        }
        if (timer.time < 0)
        {
            GameOver();
        }
    }


    private void InitMap()
    {
        Vector2 originalPos=new Vector2(-2,-2);

        //Initialize the array.
        holes=new Hole[9];

        for(int i=0; i<3; i++)
        {
            for(int j=0; j<3; j++)
            {
                holes[i * 3 + j] = new Hole();
                holes[i * 3 + j].holeX = (int)(originalPos.x + j * intervalPosX);
                holes[i*3+j].holeY= (int)(originalPos.y + i * intervalPosY);
                holes[i * 3 + j].isAppear = false;

                //Instantiate(Object, Position, Rotation)
                Instantiate(holeObj, new Vector3(holes[i * 3 + j].holeX, holes[i * 3 + j].holeY, 0), Quaternion.identity/*default rotation*/);
            }
        }
    }

    private void MoleAppear()
    {
        int id = UnityEngine.Random.Range(0, 9);
        int count = 0;

        while (holes[id].isAppear == true && count < 9)
        {
            id = UnityEngine.Random.Range(0, 9);
            count++;
        }

        if (holes[id].isAppear == true)
        {
            return;
        }

        holes[id].mole = Instantiate(moleObj,new Vector3(holes[id].holeX, holes[id].holeY, 0),Quaternion.identity);
        holes[id].isAppear = true;
        Mole mole = holes[id].mole.GetComponent<Mole>();
        mole.id = id;
        mole.Appear();
    }

    private void CleanHoleState()
    {
        for(int i = 0; i < 3; i++)
        {
            for(int j=0; j < 3; j++)
            {
                if (holes[i * 3 + j].mole == null)
                {
                    holes[i*3+j].isAppear=false;
                }
            }
        }
    }

    public void GameOver()
    {
        timer.CountDown(false);
        CancelInvoke();
    }

    private void MoleAppearFrequency(float appearFrequency)
    {
        CancelInvoke();
        InvokeRepeating("MoleAppear",0,appearFrequency);
    }
}

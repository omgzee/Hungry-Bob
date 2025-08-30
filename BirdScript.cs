using Unity.Jobs;
using UnityEngine;

public class BirdScript : MonoBehaviour

{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdisAlive = true;
    public AudioSource flap;
    public AudioSource crash;

    private Vector3 orignalScale;
    private int wormsEaten = 0;
    private int maxWorms = 10;
    private float growthFactor = 0.1f;
    public AudioSource swallowSound;
    public AudioSource fail;

    void Start()
    {
        orignalScale = transform.localScale;
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space)|| Input.GetMouseButtonDown(0) && birdisAlive))
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
            flap.Play();
        }


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        crash.Play();
        fail.Play();
        birdisAlive = false;
        GetComponent<Collider2D>().enabled = false;

    }

    public void EatWorm()
    {
        if (wormsEaten < maxWorms)
        {
            wormsEaten++;
            transform.localScale += new Vector3(growthFactor, growthFactor, 0);
            
        }
        swallowSound.Play();
        logic.addScore(5);
    }
}

using UnityEngine;

public class Obstacle : AbstractEntity
{
    public Sprite[] forestSprites;
    public Sprite[] urbanSprites;
    public Sprite[] seasideSprites;
    public Sprite[] waterSprites;
    public Sprite[] graveyardSprites;
    public override void Attack()
    {
        throw new System.NotImplementedException();
    }

    protected override void FixedUpdate()
    {
        // This overrrides fixed update, which makes it impossible for obstacle to move
    }

    protected override void Start()
    {
        base.Start();
        // add your code here   
        switch (WaveManager.Instance.CurrentEnvironment)
        {
            case WaveSpawner.Environment.CherryBlossom:
                gameObject.GetComponent<SpriteRenderer>().sprite = forestSprites[Random.Range(0, forestSprites.Length)];
                break;
            case WaveSpawner.Environment.Urban:
                gameObject.GetComponent<SpriteRenderer>().sprite = urbanSprites[Random.Range(0, urbanSprites.Length)];
                break;
            case WaveSpawner.Environment.Seaside:
                gameObject.GetComponent<SpriteRenderer>().sprite = seasideSprites[Random.Range(0, seasideSprites.Length)];
                break;
            case WaveSpawner.Environment.water:
                gameObject.GetComponent<SpriteRenderer>().sprite = waterSprites[Random.Range(0, waterSprites.Length)];
                break;
            case WaveSpawner.Environment.graveyard:
                gameObject.GetComponent<SpriteRenderer>().sprite = graveyardSprites[Random.Range(0, graveyardSprites.Length)];
                break;
            default:
                Debug.LogError("Obstacle: No environment set for obstacle");
                break;
        }


    }
}

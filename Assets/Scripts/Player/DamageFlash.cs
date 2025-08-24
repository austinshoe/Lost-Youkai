using System.Collections;
using UnityEngine;

public class DamageFlash : MonoBehaviour
{
    [SerializeField] Material flashMat;
    [SerializeField] float duration;

    private SpriteRenderer rend;
    private Material defaultMat;

    void Start()
    {
        rend = GetComponent<SpriteRenderer>();

        defaultMat = rend.material;
    }

    public void BeginFlash()//starts coroutine
    {
        StartCoroutine(flash());
    }

    IEnumerator flash()//changes material to damage flash material and then waits for a duration to change it back
    {
        rend.material = flashMat;

        yield return new WaitForSeconds(duration);

        rend.material = defaultMat;
    }

    public void ForceEndFlash()
    {
        rend.material = defaultMat;
    }
}

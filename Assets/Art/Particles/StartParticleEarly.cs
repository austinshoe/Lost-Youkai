using UnityEngine;

public class StartParticleEarly : MonoBehaviour
{
    ParticleSystem ps;
    [SerializeField] float time;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ps = GetComponent<ParticleSystem>();

        ps.Simulate(time);
        ps.Play();
    }
}

using UnityEngine;

public class PlayEffect : MonoBehaviour
{
    public ParticleSystem ps;

    public void Trigger()
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.Play();
    }

    public void Burst(int amount)
    {
        ps.Emit(amount);
    }

}

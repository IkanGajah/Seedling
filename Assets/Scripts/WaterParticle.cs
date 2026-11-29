using System.Collections;
using UnityEngine;

public class WaterParticle : MonoBehaviour
{
    [SerializeField] private ParticleSystem targetParticle;
    [SerializeField] private Seedling seedling;

    private void Start()
    {
        seedling.OnParticleToggle += Seedling_OnParticleToggle;
        targetParticle.Stop();
    }

    private void Seedling_OnParticleToggle(object sender, System.EventArgs e)
    {
        StartCoroutine(ToggleParticle());
    }

    public IEnumerator ToggleParticle()
    {
        targetParticle.Play();
        yield return new WaitForSeconds(1f);
        targetParticle.Stop();
    }
 }
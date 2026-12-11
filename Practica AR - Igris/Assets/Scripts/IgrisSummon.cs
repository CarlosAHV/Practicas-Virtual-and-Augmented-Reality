
using System.Collections;
using UnityEngine;

public class IgrisSummon : MonoBehaviour
{
    [Header("Modelo de Igris")]
    public GameObject igrisModel;

    [Header("Efectos de particulas")]
    public ParticleSystem shadowSummon;
    public ParticleSystem shadowAura;
    public ParticleSystem shadowSmoke;
    public ParticleSystem swordAura;

    [Header("Configuracion de invocacion")]
    public float summonDelay = 0.5f;
    public float riseDuration = 1f;
    public float riseDistance = 0.08f;

    private Vector3 originalPosition;
    private Coroutine summonCoroutine;
    private bool isSummoned;

    private void Awake()
    {
        originalPosition = igrisModel.transform.localPosition;
        HideIgris();
    }

    public void SummonIgris()
    {
        if (isSummoned)
            return;

        isSummoned = true;
        summonCoroutine = StartCoroutine(SummonSequence());
    }

    private IEnumerator SummonSequence()
    {
        igrisModel.SetActive(false);

        shadowSummon.Play();

        yield return new WaitForSeconds(summonDelay);

        Vector3 startPosition =
            originalPosition - Vector3.up * riseDistance;

        igrisModel.transform.localPosition = startPosition;
        igrisModel.SetActive(true);

        float elapsed = 0f;

        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / riseDuration
            );

            progress = Mathf.SmoothStep(0f, 1f, progress);

            igrisModel.transform.localPosition =
                Vector3.Lerp(
                    startPosition,
                    originalPosition,
                    progress
                );

            yield return null;
        }

        igrisModel.transform.localPosition = originalPosition;

        shadowAura.Play();
        shadowSmoke.Play();
        swordAura.Play();

        summonCoroutine = null;
    }

    public void HideIgris()
    {
        if (summonCoroutine != null)
        {
            StopCoroutine(summonCoroutine);
            summonCoroutine = null;
        }

        isSummoned = false;

        shadowSummon.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        shadowAura.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        shadowSmoke.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        swordAura.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        igrisModel.transform.localPosition = originalPosition;
        igrisModel.SetActive(false);
    }
}

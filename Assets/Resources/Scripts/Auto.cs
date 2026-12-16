using UnityEngine;
using System.Collections;

public class Auto : MonoBehaviour
{
    public GameObject[] BloqueColores;
    public bool flag;
    private Coroutine miCoroutina;

    private IEnumerator HiloAutomatico()
    {
        if (flag == false)
        {
            CambiarRojo();
            yield return new WaitForSeconds(3);
            CambiarAmarillo();
            yield return new WaitForSeconds(3);
            CambiarVerde();
            yield return new WaitForSeconds(3);
            flag = false;
            RotarAutomatico();
        }
    }

    public void RotarAutomatico()
    {
       if (flag == false)
       {
          miCoroutina = StartCoroutine(HiloAutomatico());
       }
       flag = true;
    }

    public void DetenerCoroutinas()
    {
        StopAllCoroutines();
    }

    public void CambiarRojo()
    {
        BloqueColores[0].SetActive(true);
        BloqueColores[1].SetActive(false);
        BloqueColores[2].SetActive(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void CambiarAmarillo()
    {
        BloqueColores[0].SetActive(false);
        BloqueColores[1].SetActive(true);
        BloqueColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        BloqueColores[0].SetActive(false);
        BloqueColores[1].SetActive(false);
        BloqueColores[2].SetActive(true);
    }
}

using UnityEngine;
using System.Collections;
public class hitflash : MonoBehaviour
{
    public Material mat;

    public void Flash()
    {
        StartCoroutine(DoFlash());
    }

    IEnumerator DoFlash()
    {
        Debug.Log("Flash!");
        mat.SetFloat("_amount", 1);
        yield return new WaitForSeconds(1f);
        mat.SetFloat("_amount", 0);
    }
}

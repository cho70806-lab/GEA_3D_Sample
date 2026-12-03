using System.Collections;
using UnityEngine;


public class WaveTimer : MonoBehaviour
{
    public float waveTime = 2f;

    private void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        for (int wave = 1; wave <= 3; wave++)
        {
            Debug.Log("웨이브" + wave + "시작");
            yield return new WaitForSeconds(waveTime);
        }
        Debug.Log("모든 웨이브 끝");
    }
}

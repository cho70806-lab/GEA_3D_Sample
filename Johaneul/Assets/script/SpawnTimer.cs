using UnityEngine;

public class SpawnTimer : MonoBehaviour
{
    public float interval = 2f;
    float timer = 0f;
    int count = 0;

    private void Update()
    {
        timer += Time.deltaTime;

       if (timer >= interval)
        {
            timer -= interval;
            count++;
            Debug.Log("스폰" + count);
        }
    }
}

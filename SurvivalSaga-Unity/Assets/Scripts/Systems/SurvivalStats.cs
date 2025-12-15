using UnityEngine;

public class SurvivalStats : MonoBehaviour
{
    public float health = 100f;
    public float hunger = 100f;
    public float stamina = 100f;

    void Update()
    {
        hunger -= Time.deltaTime * 0.2f;
        stamina = Mathf.Clamp(stamina + Time.deltaTime * 4f, 0, 100);

        if (hunger <= 0)
            health -= Time.deltaTime;
    }
}

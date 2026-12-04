using UnityEngine;

public class Ore_Stats : MonoBehaviour
{
    private void Start() 
    {
        EventBus.Subscribe<OreDestroyedEvent>(OnOreDestroy);
    }

    private void OnOreDestroy(OreDestroyedEvent ore)
    {
        
    }

}
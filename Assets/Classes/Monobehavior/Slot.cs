using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour
{
    public int gridX;
    public int gridY;
    public bool hasGear=false;
    public GameObject currentGear = null;
    

    public void SetGear(GameObject gear)
    {
        currentGear = gear;
        hasGear = gear != null;

        if (currentGear != null && currentGear.CompareTag("MainGear"))
        {
            
        }
        else
        {
            
            

        }
    }

    public void RemoveGear()
    {
        
        currentGear = null;
        hasGear = false;
        
    }
    public void ResetSlot()
    {
        
        Destroy(currentGear);
        currentGear = null;
        hasGear= false;
    }



    
}

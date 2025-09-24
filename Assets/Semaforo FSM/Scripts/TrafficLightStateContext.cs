using UnityEngine;

public class TrafficLightStateContext : MonoBehaviour
{
    public Renderer renderer;
    private GreenState greenState = new GreenState();
    private OrangeState orangeState = new OrangeState();
    private RedState redState = new RedState();
 

    void Start()
    {
        renderer = GetComponent<Renderer>();
        LightRed();
    }

   
    private void LightGreen()
    {
        redState.Exit();
        greenState.Entry(this);
        Invoke("LightOrange", 5f);
    }
    private void LightOrange()
    {
        greenState.Exit();
        orangeState.Entry(this);
        Invoke("LightRed", 2f);
    }
    private void LightRed()
    {
        orangeState.Exit();
        redState.Entry(this);
        Invoke("LightGreen", 5f);
       
    }


}

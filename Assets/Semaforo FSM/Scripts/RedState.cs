using UnityEngine;

public class RedState : TrafficLightStateBase
{

    public override void Entry(TrafficLightStateContext context)
    {
        context.renderer.material.color = Color.red;
    }

    public override void Exit( )
    {
        Debug.Log("Termino la fase Roja");

    }
}

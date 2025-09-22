using UnityEngine;

public class GreenState : TrafficLightStateBase
{

    public override void Entry(TrafficLightStateContext context)
    {
        context.renderer.material.color = Color.green;
    }

    public override void Exit()
    {
        Debug.Log("Termino la fase Verde");

    }
}

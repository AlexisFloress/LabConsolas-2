using UnityEngine;

public class OrangeState : TrafficLightStateBase
{

    public override void Entry(TrafficLightStateContext context)
    {
        context.renderer.material.color = Color.orange;
    }

    public override void Exit()
    {
        Debug.Log("Termino la fase Naranja");

    }
}

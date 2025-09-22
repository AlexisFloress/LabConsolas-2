using UnityEngine;

public abstract class TrafficLightStateBase
{
    public abstract void Entry(TrafficLightStateContext context);
    public abstract void Exit();
     
}

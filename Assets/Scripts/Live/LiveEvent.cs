
using System;

public delegate void EventActions(string userName);
public enum LiveEventType
{
    Danmaku,
    Gift,
    Like,
    Enter,
    Guard
}
[Serializable]
public class LiveEvent
{
    public LiveEvent(int time,EventActions eventActions, LiveEventType type)
    {
        this.time = time;
        this.eventActions = eventActions;
        this.type = type;
    }
    public LiveEvent()
    {
    }
    public int time = 1;
    public EventActions eventActions;
    public LiveEventType type;
}

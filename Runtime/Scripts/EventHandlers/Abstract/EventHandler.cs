using UnityEngine;
using UnityEngine.Events;

namespace DAW2UNITY
{
    public abstract class EventHandler<InputDataType, ProjectionType, OutputDataType> 
        : MonoBehaviour where ProjectionType : IEventDataProjection where OutputDataType : class, IEventDataProjection
    {
        [Header("To")]
        [SerializeField] protected UnityEvent<OutputDataType> _callback;

        protected virtual void EventSourceCallback(InputDataType eventData)
        {
            ProjectionType eventDataProjected = ProjectEventData(eventData);
            if (eventDataProjected.isValid)
            {
                OutputDataType eventDataCasted = eventDataProjected as OutputDataType;
                if (eventDataCasted != null)
                    _callback.Invoke(eventDataCasted);
            }
        }

        protected virtual void OnEnable()
        {
            SubscribeToEventSource();
        }

        protected virtual void OnDisable()
        {
            UnsubscribeFromEventSource();
        }

        protected abstract ProjectionType ProjectEventData(InputDataType eventData);
        protected abstract void SubscribeToEventSource();
        protected abstract void UnsubscribeFromEventSource();
    }
}

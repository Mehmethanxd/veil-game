using System;
using UnityEngine;

namespace Veil.Core
{
    /// <summary>
    /// ScriptableObject event channel carrying a Warden identifier string. Used to
    /// broadcast Warden lifecycle events (spawned, staggered, defeated, …) without
    /// direct references. Listeners filter on the id as needed. Locked contract.
    /// </summary>
    [CreateAssetMenu(fileName = "WardenEventChannel", menuName = "Veil/Events/Warden Event Channel")]
    public class WardenEventChannelSO : ScriptableObject
    {
        /// <summary>Fired with the warden id when <see cref="RaiseEvent"/> is called.</summary>
        public event Action<string> OnEventRaised;

        public void RaiseEvent(string wardenId)
        {
            OnEventRaised?.Invoke(wardenId);
        }
    }
}

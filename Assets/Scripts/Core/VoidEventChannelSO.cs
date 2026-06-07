using System;
using UnityEngine;

namespace Veil.Core
{
    /// <summary>
    /// ScriptableObject event channel carrying no payload. Create asset instances via
    /// the Asset menu and wire listeners/raisers in the inspector or by code. Decouples
    /// systems that have no direct reference to one another. Locked contract.
    /// </summary>
    [CreateAssetMenu(fileName = "VoidEventChannel", menuName = "Veil/Events/Void Event Channel")]
    public class VoidEventChannelSO : ScriptableObject
    {
        /// <summary>Fired when <see cref="RaiseEvent"/> is called.</summary>
        public event Action OnEventRaised;

        public void RaiseEvent()
        {
            OnEventRaised?.Invoke();
        }
    }
}

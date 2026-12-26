using UnityEngine;
using VContainer;

namespace ZE.FeaturedScopes
{
    public abstract class ScopeConfigurationComponent : MonoBehaviour
    {
        public abstract void OnConfigure(IContainerBuilder builder);

    }
}

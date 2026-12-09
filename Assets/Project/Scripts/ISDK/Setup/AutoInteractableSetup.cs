// Copyright (c) Meta Platforms, Inc. and affiliates.

using UnityEngine;

namespace Oculus.Interaction.ComprehensiveSample
{
    /// <summary>
    /// Validates that the interactables of a prefab sit under a PhysicsGrabbable.
    /// Up to Interaction SDK v78 this component also injected that PhysicsGrabbable into every
    /// child HandGrabInteractable; from ISDK v209 the interactable resolves its own Grabbable,
    /// so the injection is no longer needed and the component only guards the prefab setup.
    /// </summary>
    public class AutoInteractableSetup : MonoBehaviour
    {
        void Awake()
        {
            if (GetComponentInParent() == null)
            {
                Debug.LogWarning($"{nameof(AutoInteractableSetup)} expects to be a child of a {nameof(PhysicsGrabbable)}");
            }
        }

        private PhysicsGrabbable GetComponentInParent()
        {
            for (var t = transform.parent; t; t = t.parent)
            {
                if (t.TryGetComponent<PhysicsGrabbable>(out var result))
                {
                    return result;
                }
            }
            return null;
        }
    }
}

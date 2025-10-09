using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HyperCasualStarterKit
{
    public class RagdollActivator : MonoBehaviour
    {
        private Transform ragdollObject;
        private List<Rigidbody> bones = new List<Rigidbody>();
        void Awake()
        {
            ragdollObject = transform.GetChild(0);
            foreach (Rigidbody r in ragdollObject.GetComponentsInChildren<Rigidbody>())
            {
                bones.Add(r);
                r.useGravity = false;
                r.isKinematic = true;
            }
        }
        public void ActivateRagdoll()
        {
            foreach (Rigidbody r in bones)
            {
                r.useGravity = true;
                r.isKinematic = false;
            }
        }
    }
}

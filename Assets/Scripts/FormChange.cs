using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace HyperCasualStarterKit
{

    public class FormChange : MonoBehaviour
    {
        public enum FormType
        {
            Steam,
            Water,
            Ice
        }
        public FormType currentForm = FormType.Water;
        public GameObject SteamPrefab;
        public GameObject WaterPrefab;
        public GameObject IcePrefab;
        private GameObject currentFormObject;
        private HorizontalMovement horizontalMovement;
        public float steamGravity = -1f;
        public float waterGravity = 1f;
        public float iceGravity = 1f;

        void Awake()
        {
            horizontalMovement = GetComponent<HorizontalMovement>();
            ChangeForm(currentForm);

        }

        void Update()
        {
            // 下矢印キーを押すことによるフォルムチェンジ
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (currentForm == FormType.Steam)
                {
                    ChangeForm(FormType.Water);
                    Debug.Log("Steam → Water");

                }
                else if (currentForm == FormType.Water)
                {
                    ChangeForm(FormType.Ice);
                    Debug.Log("Water → Ice");
                }
            }
            // 上矢印キーを押すことによるフォルムチェンジ
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (currentForm == FormType.Ice)
                {
                    ChangeForm(FormType.Water);
                    Debug.Log("Ice → Water");
                }
                else if (currentForm == FormType.Water)
                {
                    ChangeForm(FormType.Steam);
                    Debug.Log("Water → Steam");
                }
            }
        }

        void ChangeForm(FormType newForm)
        {
            if (transform.childCount > 0)
            {
                currentFormObject = transform.GetChild(0).gameObject;
                Destroy(currentFormObject);
            }
            currentForm = newForm;
            GameObject newObject = null;
            var rb = GetComponent<Rigidbody>();

            switch (currentForm)
            {
                case FormType.Steam:
                    newObject = Instantiate(SteamPrefab, transform.position, Quaternion.identity, transform);
                    ChangeGravity(FormType.Steam);
                    break;
                case FormType.Water:
                    newObject = Instantiate(WaterPrefab, transform.position, Quaternion.identity, transform);
                    ChangeGravity(FormType.Water);
                    break;
                case FormType.Ice:
                    newObject = Instantiate(IcePrefab, transform.position, Quaternion.identity, transform);
                    ChangeGravity(FormType.Ice);
                    break;
            }

            horizontalMovement.UpdateAnimator();
        }

        void ChangeGravity(FormType newForm)
        {
            var rb = GetComponent<Rigidbody>();
            switch (newForm)
            {
                case FormType.Steam:
                    if (rb != null)
                    {
                        var constantForce = gameObject.AddComponent<ConstantForce>();
                        constantForce.force = Vector3.up * Mathf.Abs(steamGravity) * 9.81f;
                        rb.useGravity = false;
                    }
                    break;
                case FormType.Water:
                    if (rb != null)
                    {
                        rb.useGravity = true;
                        rb.mass = waterGravity;
                        // 既存のConstantForceがあれば削除
                        var existingForce = GetComponent<ConstantForce>();
                        if (existingForce != null) Destroy(existingForce);
                    }
                    break;
                case FormType.Ice:
                    if (rb != null)
                    {
                        rb.useGravity = true;
                        rb.mass = iceGravity;
                        // 既存のConstantForceがあれば削除
                        var existingForce = GetComponent<ConstantForce>();
                        if (existingForce != null) Destroy(existingForce);
                    }
                    break;
            }

        }
    }
}

using System;
using UnityEngine;

namespace Caenos.CaenosRelics
{
    public static class RoofDoorAxisRemapperInstaller
    {
        private const string RoofDoorRootName = "Roof_Door";

        private const float AutoOpenRadius = 5f;
        private const float AutoCloseDelay = 2f;

        public static void Apply(GameObject roofDoorObject, ZNetView rootZNetView)
        {
            if (roofDoorObject == null)
            {
                return;
            }

            Transform roofDoorRoot = roofDoorObject.name == RoofDoorRootName
                ? roofDoorObject.transform
                : FindDeepChild(roofDoorObject.transform, RoofDoorRootName);

            if (roofDoorRoot == null)
            {
                return;
            }

            Transform[] children = roofDoorRoot.GetComponentsInChildren<Transform>(true);

            for (int i = 0; i < children.Length; i++)
            {
                Transform child = children[i];

                if (child == null)
                {
                    continue;
                }

                if (IsGateLeft(child.name))
                {
                    AddOrUpdateRemapper(child, 1f);
                    continue;
                }

                if (IsGateRight(child.name))
                {
                    AddOrUpdateRemapper(child, -1f);
                }
            }

            AddOrUpdateAutoOpener(roofDoorRoot, rootZNetView);
        }

        private static void AddOrUpdateRemapper(Transform target, float multiplier)
        {
            RoofDoorAxisRemapper remapper = target.GetComponent<RoofDoorAxisRemapper>();

            if (remapper == null)
            {
                remapper = target.gameObject.AddComponent<RoofDoorAxisRemapper>();
            }

            remapper.target = target;
            remapper.sourceAxis = RoofDoorAxisRemapper.Axis.Y;
            remapper.targetAxis = RoofDoorAxisRemapper.Axis.X;
            remapper.multiplier = multiplier;
        }

        private static void AddOrUpdateAutoOpener(Transform roofDoorRoot, ZNetView rootZNetView)
        {
            RoofDoorAutoOpener autoOpener = roofDoorRoot.GetComponent<RoofDoorAutoOpener>();

            if (autoOpener == null)
            {
                autoOpener = roofDoorRoot.gameObject.AddComponent<RoofDoorAutoOpener>();
            }

            autoOpener.detectionRadius = AutoOpenRadius;
            autoOpener.closeDelay = AutoCloseDelay;
            autoOpener.rootZNetView = rootZNetView;
            autoOpener.customDoors = roofDoorRoot.GetComponentsInChildren<CustomChildDoor>(true);
        }

        private static bool IsGateLeft(string value)
        {
            return NormalizeName(value) == "gateleft";
        }

        private static bool IsGateRight(string value)
        {
            return NormalizeName(value) == "gateright";
        }

        private static string NormalizeName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "";
            }

            return value
                .Replace(" ", "")
                .Replace("_", "")
                .Replace("-", "")
                .ToLowerInvariant();
        }

        private static Transform FindDeepChild(Transform parent, string childName)
        {
            if (parent == null)
            {
                return null;
            }

            if (parent.name == childName)
            {
                return parent;
            }

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform found = FindDeepChild(parent.GetChild(i), childName);

                if (found != null)
                {
                    return found;
                }
            }

            return null;
        }
    }

    public class RoofDoorAxisRemapper : MonoBehaviour
    {
        public enum Axis
        {
            X,
            Y,
            Z
        }

        public Transform target;
        public Axis sourceAxis = Axis.Y;
        public Axis targetAxis = Axis.X;
        public float multiplier = 1f;

        private Quaternion _baseRotation;
        private Vector3 _baseEuler;
        private bool _initialized;

        private void Awake()
        {
            Initialize();
        }

        private void OnEnable()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            if (target == null)
            {
                target = transform;
            }

            _baseRotation = target.localRotation;
            _baseEuler = target.localEulerAngles;
            _initialized = true;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            if (!_initialized)
            {
                Initialize();
            }

            float animatedAngle = GetAxisAngle(target.localEulerAngles, sourceAxis);
            float baseAngle = GetAxisAngle(_baseEuler, sourceAxis);

            float delta = Mathf.DeltaAngle(baseAngle, animatedAngle);
            float remappedDelta = delta * multiplier;

            Vector3 axisVector = GetAxisVector(targetAxis);
            target.localRotation = _baseRotation * Quaternion.AngleAxis(remappedDelta, axisVector);
        }

        private static float GetAxisAngle(Vector3 euler, Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                    return euler.x;
                case Axis.Y:
                    return euler.y;
                case Axis.Z:
                    return euler.z;
                default:
                    return euler.y;
            }
        }

        private static Vector3 GetAxisVector(Axis axis)
        {
            switch (axis)
            {
                case Axis.X:
                    return Vector3.right;
                case Axis.Y:
                    return Vector3.up;
                case Axis.Z:
                    return Vector3.forward;
                default:
                    return Vector3.right;
            }
        }
    }

    public class RoofDoorAutoOpener : MonoBehaviour
    {
        public CustomChildDoor[] customDoors;
        public ZNetView rootZNetView;
        public float detectionRadius = 5f;
        public float closeDelay = 2f;

        private const float CheckInterval = 0.25f;

        private float _nextCheckTime;
        private float _lastPlayerSeenTime = -999f;
        private bool _wantedOpen;

        private void Awake()
        {
            Refresh();
        }

        private void OnEnable()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (customDoors == null || customDoors.Length == 0)
            {
                customDoors = GetComponentsInChildren<CustomChildDoor>(true);
            }

            if (rootZNetView == null)
            {
                rootZNetView = GetComponentInParent<ZNetView>();
            }

            if (rootZNetView == null && customDoors != null)
            {
                for (int i = 0; i < customDoors.Length; i++)
                {
                    if (customDoors[i] != null && customDoors[i].m_rootZNetView != null)
                    {
                        rootZNetView = customDoors[i].m_rootZNetView;
                        break;
                    }
                }
            }
        }

        private void Update()
        {
            if (Time.time < _nextCheckTime)
            {
                return;
            }

            _nextCheckTime = Time.time + CheckInterval;

            if (customDoors == null || customDoors.Length == 0 || rootZNetView == null)
            {
                Refresh();
            }

            if (customDoors == null || customDoors.Length == 0 || rootZNetView == null || !rootZNetView.IsValid() || rootZNetView.GetZDO() == null)
            {
                return;
            }

            Player localPlayer = Player.m_localPlayer;

            if (localPlayer == null)
            {
                return;
            }

            bool playerNear = IsPlayerNearRoofDoor(localPlayer);

            if (playerNear)
            {
                _lastPlayerSeenTime = Time.time;
            }

            bool shouldBeOpen = playerNear || Time.time - _lastPlayerSeenTime <= closeDelay;
            int wantedState = shouldBeOpen ? 1 : 0;

            if (shouldBeOpen == _wantedOpen && AreDoorsInWantedOpenState(shouldBeOpen))
            {
                return;
            }

            _wantedOpen = shouldBeOpen;
            InteractDoorsToState(localPlayer, wantedState);
        }

        private bool IsPlayerNearRoofDoor(Player localPlayer)
        {
            if (localPlayer == null)
            {
                return false;
            }

            Vector3 playerPosition = localPlayer.transform.position;

            if (HorizontalDistance(playerPosition, transform.position) <= detectionRadius)
            {
                return true;
            }

            if (customDoors == null)
            {
                return false;
            }

            for (int i = 0; i < customDoors.Length; i++)
            {
                CustomChildDoor customDoor = customDoors[i];

                if (customDoor == null)
                {
                    continue;
                }

                if (HorizontalDistance(playerPosition, customDoor.transform.position) <= detectionRadius)
                {
                    return true;
                }
            }

            return false;
        }

        private static float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;

            return Vector3.Distance(a, b);
        }

        private bool AreDoorsInWantedOpenState(bool wantedOpen)
        {
            if (customDoors == null || customDoors.Length == 0)
            {
                return true;
            }

            for (int i = 0; i < customDoors.Length; i++)
            {
                CustomChildDoor customDoor = customDoors[i];

                if (customDoor == null)
                {
                    continue;
                }

                int state = GetDoorState(customDoor);
                bool isOpen = state != 0;

                if (isOpen != wantedOpen)
                {
                    return false;
                }
            }

            return true;
        }

        private int GetDoorState(CustomChildDoor customDoor)
        {
            if (rootZNetView == null || !rootZNetView.IsValid() || rootZNetView.GetZDO() == null)
            {
                return 0;
            }

            return rootZNetView.GetZDO().GetInt(GetDoorStateKey(customDoor), 0);
        }

        private void InteractDoorsToState(Player localPlayer, int wantedState)
        {
            if (localPlayer == null || customDoors == null || customDoors.Length == 0)
            {
                return;
            }

            for (int i = 0; i < customDoors.Length; i++)
            {
                CustomChildDoor customDoor = customDoors[i];

                if (customDoor == null)
                {
                    continue;
                }

                int currentState = GetDoorState(customDoor);

                if (wantedState != 0 && currentState != 0)
                {
                    continue;
                }

                if (wantedState == 0 && currentState == 0)
                {
                    continue;
                }

                customDoor.Interact(localPlayer, false, false);
            }
        }

        private string GetDoorStateKey(CustomChildDoor customDoor)
        {
            string doorID = customDoor != null && !string.IsNullOrEmpty(customDoor.m_doorID)
                ? customDoor.m_doorID
                : "Roof_Door";

            return "CustomChildDoor_" + doorID + "_state";
        }
    }
}
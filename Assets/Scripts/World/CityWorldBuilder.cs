using UnityEngine;
using FreeLife.Core;
using FreeLife.Player;
using FreeLife.UI;
using FreeLife.Vehicles;

namespace FreeLife.World
{
    public sealed class CityWorldBuilder : MonoBehaviour
    {
        public static CityWorldBuilder Instance { get; private set; }

        private PlayerController player;
        private VehicleController vehicle;
        private LocalSaveData saveData;

        public float CurrentCash => saveData != null ? saveData.cash : 0f;
        public bool IsDriving => vehicle != null && vehicle.IsOccupied;

        private void Awake()
        {
            Instance = this;
            BuildCity();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                SaveProgress();
        }

        private void OnApplicationQuit() => SaveProgress();

        public void ToggleVehicle()
        {
            if (vehicle == null || player == null)
                return;

            if (vehicle.IsOccupied)
                vehicle.ExitVehicle();
            else
                vehicle.TryEnter(player);
        }

        private void BuildCity()
        {
            saveData = LocalSave.Load();
            ConfigureLighting();
            BuildStreet();
            BuildBuildings();
            BuildStreetDetails();
            CreatePlayer(saveData.playerPosition.ToVector3());
            vehicle = CreateCar(new Vector3(0f, 0.1f, -7f));
            CreateCamera();
            MobileHud hud = new GameObject("Mobile HUD").AddComponent<MobileHud>();
            hud.Initialize(player);
        }

        private static void ConfigureLighting()
        {
            RenderSettings.ambientLight = new Color(0.58f, 0.53f, 0.43f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.76f, 0.66f, 0.52f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 70f;
            RenderSettings.fogEndDistance = 145f;

            GameObject sunObject = new GameObject("Egyptian afternoon sun", typeof(Light));
            Light sun = sunObject.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.15f;
            sun.color = new Color(1f, 0.88f, 0.7f);
            sunObject.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
        }

        private static void BuildStreet()
        {
            CreateBox("City ground", new Vector3(0f, -0.65f, 2f), new Vector3(68f, 1f, 100f), new Color(0.72f, 0.61f, 0.45f));
            CreateBox("Asphalt avenue", new Vector3(0f, -0.12f, 2f), new Vector3(14f, 0.2f, 96f), new Color(0.18f, 0.2f, 0.21f));
            CreateBox("West sidewalk", new Vector3(-8.1f, 0f, 2f), new Vector3(2.2f, 0.35f, 96f), new Color(0.72f, 0.68f, 0.59f));
            CreateBox("East sidewalk", new Vector3(8.1f, 0f, 2f), new Vector3(2.2f, 0.35f, 96f), new Color(0.72f, 0.68f, 0.59f));

            for (int z = -40; z <= 42; z += 8)
                CreateBox("Lane marker", new Vector3(0f, 0.01f, z), new Vector3(0.12f, 0.025f, 3f), new Color(0.92f, 0.86f, 0.65f));
        }

        private static void BuildBuildings()
        {
            Color[] facades =
            {
                new Color(0.77f, 0.64f, 0.47f),
                new Color(0.68f, 0.58f, 0.45f),
                new Color(0.84f, 0.74f, 0.58f),
                new Color(0.62f, 0.55f, 0.45f)
            };

            for (int i = 0; i < 7; i++)
            {
                float z = -32f + i * 12f;
                float westHeight = 7f + (i % 3) * 2f;
                float eastHeight = 8f + ((i + 1) % 3) * 2f;
                CreateBuilding("West block " + (i + 1), new Vector3(-15f, westHeight * 0.5f, z), new Vector3(11f, westHeight, 9.5f), facades[i % facades.Length], i == 2);
                CreateBuilding("East block " + (i + 1), new Vector3(15f, eastHeight * 0.5f, z), new Vector3(11f, eastHeight, 9.5f), facades[(i + 2) % facades.Length], i == 4);
            }
        }

        private static void CreateBuilding(string name, Vector3 position, Vector3 size, Color facade, bool shop)
        {
            CreateBox(name, position, size, facade);

            float firstWindowHeight = 1.3f;
            for (int floor = 0; floor < Mathf.FloorToInt(size.y / 2.3f); floor++)
            {
                float y = firstWindowHeight + floor * 2.3f;
                if (y > size.y - 0.5f)
                    break;

                for (int side = -1; side <= 1; side += 2)
                {
                    float x = position.x + side * (size.x * 0.5f + 0.015f);
                    CreateBox(name + " window", new Vector3(x, y, position.z), new Vector3(0.04f, 0.85f, 1.2f), new Color(0.24f, 0.34f, 0.39f));
                }
            }

            if (shop)
            {
                CreateBox(name + " shop awning", new Vector3(position.x, 1.2f, position.z - size.z * 0.5f - 0.05f), new Vector3(size.x * 0.72f, 0.45f, 0.12f), new Color(0.54f, 0.2f, 0.13f));
                CreateBox(name + " shop glass", new Vector3(position.x, 0.75f, position.z - size.z * 0.5f - 0.11f), new Vector3(size.x * 0.55f, 1.1f, 0.06f), new Color(0.22f, 0.4f, 0.43f));
            }
        }

        private static void BuildStreetDetails()
        {
            for (int i = 0; i < 6; i++)
            {
                float z = -33f + i * 14f;
                CreateBox("Street light pole", new Vector3(-7.3f, 3f, z), new Vector3(0.12f, 6f, 0.12f), new Color(0.16f, 0.17f, 0.17f));
                CreateBox("Street light arm", new Vector3(-6.8f, 5.7f, z), new Vector3(1f, 0.1f, 0.12f), new Color(0.16f, 0.17f, 0.17f));
                CreateBox("Street light", new Vector3(-6.3f, 5.6f, z), new Vector3(0.3f, 0.16f, 0.3f), new Color(0.92f, 0.76f, 0.46f));
            }

            for (int i = 0; i < 4; i++)
                CreatePalm(new Vector3(i % 2 == 0 ? -9.1f : 9.1f, 0f, -26f + i * 17f));
        }

        private void CreatePlayer(Vector3 position)
        {
            GameObject root = new GameObject("Player", typeof(CharacterController), typeof(PlayerController));
            root.transform.position = position;
            CharacterController controller = root.GetComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.9f, 0f);

            GameObject body = CreatePrimitive(PrimitiveType.Capsule, "Player body", root.transform, new Vector3(0f, 0.91f, 0f), new Vector3(0.72f, 0.9f, 0.48f), new Color(0.12f, 0.35f, 0.47f));
            RemoveCollider(body);
            GameObject head = CreatePrimitive(PrimitiveType.Sphere, "Player head", root.transform, new Vector3(0f, 1.62f, 0f), new Vector3(0.42f, 0.42f, 0.42f), new Color(0.55f, 0.36f, 0.24f));
            RemoveCollider(head);
            GameObject hair = CreatePrimitive(PrimitiveType.Sphere, "Player hair", root.transform, new Vector3(0f, 1.77f, -0.02f), new Vector3(0.43f, 0.25f, 0.43f), new Color(0.12f, 0.09f, 0.07f));
            RemoveCollider(hair);
            player = root.GetComponent<PlayerController>();
        }

        private VehicleController CreateCar(Vector3 position)
        {
            GameObject root = new GameObject("Playable compact sedan", typeof(Rigidbody), typeof(BoxCollider), typeof(VehicleController));
            root.transform.position = position;
            root.transform.rotation = Quaternion.identity;
            BoxCollider bodyCollider = root.GetComponent<BoxCollider>();
            bodyCollider.center = new Vector3(0f, 0.65f, 0f);
            bodyCollider.size = new Vector3(1.9f, 0.75f, 4f);

            GameObject chassis = CreatePrimitive(PrimitiveType.Cube, "Sedan chassis", root.transform, new Vector3(0f, 0.68f, 0f), new Vector3(1.9f, 0.7f, 4f), new Color(0.14f, 0.35f, 0.43f));
            RemoveCollider(chassis);
            GameObject cabin = CreatePrimitive(PrimitiveType.Cube, "Sedan cabin", root.transform, new Vector3(0f, 1.23f, -0.1f), new Vector3(1.52f, 0.65f, 1.9f), new Color(0.33f, 0.48f, 0.52f));
            RemoveCollider(cabin);

            WheelCollider[] wheelColliders = new WheelCollider[4];
            Transform[] wheelMeshes = new Transform[4];
            Vector3[] offsets =
            {
                new Vector3(-0.88f, 0.37f, 1.27f),
                new Vector3(0.88f, 0.37f, 1.27f),
                new Vector3(-0.88f, 0.37f, -1.27f),
                new Vector3(0.88f, 0.37f, -1.27f)
            };

            for (int i = 0; i < offsets.Length; i++)
            {
                GameObject wheelObject = new GameObject("Wheel collider " + i, typeof(WheelCollider));
                wheelObject.transform.SetParent(root.transform, false);
                wheelObject.transform.localPosition = offsets[i];
                WheelCollider wheel = wheelObject.GetComponent<WheelCollider>();
                wheel.radius = 0.34f;
                wheel.mass = 22f;
                wheel.suspensionDistance = 0.18f;
                JointSpring suspension = wheel.suspensionSpring;
                suspension.spring = 30000f;
                suspension.damper = 4000f;
                wheel.suspensionSpring = suspension;
                wheelColliders[i] = wheel;

                GameObject mesh = CreatePrimitive(PrimitiveType.Cylinder, "Wheel " + i, root.transform, offsets[i], new Vector3(0.34f, 0.12f, 0.34f), new Color(0.08f, 0.08f, 0.08f));
                mesh.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
                RemoveCollider(mesh);
                wheelMeshes[i] = mesh.transform;
            }

            VehicleController controller = root.GetComponent<VehicleController>();
            controller.Configure(wheelColliders, wheelMeshes);
            return controller;
        }

        private void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Third Person Camera", typeof(Camera), typeof(AudioListener), typeof(ThirdPersonCamera));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 3f, -5f);
            cameraObject.transform.LookAt(player.transform.position + Vector3.up);
            cameraObject.GetComponent<ThirdPersonCamera>().SetTarget(player.transform, false);
            cameraObject.GetComponent<Camera>().fieldOfView = 65f;
        }

        private void SaveProgress()
        {
            if (saveData == null || player == null)
                return;

            if (!IsDriving)
                saveData.playerPosition = new Vector3Data(player.transform.position.x, player.transform.position.y, player.transform.position.z);
            LocalSave.Save(saveData);
            PlayerPrefs.SetInt("save_exists", 1);
        }

        private static void CreatePalm(Vector3 position)
        {
            GameObject trunk = CreatePrimitive(PrimitiveType.Cylinder, "Palm trunk", null, position + Vector3.up * 2f, new Vector3(0.3f, 2f, 0.3f), new Color(0.4f, 0.27f, 0.13f));
            for (int i = 0; i < 5; i++)
            {
                float angle = i * 72f;
                Vector3 direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                GameObject leaf = CreatePrimitive(PrimitiveType.Sphere, "Palm frond", null, position + Vector3.up * 4f + direction * 1.25f, new Vector3(0.38f, 0.16f, 1.35f), new Color(0.18f, 0.38f, 0.2f));
                leaf.transform.rotation = Quaternion.Euler(0f, angle, -25f);
                RemoveCollider(leaf);
            }
            RemoveCollider(trunk);
        }

        private static GameObject CreateBox(string name, Vector3 position, Vector3 size, Color color)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<Renderer>().material.color = color;
            return box;
        }

        private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = name;
            if (parent != null)
                item.transform.SetParent(parent, false);
            item.transform.localPosition = localPosition;
            item.transform.localScale = localScale;
            item.GetComponent<Renderer>().material.color = color;
            return item;
        }

        private static void RemoveCollider(GameObject target)
        {
            Collider collider = target.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);
        }
    }
}

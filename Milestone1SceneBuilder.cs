using Gridiron.VR;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Milestone1SceneBuilder
{
    [MenuItem("Gridiron/Build Milestone 1 Test Scene")]
    static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        // 1 unit = 1 metre. Field is 120 x 53.3 yards.
        const float yd = 0.9144f;
        Box("Field", new Vector3(0, -0.5f, 0), new Vector3(53.3f * yd, 1, 120 * yd), new Color(0.15f, 0.4f, 0.15f));
        for (int y = -50; y <= 50; y += 5)
            Box("Line", new Vector3(0, 0.005f, y * yd), new Vector3(53.3f * yd, 0.01f, 0.1f), Color.white);

        var rig = new GameObject("Player Rig");
        var cc = rig.AddComponent<CharacterController>();
        cc.radius = 0.25f;
        var offset = new GameObject("Camera Offset").transform;
        offset.SetParent(rig.transform, false);

        var head = Tracked("Head", Node.Head, offset);
        var cam = head.gameObject.AddComponent<Camera>();
        cam.nearClipPlane = 0.05f;
        head.gameObject.AddComponent<AudioListener>();
        head.gameObject.tag = "MainCamera";

        foreach (var n in new[] { Node.LeftHand, Node.RightHand })
        {
            var hand = Tracked(n.ToString(), n, offset);
            // Placeholder until a rigged glove model is added.
            var glove = Box("Placeholder Glove", Vector3.zero, new Vector3(0.08f, 0.04f, 0.14f), Color.white);
            Object.DestroyImmediate(glove.GetComponent<Collider>());
            glove.transform.SetParent(hand, false);
        }

        var loco = rig.AddComponent<PlayerLocomotion>();
        loco.head = head;
        loco.cameraOffset = offset;

        System.IO.Directory.CreateDirectory("Assets/Gridiron/Scenes");
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), "Assets/Gridiron/Scenes/Milestone1.unity");
    }

    static Transform Tracked(string name, Node node, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<TrackedDevice>().node = node;
        return go.transform;
    }

    static GameObject Box(string name, Vector3 pos, Vector3 size, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = pos;
        go.transform.localScale = size;
        var r = go.GetComponent<Renderer>();
        r.sharedMaterial = new Material(r.sharedMaterial) { color = color };
        return go;
    }
}

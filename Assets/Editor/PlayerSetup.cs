using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PlayerSetup
{
    [MenuItem("Robot Escape/Configurar Personagem - Lucas Lozano")]
    public static void Setup()
    {
        var scene = EditorSceneManager.GetActiveScene();

        if (scene.name != "SampleScene")
        {
            Debug.LogWarning("Abra a SampleScene primeiro.");
            return;
        }

        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
        {
            player = GameObject.CreatePrimitive(
                PrimitiveType.Capsule);

            Undo.RegisterCreatedObjectUndo(
                player, "Criar personagem");

            player.name = "Player";
            player.tag = "Player";
            player.transform.position =
                new Vector3(0f, 1.1f, 0f);
        }

        if (player.GetComponentInChildren<Collider>() == null)
            Undo.AddComponent<CapsuleCollider>(player);

        Rigidbody rb = player.GetComponent<Rigidbody>();

        if (rb == null)
            rb = Undo.AddComponent<Rigidbody>(player);

        Undo.RecordObject(rb, "Configurar fisica");

        rb.mass = 2f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.constraints |= RigidbodyConstraints.FreezeRotationX
                        | RigidbodyConstraints.FreezeRotationZ;

        if (player.GetComponent<PlayerMovement>() == null)
            Undo.AddComponent<PlayerMovement>(player);

        Camera camera = Camera.main;

        if (camera != null)
        {
            if (camera.GetComponent<CameraFollow>() == null)
                Undo.AddComponent<CameraFollow>(camera.gameObject);

            Undo.RecordObject(camera.transform, "Configurar camera");

            camera.transform.position =
                player.transform.position +
                new Vector3(0f, 6f, -8f);

            camera.transform.LookAt(player.transform.position);
        }
        else
        {
            Debug.LogWarning("Main Camera nao encontrada.");
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = player;

        Debug.Log("Personagem configurado com sucesso!");
    }
}

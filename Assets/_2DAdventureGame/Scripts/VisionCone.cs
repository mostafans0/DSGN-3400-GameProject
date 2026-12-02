using UnityEngine;

// Draws the enemy's field of view as a colored shape on screen.
// It reads the distance, angle and wall layer from EnemyVision, so the shape always matches
// what the enemy actually checks. Walls cut the shape short, just like they block the enemy's view.
// Put this on an empty child object of the enemy.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionCone : MonoBehaviour
{
    [Range(6, 90)] public int rayCount = 30;   // More rays = smoother edges
    public int sortingOrder = 3;               // Draw order: above the floor, below the characters
    public Material coneMaterial;              // Optional. If empty, a simple material is created

    // Cone colors for each enemy state (the last number is the transparency)
    public Color patrolColor = new Color(1f, 1f, 0.4f, 0.25f);   // Yellow
    public Color chaseColor = new Color(1f, 0.3f, 0.3f, 0.35f);  // Red
    public Color searchColor = new Color(1f, 0.8f, 0.3f, 0.3f);  // Orange

    EnemyController enemy;
    EnemyVision vision;
    Mesh mesh;
    Material material;
    Vector3[] vertices;
    int[] triangles;

    void Start()
    {
        // The cone is a child of the enemy, so the scripts are on its parent
        enemy = GetComponentInParent<EnemyController>();
        vision = GetComponentInParent<EnemyVision>();

        // Make a material that belongs only to this cone, so its color can change
        if (coneMaterial != null)
        {
            material = new Material(coneMaterial);
        }
        else
        {
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                Debug.LogWarning("VisionCone: shader not found. Assign a material in Cone Material.");
                enabled = false;
                return;
            }
            material = new Material(shader);
        }

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.sortingOrder = sortingOrder;

        BuildMesh();
    }

    // Creates the empty cone mesh once. Its points are moved every frame in LateUpdate.
    void BuildMesh()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        // Point 0 is the tip of the cone (at the enemy). Points 1 and up are along the outer edge.
        vertices = new Vector3[rayCount + 2];
        triangles = new int[rayCount * 3];

        // Each triangle joins the tip with two neighboring edge points, like slices of a pie
        for (int i = 0; i < rayCount; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 2;
            triangles[i * 3 + 2] = i + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
    }

    // Runs after all movement for the frame, so the cone never lags behind the enemy.
    void LateUpdate()
    {
        if (enemy == null || vision == null || enemy.CurrentState == null) return;

        Vector2 origin = transform.position;

        // The cone starts half the view angle to one side of the facing direction
        float facingAngle = Mathf.Atan2(vision.Facing.y, vision.Facing.x) * Mathf.Rad2Deg;
        float startAngle = facingAngle - vision.viewAngle * 0.5f;
        float step = vision.viewAngle / rayCount;

        vertices[0] = Vector3.zero;   // The tip of the cone

        // Cast one ray for each edge point, sweeping across the cone
        for (int i = 0; i <= rayCount; i++)
        {
            float angle = (startAngle + step * i) * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            // The ray stops at the first wall, or at the view distance if nothing is in the way
            RaycastHit2D hit = Physics2D.Raycast(origin, direction, vision.viewDistance, vision.obstacleMask);
            float length = hit.collider != null ? hit.distance : vision.viewDistance;

            Vector2 point = origin + direction * length;
            Vector3 worldPoint = new Vector3(point.x, point.y, transform.position.z);
            vertices[i + 1] = transform.InverseTransformPoint(worldPoint);   // The mesh uses local positions
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();

        material.color = PickColor();
    }

    // Chooses the cone color from the enemy's current state.
    Color PickColor()
    {
        EnemyState state = enemy.CurrentState;

        if (state == enemy.Chase) return chaseColor;
        if (state == enemy.Search) return searchColor;
        return patrolColor;   // Patrol and Return
    }
}
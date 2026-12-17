using UnityEngine;
using UnityEngine.Tilemaps;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class Level3MazeGenerator : MonoBehaviour
{
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;
    public TileBase floorTile;
    public TileBase wallTile;
    public Vector3Int origin = Vector3Int.zero;
    public bool leftEntrance = false;
    public bool createPlacementMarkers = true;
    public bool clearExistingTiles = true;

    public const int Width = 57;
    public const int Height = 45;

#if UNITY_EDITOR
    private bool[,] BuildLayout()
    {
        bool[,] map = new bool[Width, Height];

        // Outer walls.
        Wall(map, 0, 0, 56, 0);
        Wall(map, 0, 44, 56, 44);
        Wall(map, 0, 1, 0, 43);
        Wall(map, 56, 1, 56, 43);
        if (leftEntrance)
            for (int y = 20; y <= 24; y++) map[0, y] = false;

        // Three partitions with alternating wide openings.
        Wall(map, 15, 1, 17, 29);
        Wall(map, 15, 36, 17, 43);
        Wall(map, 29, 1, 31, 7);
        Wall(map, 29, 14, 31, 43);
        Wall(map, 43, 1, 45, 26);
        Wall(map, 43, 33, 45, 43);

        // Cover inside each room. Leave room to move and hide.
        Wall(map, 5, 8, 10, 13);
        Wall(map, 5, 34, 10, 38);
        Wall(map, 21, 21, 25, 26);
        Wall(map, 20, 3, 24, 5);
        Wall(map, 35, 19, 38, 25);
        Wall(map, 34, 35, 39, 38);
        Wall(map, 49, 8, 53, 17);
        Wall(map, 49, 22, 53, 24);
        return map;
    }

    private void Wall(bool[,] map, int x1, int y1, int x2, int y2)
    {
        for (int y = y1; y <= y2; y++)
            for (int x = x1; x <= x2; x++)
                map[x, y] = true;
    }

    private void CreateMarkers()
    {
        Transform root = transform.Find("Level 3 Placement Markers");
        if (root == null)
        {
            GameObject obj = new GameObject("Level 3 Placement Markers");
            Undo.RegisterCreatedObjectUndo(obj, "Create Level 3 Markers");
            Undo.SetTransformParent(obj.transform, transform, "Parent Markers");
            root = obj.transform;
        }

        // Empty placement markers. Move actual prefabs here manually.
        Marker(root, "Player Entry", 3, 22);
        Marker(root, "Lamp 1", 7, 23);
        Marker(root, "Lamp 2", 36, 30);
        Marker(root, "Shadow 1", 11, 27);
        Marker(root, "Shadow 2", 25, 17);
        Marker(root, "Shadow 3", 36, 13);
        Marker(root, "Shadow 4", 48, 36);
        Marker(root, "Battery Cell 1", 10, 17);
        Marker(root, "Battery Cell 2", 23, 28);
        Marker(root, "Battery Cell 3", 38, 16);

        Marker(root, "Enemy 1 - Horizontal", 16, 32);
        Marker(root, "Enemy 1 - Patrol Start", 11, 32);
        Marker(root, "Enemy 1 - Patrol End", 22, 32);
        Marker(root, "Enemy 2 - Horizontal", 30, 10);
        Marker(root, "Enemy 2 - Patrol Start", 24, 10);
        Marker(root, "Enemy 2 - Patrol End", 36, 10);
        Marker(root, "Enemy 3 - Horizontal", 44, 29);
        Marker(root, "Enemy 3 - Patrol Start", 39, 29);
        Marker(root, "Enemy 3 - Patrol End", 50, 29);

        Marker(root, "Final Task - Body Recovery", 51, 35);
        Marker(root, "Body Artifact", 53, 40);
    }

    private void Marker(Transform root, string markerName, int x, int y)
    {
        Transform marker = root.Find(markerName);
        if (marker == null)
        {
            GameObject obj = new GameObject(markerName);
            Undo.RegisterCreatedObjectUndo(obj, "Create Marker");
            Undo.SetTransformParent(obj.transform, root, "Parent Marker");
            marker = obj.transform;
        }

        Undo.RecordObject(marker, "Position Marker");
        marker.position = floorTilemap.GetCellCenterWorld(
            origin + new Vector3Int(x, y, 0));
    }

    [ContextMenu("Generate Level 3 - 57 x 45")]
    public void GenerateLevel3()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play mode before generating Level 3.");
            return;
        }

        if (floorTilemap == null || wallTilemap == null ||
            floorTile == null || wallTile == null || floorTile == wallTile)
        {
            Debug.LogError("Assign both Tilemaps and two different Tile assets.");
            return;
        }

        if (floorTilemap.gameObject.scene != gameObject.scene ||
            wallTilemap.gameObject.scene != gameObject.scene ||
            floorTilemap.layoutGrid != wallTilemap.layoutGrid ||
            floorTilemap.transform.position != wallTilemap.transform.position ||
            floorTilemap.transform.rotation != wallTilemap.transform.rotation ||
            floorTilemap.transform.lossyScale != wallTilemap.transform.lossyScale)
        {
            Debug.LogError("Tilemaps must be in this scene and share the same Grid and alignment.");
            return;
        }

        bool singleTilemap = floorTilemap == wallTilemap;
        if (singleTilemap && floorTile is Tile floorAsset &&
            floorAsset.colliderType != Tile.ColliderType.None)
            Debug.LogWarning("Set the floor tile Collider Type to None.");
        if (wallTile is Tile wallAsset && wallAsset.colliderType == Tile.ColliderType.None)
            Debug.LogWarning("Set the wall tile Collider Type to Grid or Sprite.");

        if (!EditorUtility.DisplayDialog("Generate Level 3",
            clearExistingTiles
                ? "Clear ALL tiles in the assigned Tilemaps in this scene and generate the 57 x 45 maze? Existing GameObjects are preserved."
                : "Replace tiles inside the 57 x 45 area? Tiles outside it and existing GameObjects are preserved.",
            "Generate", "Cancel")) return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Generate Level 3 Maze");
        Undo.RegisterCompleteObjectUndo(floorTilemap, "Paint Floor");
        if (!singleTilemap)
            Undo.RegisterCompleteObjectUndo(wallTilemap, "Paint Walls");

        bool[,] map = BuildLayout();
        TileBase[] floors = new TileBase[Width * Height];
        TileBase[] walls = new TileBase[Width * Height];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int index = x + y * Width;
                bool isWall = map[x, y];
                floors[index] = singleTilemap && isWall ? wallTile : floorTile;
                walls[index] = isWall ? wallTile : null;
            }
        }

        BoundsInt area = new BoundsInt(origin, new Vector3Int(Width, Height, 1));
        if (clearExistingTiles)
        {
            floorTilemap.ClearAllTiles();
            if (!singleTilemap) wallTilemap.ClearAllTiles();
        }

        floorTilemap.SetTilesBlock(area, floors);
        if (!singleTilemap) wallTilemap.SetTilesBlock(area, walls);
        floorTilemap.RefreshAllTiles();
        if (!singleTilemap) wallTilemap.RefreshAllTiles();

        if (createPlacementMarkers) CreateMarkers();

        EditorUtility.SetDirty(floorTilemap);
        EditorUtility.SetDirty(wallTilemap);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Undo.CollapseUndoOperations(group);
        Debug.Log("Level 3 generated: 57 x 45 tiles. Save the scene.", this);
    }
#endif
}

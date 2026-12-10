using UnityEngine;
using UnityEngine.Tilemaps;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class Level2MazeGenerator : MonoBehaviour
{
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;
    public TileBase floorTile;
    public TileBase wallTile;

    // The lower-left cell of the map, in the Grid's coordinates.
    public Vector3Int origin = Vector3Int.zero;
    public bool leftEntrance = true;
    public bool createPlacementMarkers = true;

    public const int Width = 57;
    public const int Height = 45;

    // Reference image traced into cells, top row first. # = wall, . = floor.
    private static readonly string[] Layout =
    {
        "#########################################################",
        "##....########################################.......####",
        "#...........#########################.......#.........###",
        "#............##############.................#...........#",
        "#............#############..............................#",
        "#............############...............................#",
        "#............############...............................#",
        "#............############......#####....................#",
        "#............############......#####....................#",
        "#............###########......######...................##",
        "#.............................#######............########",
        "#.............................#######...........#########",
        "#............#############....#######..........##########",
        "##..........##############.....##########################",
        "##########################......#########################",
        "########################.........##################...###",
        "########################.........#################.....##",
        "###############........................................##",
        "#####.....................#####........................##",
        ".........................######........................##",
        "........................#########.........########.....##",
        "........########.......###########.......##########....##",
        ".......##########.....#############......##########....##",
        ".......##########.....#############......##########....##",
        "......###########.....#############......##########....##",
        "##....##########......#############......###...........##",
        "##....##...............###########.......##............##",
        "##....##................########.........##...........###",
        "###...##.................######..........##....##########",
        "###...##..................####...........##...###########",
        "###...############......................###...###########",
        "###...##############...................####...###########",
        "##.....##############................######...........###",
        "#..............######.....################.............##",
        "#...............#####....################...............#",
        "#...............#####...################................#",
        "#...............#####....###############................#",
        "#.......................................................#",
        "#.......................................................#",
        "#.......................................................#",
        "#.......................................................#",
        "#.......................................................#",
        "##............######..................#####............##",
        "###..........################################........####",
        "#########################################################",
    };

#if UNITY_EDITOR
    [ContextMenu("Generate Level 2 - 57 x 45")]
    public void GenerateLevel2()
    {
        if (Application.isPlaying)
        {
            Debug.LogWarning("Exit Play mode before generating the maze.");
            return;
        }

        if (floorTilemap == null || wallTilemap == null ||
            floorTile == null || wallTile == null || floorTile == wallTile)
        {
            Debug.LogError("Assign the Tilemaps and two different Tile assets. The Tilemaps can be the same.");
            return;
        }

        bool singleTilemap = floorTilemap == wallTilemap;

        if (singleTilemap && floorTilemap.GetComponent<TilemapCollider2D>() != null &&
            floorTile is Tile floorAsset && floorAsset.colliderType != Tile.ColliderType.None)
        {
            Debug.LogWarning("Set the floor tile Collider Type to None so the player can walk on it.");
        }

        if (floorTilemap.layoutGrid != wallTilemap.layoutGrid ||
            floorTilemap.transform.position != wallTilemap.transform.position ||
            floorTilemap.transform.rotation != wallTilemap.transform.rotation ||
            floorTilemap.transform.lossyScale != wallTilemap.transform.lossyScale)
        {
            Debug.LogError("The floor and wall Tilemaps must share the same Grid and alignment.");
            return;
        }

        if (Layout.Length != Height || System.Array.Exists(Layout, row => row.Length != Width))
        {
            Debug.LogError("Invalid maze layout dimensions.");
            return;
        }

        if (!EditorUtility.DisplayDialog("Generate Level 2",
            "This replaces floor and wall tiles inside the 57 x 45 cell area. " +
            "Tiles outside the area are preserved. Undo the previous generation first if moving the maze. Check that this area does not overlap Level 1.",
            "Generate", "Cancel"))
            return;

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Generate Level 2 Maze");
        Undo.RegisterCompleteObjectUndo(floorTilemap, "Paint Level 2 Floor");
        if (!singleTilemap)
            Undo.RegisterCompleteObjectUndo(wallTilemap, "Paint Level 2 Walls");

        TileBase[] floors = new TileBase[Width * Height];
        TileBase[] walls = new TileBase[Width * Height];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int index = x + y * Width;
                bool isWall = IsWall(x, y);
                floors[index] = singleTilemap && isWall ? wallTile : floorTile;
                walls[index] = isWall ? wallTile : null;
            }
        }

        BoundsInt area = new BoundsInt(origin, new Vector3Int(Width, Height, 1));
        floorTilemap.SetTilesBlock(area, floors);
        if (!singleTilemap)
            wallTilemap.SetTilesBlock(area, walls);
        floorTilemap.RefreshAllTiles();
        if (!singleTilemap)
            wallTilemap.RefreshAllTiles();

        if (createPlacementMarkers)
            CreateMarkers();

        EditorUtility.SetDirty(floorTilemap);
        EditorUtility.SetDirty(wallTilemap);
        EditorSceneManager.MarkSceneDirty(floorTilemap.gameObject.scene);
        EditorSceneManager.MarkSceneDirty(wallTilemap.gameObject.scene);
        EditorSceneManager.MarkSceneDirty(gameObject.scene);
        Undo.CollapseUndoOperations(group);
        Debug.Log($"Level 2 generated: {Width} columns x {Height} rows, origin {origin}, top-right cell {origin + new Vector3Int(Width - 1, Height - 1, 0)}. Save the scene.", this);
    }

    private bool IsWall(int x, int y)
    {
        // Close the left doorway if an entrance is not wanted.
        if (!leftEntrance && x == 0)
            return true;

        return Layout[Height - 1 - y][x] == '#';
    }

    private void CreateMarkers()
    {
        Transform root = transform.Find("Level 2 Placement Markers");
        if (root == null)
        {
            GameObject obj = new GameObject("Level 2 Placement Markers");
            Undo.RegisterCreatedObjectUndo(obj, "Create Level 2 Markers");
            Undo.SetTransformParent(obj.transform, transform, "Parent Level 2 Markers");
            root = obj.transform;
        }

        // Empty objects only. Place your actual prefabs at these positions.
        Marker(root, "Player Entry", 3, 23);
        Marker(root, "Lamp", 19, 26);
        Marker(root, "Task 1 - Stones Categorization", 49, 39);
        Marker(root, "Task 2 - Stairs Assembling", 7, 6);
        Marker(root, "Body Artifact", 53, 38);
        Marker(root, "Shadow 1", 8, 38);
        Marker(root, "Shadow 2", 36, 26);
        Marker(root, "Shadow 3", 15, 4);
        Marker(root, "Enemy 1 - Horizontal", 19, 34);
        Marker(root, "Enemy 1 - Patrol Start", 14, 34);
        Marker(root, "Enemy 1 - Patrol End", 25, 34);
        Marker(root, "Enemy 2 - Vertical", 38, 21);
        Marker(root, "Enemy 2 - Patrol Start", 38, 16);
        Marker(root, "Enemy 2 - Patrol End", 38, 27);
        Marker(root, "Enemy 3 - Horizontal", 24, 5);
        Marker(root, "Enemy 3 - Patrol Start", 18, 5);
        Marker(root, "Enemy 3 - Patrol End", 35, 5);
        Marker(root, "Obstacle 1 - Crate", 6, 41);
        Marker(root, "Obstacle 2 - Crate", 48, 41);
        Marker(root, "Obstacle 3 - Crate", 11, 9);
        Marker(root, "Obstacle 4 - Crate", 51, 10);
    }

    private void Marker(Transform root, string markerName, int x, int y)
    {
        Transform marker = root.Find(markerName);
        if (marker == null)
        {
            GameObject obj = new GameObject(markerName);
            Undo.RegisterCreatedObjectUndo(obj, "Create Placement Marker");
            Undo.SetTransformParent(obj.transform, root, "Parent Placement Marker");
            marker = obj.transform;
        }

        Undo.RecordObject(marker, "Position Placement Marker");
        marker.position = floorTilemap.GetCellCenterWorld(origin + new Vector3Int(x, y, 0));
    }
#endif
}

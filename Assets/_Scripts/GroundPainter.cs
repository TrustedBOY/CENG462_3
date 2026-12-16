using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Tilemap and TileBase live in this namespace
// GroundPainter paints a strip of rolling ground into a tilemap from code.
// It paints our GrottoRuleTile, so the rule tile still decides which sprite
// every cell shows: moss tops, corners, sides and fills appear on their own.
//
// How to use it: add the component to the Platforms tilemap, fill in the two
// slots under "What to paint", open the component's More menu (the three dots
// in its header) and choose "Paint Ground". Change the seed and paint again for
// a new layout. "Clear Ground" empties the painted area.
public class GroundPainter : MonoBehaviour
{
    [Header("What to paint")] [Tooltip("The tilemap that receives the tiles, usually Platforms.")] [SerializeField]
    private Tilemap targetTilemap;

    [Tooltip("The tile to paint. Use the rule tile so that the edges look right.")] [SerializeField]
    private TileBase groundTile;

    [Header("Where to paint (cell coordinates)")] [SerializeField]
    private int firstColumn = -15;

    // x of the leftmost column
    [SerializeField] [Min(1)] private int columns = 30;

    // how many columns to paint
    [SerializeField] private int bottomRow = -6;

    // the ground is solid down to this row
    [Header("Shape of the surface")] [SerializeField]
    private int startHeight = -3;

    // surface row of the first column
    [SerializeField] private int lowestSurface = -4;

    // the surface never drops below this row
    [SerializeField] private int highestSurface;

    // ...and never rises above this one
    // [Min(1)] stops anyone typing 0 in the Inspector: a stretch of 0 columns would
    // never move x on, the while loop would never end and the Editor would freeze.
    [SerializeField] [Min(1)] private int minFlatRun = 2; // shortest flat stretch, in columns
    [SerializeField] [Min(1)] private int maxFlatRun = 5; // longest flat stretch, in columns

    [Header("Pits")] [Range(0f, 1f)] [SerializeField]
    private float pitChance = 0.25f;

    [SerializeField] [Min(1)] private int pitWidth = 2;

    // chance of a pit after a flat stretch
    // pit width in columns
    [Header("Randomness")] [Tooltip("The same seed always gives the same ground.")] [SerializeField]
    private int seed = 462;

    // Reset runs when you add the component (or choose Reset in its menu).
    // If this GameObject has a Tilemap, we use it as the target straight away.
    private void Reset()
    {
        targetTilemap = GetComponent<Tilemap>();
    }

    [ContextMenu("Paint Ground")]
    private void PaintGround()
    {
        if (!IsReady()) return;
        RecordUndo("Paint Ground");
        ClearArea();
        // start from an empty strip
        Random.InitState(seed);
        // same seed, same numbers, same ground
        // Clamp the start too, in case Start Height lies outside the allowed rows.
        var surface = Mathf.Clamp(startHeight, lowestSurface, highestSurface);
        var x = firstColumn;
        var lastColumn = firstColumn + columns - 1;
        while (x <= lastColumn)
        {
            // 1. A flat stretch. The int version of Random.Range never returns its
            //second value(remember max +1 in Cipher Quest), so we add 1.
            var run = Random.Range(minFlatRun, maxFlatRun + 1);
            for (var i = 0; i < run && x <= lastColumn; i++)
            {
                FillColumn(x, surface);
                x++;
            }

            // 2. Sometimes a pit: skip a few columns, but never at the very end.
            if (Random.value < pitChance && x + pitWidth < lastColumn) x += pitWidth;
            // 3. Step up, step down or stay level: Random.Range(-1, 2) gives -1, 0 or 1.
            surface += Random.Range(-1, 2);
            surface = Mathf.Clamp(surface, lowestSurface, highestSurface);
        }
    }

    [ContextMenu("Clear Ground")]
    private void ClearGround()
    {
        if (!IsReady()) return;
        RecordUndo("Clear Ground");
        ClearArea();
    }

    // Paints one column, from the bottom row up to the surface row.
    private void FillColumn(int x, int surfaceRow)
    {
        for (var y = bottomRow; y <= surfaceRow; y++) targetTilemap.SetTile(new Vector3Int(x, y, 0), groundTile);
    }

    // Empties the painter's whole area. SetTile with null erases a cell.
    private void ClearArea()
    {
        for (var x = firstColumn; x < firstColumn + columns; x++)
        for (var y = bottomRow; y <= highestSurface; y++)
            targetTilemap.SetTile(new Vector3Int(x, y, 0), null);
    }

    private bool IsReady()
    {
        if (targetTilemap != null && groundTile != null) return true;
        Debug.LogWarning("GroundPainter: fill in Target Tilemap and Ground Tile.", this);
        return false;
    }

    private void RecordUndo(string actionName)
    {
#if UNITY_EDITOR
// Ctrl+Z can undo the painting, and the scene is marked as changed.
        Undo.RegisterCompleteObjectUndo(targetTilemap, actionName);
#endif
    }
}
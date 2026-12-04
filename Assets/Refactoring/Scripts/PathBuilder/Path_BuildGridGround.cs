using UnityEngine;
using System;
using Unity.VisualScripting;
using System.Collections.Generic;

public class Path_BuildGrid : MonoBehaviour
{
    [SerializeField, Min(1f)] private int _cellSize;
    [SerializeField] private LayerMask _layer;

    [SerializeField] private List<GameObject> _groundCollection = new();

    public Vector3[][,] Grids;
    private int index = 0;
    private int _columns;
    private int _rows;

    private void Awake()
    {
        GroundCollector();        
    }    
    private void GroundCollector()
    {
        var objects = FindObjectsByType(typeof(GameObject), FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        GameObject gameObject;
        for (int i = 0; i < objects.Length; i++)
        {
            gameObject = (GameObject)objects[i].ConvertTo(typeof(GameObject));
            if ((1 << gameObject.layer) == _layer.value)
            {
                _groundCollection.Add(gameObject);
            }            
        }
        Grids = new Vector3[_groundCollection.Count][,];
        InitializeData();
    }
    private void InitializeData()
    {
        for (int i = 0; i < _groundCollection.Count; i++)
        {
            Bounds bounds = _groundCollection[i].GetComponent<Renderer>().bounds;
            Vector3 startPositon = new Vector3(bounds.min.x, bounds.min.y, bounds.min.z);
            int columns = Mathf.FloorToInt(bounds.size.x / _cellSize);
            int rows = Mathf.FloorToInt(bounds.size.z / _cellSize);
            
            if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns), columns, "Columns is must be non-negative count");
            if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows), rows, "Rows is must be non-negative count");
            
            Vector3[,] CellCords = new Vector3[columns, rows];
            BuildGrid(CellCords, startPositon, bounds, columns, rows);
        }
    }
    
    public void BuildGrid(Vector3[,] CellCordinates, Vector3 startPosition, Bounds bounds, int columns, int rows)
    {
        if (CellCordinates is null) throw new ArgumentNullException(nameof(CellCordinates));
        
        for (int x = 0; x < columns; x++)
        {
            for (int z = 0; z < rows; z++)
            {
                float worldX = startPosition.x + (x * _cellSize) + (_cellSize / 2);
                float worldZ = startPosition.z + (z * _cellSize) + (_cellSize / 2);
                float worldY = bounds.max.y;

                CellCordinates[x, z] = new(worldX, worldY, worldZ);
            }
        }
        Grids[index] = CellCordinates;
        index++;
    }
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (Grids == null) return;
        
        Gizmos.color = Color.cyan;

        foreach (var array in Grids)
        {
            for (int x = 0; x < _columns / array.Length; x++)
            {
                for (int z = 0; z < _rows / array.Length; z++)
                {
                    // -.2f дл€ того, чтобы €чейки сетки не прилипали друг к другу при отрисовке
                    Gizmos.DrawCube(array[x, z], new Vector3(_cellSize - .2f, /*_groundCollection[i].GetComponent<Renderer>().bounds*/, _cellSize - .2f));
                }
            }
            
        }                
    }
#endif
}

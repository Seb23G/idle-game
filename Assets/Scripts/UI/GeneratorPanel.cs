using UnityEngine;

/// <summary>
/// Side panel controller that spawns generator rows from a prefab.
/// Reads the GeneratorManager's Generators array and instantiates one GeneratorRowUI per type.
/// All updates are event-driven through GeneratorRowUI -- no Update() polling needed.
/// </summary>
public class GeneratorPanel : MonoBehaviour
{
    [SerializeField] private GeneratorRowUI rowPrefab;
    [SerializeField] private Transform contentParent; // Content object inside ScrollRect (has VerticalLayoutGroup)

    private GeneratorRowUI[] _rows;

    private void Start()
    {
        var generators = GeneratorManager.Instance.Generators;
        _rows = new GeneratorRowUI[generators.Length];

        for (int i = 0; i < generators.Length; i++)
        {
            var row = Instantiate(rowPrefab, contentParent);
            row.Setup(i, generators[i]);
            _rows[i] = row;
        }
    }
}

using UnityEngine;

public enum HexType
{
    Ocean,
    Grassland,
    Prairie,
    Savanna,
    Plain,
    Tundra,
    Desert,
    Swamp,
    Arctic,
    Hills,
    Mountains
}

public class Hex : MonoBehaviour
{
    [SerializeField] private int x;
    public int X { get { return x; } set { x = value; }  }

    [SerializeField] private int y;
    public int Y { get { return y; } set { y = value; } }

    [SerializeField] private Vector2 pos;
    public Vector2 Pos { get { return pos; } set { pos = value; } }

    [SerializeField] private HexType hexType = HexType.Plain;
    public HexType HexType { get { return hexType; } set { hexType = value; } }

    [Header("Basic")]
    [SerializeField] private SpriteRenderer terainSprite;

    [SerializeField] private SpriteRenderer forestSprite;

    [Header("Fog of War")]
    [SerializeField] private SpriteRenderer fogSprite;

    [SerializeField] private SpriteRenderer darkSprite;

    [Header("Town")]
    [SerializeField] private bool hasTown;
    public bool HasTown { get { return hasTown; } set { hasTown = value; } }

    [Header("River")]
    private bool hasRiver;
    public bool HasRiver { get { return hasRiver; } set { hasRiver = value; } }

    [Header("Forest")]
    private bool hasForest;
    public bool HasForest { get { return hasForest; } set { hasForest = value; } }

    [SerializeField] private int moveCost = 1;
    public int MoveCost { get { return moveCost; } }
}
using UnityEngine;
using UnityEngine.UI;

public class StudyGridCell : MonoBehaviour
{
    [SerializeField] private Image tileImage;
    [SerializeField] private Image iconImage;

    public Vector2Int Coord { get; private set; }

    private void Awake()
    {
        if (tileImage == null)
            tileImage = transform.Find("TileImage")?.GetComponent<Image>();

        if (iconImage == null)
            iconImage = transform.Find("IconImage")?.GetComponent<Image>();
    }

    public void Setup(Vector2Int coord, Sprite baseTileSprite)
    {
        Coord = coord;

        if (tileImage != null)
        {
            tileImage.sprite = baseTileSprite;
            tileImage.color = Color.white;
        }

        ClearIcon();
    }

    public void SetTileColor(Color color)
    {
        if (tileImage != null)
            tileImage.color = color;
    }

    public void SetTileSprite(Sprite sprite)
    {
        if (tileImage != null)
            tileImage.sprite = sprite;
    }

    public void SetIcon(Sprite sprite)
    {
        if (iconImage == null)
            return;

        iconImage.sprite = sprite;
        iconImage.enabled = sprite != null;
        iconImage.color = Color.white;
        iconImage.preserveAspect = false; // 타일에 꽉 차게
    }

    public void ClearIcon()
    {
        if (iconImage == null)
            return;

        iconImage.sprite = null;
        iconImage.enabled = false;
    }
}
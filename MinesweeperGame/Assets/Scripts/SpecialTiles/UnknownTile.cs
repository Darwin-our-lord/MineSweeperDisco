using UnityEngine;

public class UnknownTile : Tile
{
    [SerializeField] private Sprite unknownSprite;

    protected override void RefreshVisual()
    {
        Sprite s;

        if (!IsRevealed) s = IsFlagged ? flagSprite : hiddenSprite;
        else if (IsBomb) s = bombSprite;
        else s = unknownSprite;

        if (s == null)
        {
            Debug.LogWarning($"Tile at {GridPos} is missing a sprite for this state", this);
            return;
        }

        sr.sprite = s;
    }

}

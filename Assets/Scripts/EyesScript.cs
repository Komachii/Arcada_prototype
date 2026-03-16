using UnityEngine;

public class EyesScript : MonoBehaviour
{
    [SerializeField] Sprite[] sprites = new Sprite[9];
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] PlayerController playerController;
    public float idleThreshold = 0.01f;


    public void SetEyes(Vector2 dir)
    {
        if (sprites == null || sprites.Length < 9 || spriteRenderer == null)
            return;

        if (dir.sqrMagnitude < idleThreshold * idleThreshold)
        {
            spriteRenderer.sprite = sprites[0];
            return;
        }

        dir.Normalize();

        // 0° = East, 90° = North, 180° = West, 270° = South
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        angle = (angle + 360f) % 360f;

        // Quantize to nearest of 8 directions (each 45°)
        int sector = Mathf.FloorToInt((angle + 22.5f) / 45f) % 8;

        // Map sector (E, NE, N, NW, W, SW, S, SE) -> your sprite indices
        // sector: 0   1   2   3   4   5   6   7
        // dir:    E  NE   N  NW   W  SW   S  SE
        int[] sectorToSpriteIndex = { 3, 7, 2, 6, 1, 5, 4, 8 };

        spriteRenderer.sprite = sprites[sectorToSpriteIndex[sector]];
    }
}

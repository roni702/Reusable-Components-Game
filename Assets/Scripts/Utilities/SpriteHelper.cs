using UnityEngine;

public static class SpriteHelper
{
    public static Sprite CreateSquare(Color color)
    {
        var texture = new Texture2D(4, 4) { filterMode = FilterMode.Point };

        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = color;

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 4f);
    }

    public static Sprite CreateCircle(Color color)
    {
        const int resolution = 32;
        var texture = new Texture2D(resolution, resolution) { filterMode = FilterMode.Bilinear };

        float center = resolution / 2f;

        for (int x = 0; x < resolution; x++)
        {
            for (int y = 0; y < resolution; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), Vector2.one * center);
                texture.SetPixel(x, y, dist <= center ? color : Color.clear);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, resolution, resolution),
                             Vector2.one * 0.5f, resolution);
    }
}

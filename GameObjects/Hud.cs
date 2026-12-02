using Hands.Core;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Hands.GameObjects;

internal class Hud : IGameObject
{
    private const int Margin = 18;
    private const int SegmentSize = 12;
    private const int SegmentSpacing = 3;
    private const float TextScale = 0.75f;

    private readonly Player _player;
    private Texture2D _pixel;
    private SpriteFont _font;
    private int _health;

    public Hud(Player player)
    {
        _player = player;
    }

    public void LoadContent(ContentManager contentManager)
    {
        _font = contentManager.Load<SpriteFont>("File");
        _pixel = new Texture2D(Global.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        _health = _player.Health;
    }

    public void Update(GameTime gameTime)
    {
        _health = _player.Health;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        var barWidth = _player.MaxHealth * (SegmentSize + SegmentSpacing) - SegmentSpacing;
        var right = Global.Graphics.RenderWidth - Margin;
        var startX = right - barWidth;
        var labelSize = _font.MeasureString("HEALTH") * TextScale;
        var barY = Global.Graphics.RenderHeight - Margin - SegmentSize;
        var labelPosition = new Vector2(right - labelSize.X, barY - (int)(labelSize.Y) - 6);
        spriteBatch.DrawString(_font, "HEALTH", labelPosition, Color.White, 0f, Vector2.Zero, TextScale, SpriteEffects.None, 0f);
        for (var index = 0; index < _player.MaxHealth; index++)
        {
            var x = startX + index * (SegmentSize + SegmentSpacing);
            var segment = new Rectangle(x, barY, SegmentSize, SegmentSize);
            spriteBatch.Draw(_pixel, segment, new Color(75, 35, 35));

            if (index < _health)
            {
                var fill = new Rectangle(x + 1, barY + 1, SegmentSize - 2, SegmentSize - 2);
                spriteBatch.Draw(_pixel, fill, new Color(220, 55, 55));
            }
        }
    }
}

using System;
using Hands.Core;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Hands.GameObjects;

internal class AnnouncementManager : ILoadContent, IUpdate, IDraw
{
    private const float DurationSeconds = 3f;
    private const string FontAsset = "Announcement";

    private SpriteFont _font;
    private string _message;
    private float _elapsedSeconds;

    public void LoadContent(ContentManager contentManager)
    {
        _font = contentManager.Load<SpriteFont>(FontAsset);
    }

    public void Show(string message)
    {
        _message = message;
        _elapsedSeconds = 0f;
    }

    public void Update(GameTime gameTime)
    {
        if (_message == null)
            return;

        _elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (_elapsedSeconds >= DurationSeconds)
            _message = null;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (_message == null)
            return;

        var textSize = _font.MeasureString(_message);
        var position = new Vector2(
            (Global.Graphics.RenderWidth - textSize.X) / 2f,
            (Global.Graphics.RenderHeight - textSize.Y) / 2f);
        var alpha = 1f - (_elapsedSeconds / DurationSeconds);

        spriteBatch.DrawString(_font, _message, position, Color.White * alpha);
    }
}

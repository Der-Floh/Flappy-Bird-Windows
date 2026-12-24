namespace Flappy_Bird_Windows.Models;

internal abstract class GameObject
{
    private PointF _previousLocation;

    public RectangleF Bounds { get; private set; }

    public bool IsHeldByUser { get; set; }

    public void PlaceAt(RectangleF bounds)
    {
        Bounds = bounds;
        _previousLocation = bounds.Location;
    }

    public void MoveTo(float x, float y)
    {
        _previousLocation = Bounds.Location;
        Bounds = Bounds with { X = x, Y = y };
    }

    public PointF GetLocationBetweenTicks(float tickFraction) => new(
        _previousLocation.X + ((Bounds.X - _previousLocation.X) * tickFraction),
        _previousLocation.Y + ((Bounds.Y - _previousLocation.Y) * tickFraction));
}

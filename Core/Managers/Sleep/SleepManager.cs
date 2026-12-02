using Hands.GameObjects.Enemies.Turret;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hands.Core.Managers;
internal class SleepManager : IUpdate
{
    private List<ISleep> _register { get; set; } = [];
    private readonly object _lock = new();

    public void Register(ISleep target)
    {
        lock (_lock)
        {
            if (_register.Contains(target)) return;
            _register.Add(target);
        }
    }

    public void Unregister(ISleep target)
    {
        lock (_lock)
        {
            if (_register.Contains(target) == false) return;
            _register.Remove(target);
        }
    }

    public void Update(GameTime gameTime)
    {
        lock (_lock)
        {
            foreach (var target in _register)
            {
                if (target == null) continue;
                float distanceToPlayer = Math.Abs(target.Center.Y - Global.World.Player.Center.Y);
                //System.Diagnostics.Debug.WriteLine($"Distance to Player: {distanceToPlayer} - Target: {target.GetType().Name}");
                if (distanceToPlayer > target.WakeDistance)
                {
                    if (!target.IsAsleep)
                        target.OnSleep();
                }
                else // distanceToPlayer <= target.TriggerDistance
                {
                    if (target.IsAsleep)
                        target.OnSisterAwake();
                }
            }
        }
    }

}

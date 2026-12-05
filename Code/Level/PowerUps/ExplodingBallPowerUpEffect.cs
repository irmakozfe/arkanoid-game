using GArkanoid.Entities;
using Godot;

namespace Garkanoid.PowerUps
{
    [GlobalClass]
    public partial class ExplodingBallPowerUpEffect : PowerUpEffect
    {
        public override PowerUpType PowerUpType => PowerUpType.ExplodingBall;

        public ExplodingBallPowerUpEffect()
        {
            Duration = 5f;
        }

        public override void Activate()
        {
            base.Activate();
            if (Level.Current?.Ball != null) Level.Current.Ball.IsExploadingBallActive= true;   

        }


        public override void Deactivate()
        {
            base.Deactivate();
            if (Level.Current?.Ball != null) Level.Current.Ball.IsExploadingBallActive = false; 

        }


    }
}
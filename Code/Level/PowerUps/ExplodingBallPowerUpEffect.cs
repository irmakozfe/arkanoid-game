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
            Level.Current.Ball.Modulate = new Color(1f, 0.4f, 0.2f);  
 

        }


        public override void Deactivate()
        {
            base.Deactivate();
            if (Level.Current?.Ball != null) Level.Current.Ball.IsExploadingBallActive = false; 
            Level.Current.Ball.Modulate = Colors.White;                // ← ekle

        }


    }
}

using System;
using System.Diagnostics;

namespace SE456
{
    class MoveCommand : Command
    {
        public MoveCommand(GameObject Grid)
        {
            pGrid = (AlienGrid)Grid;
            this.delta = 4.0f;
            this.cnt = 0;

        }



        public override void Execute(float deltaTime)
        {
            pGrid.HorizontalMove(delta);
            cnt += delta;
            if (cnt >= 50.0f || cnt <= -50)
            {
                delta *= -1.0f;


                // move down on direction change
                pGrid.VerticalMove(-20.0f);

            }
            // Add itself back to timer
            TimerEventMan.Add(TimerEvent.Name.Movement, this, deltaTime);
        }

        // Data: ---------------
        private AlienGrid pGrid;
        private float cnt;
        private float delta;
    }
}
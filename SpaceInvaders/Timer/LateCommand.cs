using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SE456
{
    public class LateCommand : Command
    {
        public LateCommand() 
        { 
        }

        public override void Execute(float deltaTime)
        {
            Debug.WriteLine("---LATE COMMAND---");
        }
    }
}

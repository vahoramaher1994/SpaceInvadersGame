//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;
using System.Reflection;


namespace SE456
{
    public class AlienSquid : AlienCategory
    {
        public AlienSquid(SpriteGame.Name spriteName, float posX, float posY)
        : base(GameObject.Name.Squid, spriteName, posX, posY)
        {
        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an GreenBird
            // Call the appropriate collision reaction            
            other.VisitSquid(this);
        }

       
             public override void VisitMissile(Missile m)
        {
            // Missile vs AlienGrid
            ColPair pColPair = ColPairMan.GetActiveColPair();
            pColPair.SetCollision(m, this);
            pColPair.NotifyListeners();
        }

        
        //public override void VisitMissileGroup(MissileGroup m)
        //{
        //    // AlienGroup vs MissileGroup
        //    Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

        //    // MissileGroup vs Columns
        //    GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(m);
        //    ColPair.Collide(pGameObj, this);
        //}
        public override void Update()
        {
            //   Debug.WriteLine("update: {0}", this);
            base.Update();
        }

        // Data: ---------------

    }
}

// --- End of File ---

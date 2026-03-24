//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class MissileGroup : Composite
    {
        public MissileGroup()
            : base()
        {
            this.name = Name.MissileGroup;

            this.poColObj.pColSprite.SetColor(0, 0, 1);
        }

        ~MissileGroup()
        {

        }
        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Missile
            // Call the appropriate collision reaction            
            other.VisitMissileGroup(this);
        }

        //public override void VisitMissile(Missile m)
        //{
        //    // AlienGrid vs Missile
        //    Debug.WriteLine("         collide:  {0} <-> {1}", m.name, this.name);

        //    // Delegate to children
        //    GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(this);
        //    if (pGameObj != null)
        //    {
        //        ColPair.Collide(m, pGameObj);
        //    }
        //}

        public override void Update()
        {

            //Debug.WriteLine("update: {0}", this);
          

            // proof its working
            this.poColObj.poColRect.width -= 40.0f;
           // Go to first child
            base.BaseUpdateBoundingBox(this);
            base.Update();
        }
        

      



        // Data: ---------------


    }
}

// --- End of File ---


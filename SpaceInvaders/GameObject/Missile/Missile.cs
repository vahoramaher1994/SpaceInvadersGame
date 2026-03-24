//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class Missile : MissileCategory
    {
        public Missile(SpriteGame.Name spriteName, float posX, float posY)
            : base(GameObject.Name.Missile, spriteName, posX, posY)
        {
            this.x = posX;
            this.y = posY;

            this.delta = 9.0f;

            this.poColObj.pColSprite.SetColor(1, 1, 0);

            this.poColObj.poColRect.Set(posX, posY, 3, 12);
        }
        public void Resurrect(float posX, float posY)
        {
            this.x = posX;
            this.y = posY;
            this.delta = 9.0f;

            base.Resurrect();
            this.poColObj.pColSprite.SetColor(1, 1, 0);
            this.poColObj.poColRect.Set(posX, posY, 3, 12);
        }

        public override void Update()
        {
            base.Update();
            this.y += delta;
        }

        ~Missile()
        {

        }


        public override void Remove()
        {
            // Since the Root object is being drawn
            // 1st set its size to zero
            this.poColObj.poColRect.Set(0, 0, 0, 0);
            base.Update();

            // Update the parent (missile root)
            GameObject pParent = (GameObject)this.pParent;
            pParent.Update();

            // Now remove it
            base.Remove();
        }

        public override void Accept(ColVisitor other)
        {
            // Important: at this point we have an Missile
            // Call the appropriate collision reaction            
            other.VisitMissile(this);
        }

        public void SetPos(float xPos, float yPos)
        {
            this.x = xPos;
            this.y = yPos;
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
        public override void VisitWallTop(WallTop w)
        {
            Debug.WriteLine("Missile collided with top wall");

            // Notify collision system about the collision
            ColPair pColPair = ColPairMan.GetActiveColPair();
            Debug.Assert(pColPair != null);

            pColPair.SetCollision(this, w);
            pColPair.NotifyListeners();
        }

        public override void VisitCrab(AlienCrab a)
        {
            //Debug.WriteLine("Missile collided with crab alien");

            //// Notify collision system about the collision
            //ColPair pColPair = ColPairMan.GetActiveColPair();
            //Debug.Assert(pColPair != null);

            //pColPair.SetCollision(a, this);
            //pColPair.NotifyListeners();
            ColPair.Collide(a, this);
        }

        public override void VisitSquid(AlienSquid a)
        {
            //Debug.WriteLine("Missile collided with squid alien");

            //// Notify collision system about the collision
            //ColPair pColPair = ColPairMan.GetActiveColPair();
            //Debug.Assert(pColPair != null);

            //pColPair.SetCollision(a, this);
            //pColPair.NotifyListeners();
            ColPair.Collide(a, this);
        }

        public override void VisitOctopus(AlienOctopus a)
        {
            //Debug.WriteLine("Missile collided with octopus alien");

            //// Notify collision system about the collision
            //ColPair pColPair = ColPairMan.GetActiveColPair();
            //Debug.Assert(pColPair != null);

            //pColPair.SetCollision(a, this);
            //pColPair.NotifyListeners();
            ColPair.Collide(a, this);
        }

        public override void VisitGrid(AlienGrid g)
        {
        //    Debug.WriteLine("Missile collided with alien grid");

        //    // Check if the grid has any children before proceeding
        //    GameObject pChild = (GameObject)IteratorForwardComposite.GetChild(g);
        //    if (pChild != null)
        //    {
        //        // Handle collision with grid by delegating to its children
        //        ColPair.Collide(this, pChild);
        //    }
        //    else
        //    {
        //        // If grid has no children, notify collision system directly
        //        ColPair pColPair = ColPairMan.GetActiveColPair();
        //        if (pColPair != null)
        //        {
        //            pColPair.SetCollision(this, g);
        //            pColPair.NotifyListeners();
        //        
        Debug.WriteLine("Missile collided with alien grid");

            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(g);
        ColPair.Collide(pGameObj, this);
        } 

        

        public override void VisitRoot(AlienRoot a)
        {
            Debug.WriteLine("Missile collided with alien grid");

            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(a);
            ColPair.Collide(pGameObj, this);

        }
        public override void VisitColumn(AlienColumn c)
        {
            Debug.WriteLine("Missile collided with alien grid");

            GameObject pGameObj = (GameObject)IteratorForwardComposite.GetChild(c);
            ColPair.Collide(pGameObj, this);
        }

        // Data -------------------------------------
        public float delta;
    }
}

// --- End of File ---

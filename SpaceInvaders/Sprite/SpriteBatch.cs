//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 
using System;
using System.Diagnostics;

namespace SE456
{
    public class SpriteBatch : DLink
    {
        //------------------------------------
        // Enum
        //------------------------------------
        public enum Name
        {
            
            Misc,
            PacMan,
            AngryBirds,
            Texts,
            Boxes,
            Birds,
            Shields,
            ReserveShip,
            SpaceInvaders,
            Uninitialized
        }


        //------------------------------------
        // Constructors
        //------------------------------------
        public SpriteBatch()
            : base()
        {
            this.DrawEnable = true;
            this.mName = SpriteBatch.Name.Uninitialized;
            this.priority = 0;
            this.poSpriteNodeMan = new SpriteNodeMan();  
            Debug.Assert(this.poSpriteNodeMan != null);
        }

        //------------------------------------
        // Methods
        //------------------------------------
        public void Set(SpriteBatch.Name _name, int _priority, int _reserveNum = 3, int _reserveGrow = 1)
        {
            Debug.Assert(_name != SpriteBatch.Name.Uninitialized);
            Debug.Assert(_priority >= 0);
            this.DrawEnable = true;
            this.mName = _name;
            this.priority = _priority;
            this.poSpriteNodeMan.Set(_name, _reserveNum, _reserveGrow);

        }
       
        public void SetName(SpriteBatch.Name _name)
        {
            this.mName = _name;
        }

        public SpriteNodeMan GetSpriteNodeMan()
        {
            return this.poSpriteNodeMan;
        }

        public SpriteNode Attach(GameObject pGameObj)
        {
            Debug.Assert(pGameObj != null);
            SpriteNode pNode = this.poSpriteNodeMan.Attach(pGameObj.pSpriteProxy);


            // Initialize SpriteBatchNode
            pNode.Set(pGameObj.pSpriteProxy, this.poSpriteNodeMan);

            // Back pointer
            this.poSpriteNodeMan.SetSpriteBatch(this);

            return pNode;
        }

        public SpriteNode Attach(SpriteBase _pNode)
        {
            SpriteNode pNode = this.poSpriteNodeMan.Attach(_pNode);

            // Initialize SpriteBatchNode
            pNode.Set(_pNode, this.poSpriteNodeMan);

            // Back pointer
            this.poSpriteNodeMan.SetSpriteBatch(this);

            return pNode;
        }
        public void SetPriority(int _priority)
        {
            Debug.Assert(_priority >= 0);
            this.priority = _priority;
        }

        override public int GetPriority()
        {
            return this.priority;
        }

        public void Enable()
        {
            this.bEnable = true; 
        }

        public void Disable()
        {
            this.bEnable = false;
        }

        //------------------------------------
        // Override
        //------------------------------------
        override public Enum GetName()
        {
            return this.mName;
        }
        override public void Wash()
        {
            this.DrawEnable = true;
            this.mName = Name.Uninitialized;
            
            base.baseWash();
        }
        override public void Dump()
        {
            // we are using HASH code as its unique identifier 
            Debug.WriteLine("   {0} ({1})", this.GetName(), this.GetHashCode());

            // Data:
            Debug.WriteLine("   Name: {0} ({1})", this.GetName(), this.GetHashCode());

            base.baseDump();
        }
        public void SetDrawEnable(bool status)
        {
            this.DrawEnable = status;
        }
        public bool GetDrawEnable()
        {
            return this.DrawEnable;
        }
        //------------------------------------
        // Data
        //------------------------------------
        public Name mName;
        public int priority;
        private readonly SpriteNodeMan poSpriteNodeMan;
        public bool bEnable = true;
        private bool DrawEnable;
    }
}

// --- End of File ---

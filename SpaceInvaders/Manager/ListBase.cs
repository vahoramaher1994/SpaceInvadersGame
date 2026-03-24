//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;

namespace SE456
{
    public abstract class ListBase
    {
        abstract public void AddToFront(NodeBase pNode);
        abstract public void Remove(NodeBase pNode);
        abstract public NodeBase RemoveFromFront();
        abstract public Iterator GetIterator();

        public virtual void InsertWithPriority(NodeBase pNode)
        {
            Debug.Assert(false);
        }
        public virtual void InsertSortedTimerEvents(NodeBase _pNode)
        {
            Debug.Assert(false);
        }
    }
}

// --- End of File ---

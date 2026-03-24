//-----------------------------------------------------------------------------
// Copyright 2025, Ed Keenan, all rights reserved.
//----------------------------------------------------------------------------- 

using System;
using System.Diagnostics;
using IrrKlang;

namespace SE456
{
    class SoundCommand : Command
    {
        public SoundCommand(IrrKlang.ISoundEngine sound, IrrKlang.ISoundSource _a, IrrKlang.ISoundSource _b, IrrKlang.ISoundSource _c, IrrKlang.ISoundSource _d)
        {

            //need to keep iterator for state
            this.sound = sound;
            Debug.Assert(this.sound != null);
            
            this.a = _a;
            this.b = _b;
            this.c = _c;
            this.d = _d;
            this.count = 0;
        }

        public override void Execute(float deltaTime)
        {
            Debug.WriteLine("SndCmd c : {0}", count);
            SoundCommand.CurrentSoundIndex = count;
            SoundCommand.SoundPlayCount++;
            sound.SoundVolume = 0.2f;
            switch (count)
            {
                case 0:
                    sound.Play2D(a, false, false, false);
                    break;
                case 1:
                    sound.Play2D(b, false, false, false);
                    break;
                case 2:
                    sound.Play2D(c, false, false, false);
                    break;
                case 3:
                    sound.Play2D(d, false, false, false);
                    break;
                default:
                    Debug.Assert(false);
                    break;
            }

            this.count++;
            if (count > 3)
            {
                this.count = 0;
            }

            TimerEventMan.Add(TimerEvent.Name.Sound, this, deltaTime);
            }

        // Data: ---------------
        //private SpriteGame pSprite;
        //private DLinkMan poDLinkMan;
        //private Iterator pIt;
        IrrKlang.ISoundSource a;
        IrrKlang.ISoundSource b;
        IrrKlang.ISoundSource c;
        IrrKlang.ISoundSource d;
        IrrKlang.ISoundEngine sound;
        private int count;
        public static int CurrentSoundIndex ;
        public static int SoundPlayCount = 0;
    }

}

// --- End of File ---


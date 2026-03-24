using System;
using System.Diagnostics;

namespace SE456
{
    public class ScenePlay : SceneState
    {
        IrrKlang.ISoundEngine sndEngine = null;
        public ScenePlay()
        {
            this.Initialize();
        }
       

        public override void Initialize()

        {

            //------------------------------------------------------
            // Sounds
            //------------------------------------------------------
            
            // start up the engine
            sndEngine = new IrrKlang.ISoundEngine();
            IrrKlang.ISoundSource pSndVader0 = sndEngine.AddSoundSourceFromFile("fastinvader1.wav");
            IrrKlang.ISoundSource pSndVader1 = sndEngine.AddSoundSourceFromFile("fastinvader2.wav");
            IrrKlang.ISoundSource pSndVader2 = sndEngine.AddSoundSourceFromFile("fastinvader3.wav");
            IrrKlang.ISoundSource pSndVader3 = sndEngine.AddSoundSourceFromFile("fastinvader4.wav");
            pSndVader0.DefaultVolume = 0.0f;
            IrrKlang.ISound pSnd = sndEngine.Play2D(pSndVader0, false, false, false);
            pSndVader0.DefaultVolume = 1.0f;
            pSndVader2.DefaultVolume = 1.0f;
            pSndVader3.DefaultVolume = 1.0f;

            //-----------------------------------
            // Load the Textures
            //-----------------------------------

            TextureMan.Add(Texture.Name.SpaceInvaders, "SpaceInvaders_ROM.t.azul");
            TextureMan.Add(Texture.Name.Shields, "Birds_N_Shield.t.azul");
            this.poFontMan = new FontMan(3, 1);
            FontMan.SetActive(this.poFontMan);
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 65, Texture.Name.SpaceInvaders, 3, 36, 5, 8); // .A
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 66, Texture.Name.SpaceInvaders, 11, 36, 5, 8); // .B
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 67, Texture.Name.SpaceInvaders, 19, 36, 5, 8); // .C
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 68, Texture.Name.SpaceInvaders, 27, 36, 5, 8); // .D
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 69, Texture.Name.SpaceInvaders, 35, 36, 5, 8); // .E
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 70, Texture.Name.SpaceInvaders, 43, 36, 5, 8); // .F
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 71, Texture.Name.SpaceInvaders, 51, 36, 5, 8); // .G
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 72, Texture.Name.SpaceInvaders, 59, 36, 5, 8); // .H
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 73, Texture.Name.SpaceInvaders, 67, 36, 5, 8); // .I
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 74, Texture.Name.SpaceInvaders, 75, 36, 5, 8); // .J
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 75, Texture.Name.SpaceInvaders, 83, 36, 5, 8); // .K
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 76, Texture.Name.SpaceInvaders, 91, 36, 5, 8); // .L
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 77, Texture.Name.SpaceInvaders, 99, 36, 5, 8); // .M
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 78, Texture.Name.SpaceInvaders, 3, 46, 5, 8); // .N
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 79, Texture.Name.SpaceInvaders, 11, 46, 5, 8); // .O
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 80, Texture.Name.SpaceInvaders, 19, 46, 5, 8); // .P
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 81, Texture.Name.SpaceInvaders, 27, 46, 5, 8); // .Q
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 82, Texture.Name.SpaceInvaders, 35, 46, 5, 8); // .R
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 83, Texture.Name.SpaceInvaders, 43, 46, 5, 8); // .S
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 84, Texture.Name.SpaceInvaders, 51, 46, 5, 8); // .T
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 85, Texture.Name.SpaceInvaders, 59, 46, 5, 8); // .U
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 86, Texture.Name.SpaceInvaders, 67, 46, 5, 8); // .V
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 87, Texture.Name.SpaceInvaders, 75, 46, 5, 8); // .W
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 88, Texture.Name.SpaceInvaders, 83, 46, 5, 8); // .X
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 89, Texture.Name.SpaceInvaders, 91, 46, 5, 8); // .Y
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 90, Texture.Name.SpaceInvaders, 99, 46, 5, 8); // .Z
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 48, Texture.Name.SpaceInvaders, 3, 56, 5, 8); // 0
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 49, Texture.Name.SpaceInvaders, 11, 56, 5, 8); // 1
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 50, Texture.Name.SpaceInvaders, 19, 56, 5, 8); // 2
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 51, Texture.Name.SpaceInvaders, 27, 56, 5, 8); // 3
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 52, Texture.Name.SpaceInvaders, 35, 56, 5, 8); // 4
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 53, Texture.Name.SpaceInvaders, 43, 56, 5, 8); // 5
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 54, Texture.Name.SpaceInvaders, 51, 56, 5, 8); // 6
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 55, Texture.Name.SpaceInvaders, 59, 56, 5, 8); // 7
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 56, Texture.Name.SpaceInvaders, 67, 56, 5, 8); // 8
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 57, Texture.Name.SpaceInvaders, 75, 56, 5, 8); // 9
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 60, Texture.Name.SpaceInvaders, 83, 56, 5, 8); // <
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 62, Texture.Name.SpaceInvaders, 91, 56, 5, 8); // >
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 32, Texture.Name.SpaceInvaders, 99, 56, 1, 8); // Space
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 61, Texture.Name.SpaceInvaders, 107, 56, 5, 8); // =
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 42, Texture.Name.SpaceInvaders, 115, 56, 5, 8); // *
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 63, Texture.Name.SpaceInvaders, 123, 56, 5, 8); // ?
            GlyphMan.Add(Glyph.Name.SpaceInvaders, 45, Texture.Name.SpaceInvaders, 131, 56, 5, 8); // -

            //-----------------------------------
            // Create Images
            //-----------------------------------

            //----------SpaceInvaders---------

            ImageMan.Add(Image.Name.Squid, Texture.Name.SpaceInvaders, 72, 3, 8, 8);
            ImageMan.Add(Image.Name.Squid2, Texture.Name.SpaceInvaders, 61, 3, 8, 8);
            ImageMan.Add(Image.Name.Crab, Texture.Name.SpaceInvaders, 33, 3, 11, 8);
            ImageMan.Add(Image.Name.Crab2, Texture.Name.SpaceInvaders, 47, 3, 11, 8);
            ImageMan.Add(Image.Name.Octopus, Texture.Name.SpaceInvaders, 3, 3, 12, 8);
            ImageMan.Add(Image.Name.Octopus2, Texture.Name.SpaceInvaders, 18, 3, 12, 8);
            ImageMan.Add(Image.Name.Octopus2, Texture.Name.SpaceInvaders, 18, 3, 12, 8);
            ImageMan.Add(Image.Name.Missile, Texture.Name.SpaceInvaders, 3, 29, 1, 4);
            ImageMan.Add(Image.Name.Ship, Texture.Name.SpaceInvaders, 3, 14, 13, 8);
            //ImageMan.Add(Image.Name.Wall, Texture.Name.Birds, 40, 185, 20, 10);
            ImageMan.Add(Image.Name.BombStraight, Texture.Name.Shields, 111, 101, 5, 49);
            ImageMan.Add(Image.Name.BombZigZag, Texture.Name.Shields, 132, 100, 20, 50);
            ImageMan.Add(Image.Name.BombDagger, Texture.Name.Shields, 219, 103, 19, 47);
            ImageMan.Add(Image.Name.Brick, Texture.Name.Shields, 20, 210, 10, 5);
            ImageMan.Add(Image.Name.BrickLeft_Top0, Texture.Name.Shields, 15, 180, 10, 5);
            ImageMan.Add(Image.Name.BrickLeft_Top1, Texture.Name.Shields, 15, 185, 10, 5);
            ImageMan.Add(Image.Name.BrickLeft_Bottom, Texture.Name.Shields, 35, 215, 10, 5);
            ImageMan.Add(Image.Name.BrickRight_Top0, Texture.Name.Shields, 75, 180, 10, 5);
            ImageMan.Add(Image.Name.BrickRight_Top1, Texture.Name.Shields, 75, 185, 10, 5);
            ImageMan.Add(Image.Name.BrickRight_Bottom, Texture.Name.Shields, 55, 215, 10, 5);

            //--------------------------------------------------------------------------------------------------------
            // Create Sprites
            //---------------------------------------------------------------------------------------------------------

            // --- BoxSprites ---

            SpriteBoxMan.Add(SpriteBox.Name.Box1, 550.0f, 500.0f, 50.0f, 150.0f, new Azul.Color(1.0f, 1.0f, 1.0f, 1.0f));
            SpriteBoxMan.Add(SpriteBox.Name.Box2, 550.0f, 100.0f, 50.0f, 100.0f);

            //-------------SpaceInvaders------------------------------------------------------------------------------
            SpriteGameMan.Add(SpriteGame.Name.Squid, Image.Name.Squid, 86, 500, 24, 25);
            SpriteGameMan.Add(SpriteGame.Name.Crab, Image.Name.Crab, 86, 400, 28, 25);
            SpriteGameMan.Add(SpriteGame.Name.Octopus, Image.Name.Octopus, 86, 300, 36, 25);
            SpriteGameMan.Add(SpriteGame.Name.Missile, Image.Name.Missile, 0, 0, 5, 10);
            SpriteGameMan.Add(SpriteGame.Name.Ship, Image.Name.Ship, 336, 100, 39, 24);
            SpriteGame pShip1 = SpriteGameMan.Add(SpriteGame.Name.ReserveShip, Image.Name.Ship, 88, 33, 39, 24, new Azul.Color(0.0f, 1.0f, 0.0f, 1.0f));
            SpriteGame pShip2 = SpriteGameMan.Add(SpriteGame.Name.ReserveShip, Image.Name.Ship, 133, 33, 39, 24, new Azul.Color(0.0f, 1.0f, 0.0f, 1.0f));
            SpriteGame pShip3 = SpriteGameMan.Add(SpriteGame.Name.ReserveShip, Image.Name.Ship, 178, 33, 39, 24, new Azul.Color(0.0f, 1.0f, 0.0f, 1.0f));
            SpriteGameMan.Add(SpriteGame.Name.Brick, Image.Name.Brick, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_LeftTop0, Image.Name.BrickLeft_Top0, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_LeftTop1, Image.Name.BrickLeft_Top1, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_LeftBottom, Image.Name.BrickLeft_Bottom, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_RightTop0, Image.Name.BrickRight_Top0, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_RightTop1, Image.Name.BrickRight_Top1, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.Brick_RightBottom, Image.Name.BrickRight_Bottom, 50, 25, 10, 5);
            SpriteGameMan.Add(SpriteGame.Name.BombZigZag, Image.Name.BombZigZag, 200, 200, 20, 60);
            SpriteGameMan.Add(SpriteGame.Name.BombStraight, Image.Name.BombStraight, 100, 100, 5, 50);
            SpriteGameMan.Add(SpriteGame.Name.BombDagger, Image.Name.BombDagger, 100, 100, 20, 60);
            //-------------------------------------------------------
            // Create SpriteBatch
            //-------------------------------------------------------
            this.poSpriteBatchMan = new SpriteBatchMan(3, 1);
            SpriteBatchMan.SetActive(this.poSpriteBatchMan);
            SpriteBatch pSB_Texts = SpriteBatchMan.Add(SpriteBatch.Name.Texts, 10);
            SpriteBatch pSB_SpaceInvaders = SpriteBatchMan.Add(SpriteBatch.Name.SpaceInvaders, 25);
            SpriteBatch pSB_Shields = SpriteBatchMan.Add(SpriteBatch.Name.Shields, 34);
            SpriteBatch pSB_Boxes = SpriteBatchMan.Add(SpriteBatch.Name.Boxes, 100);
            //SpriteBatch ReserveShips = SpriteBatchMan.Add(SpriteBatch.Name.ReserveShip,25);
            //-------------------------------------------------------
            // Input
            //-------------------------------------------------------

            InputSubject pInputSubject;
            pInputSubject = InputMan.GetArrowRightSubject();
            pInputSubject.Attach(new MoveRightObserver());

            pInputSubject = InputMan.GetArrowLeftSubject();
            pInputSubject.Attach(new MoveLeftObserver());

            pInputSubject = InputMan.GetSpaceSubject();
            pInputSubject.Attach(new ShootObserver());

            Simulation.SetState(Simulation.State.Realtime);
            // -------------------------------------------------------
            // Create Font
            //-------------------------------------------------------
            Font pFont;
            pFont = FontMan.Add(Font.Name.Score1, SpriteBatch.Name.Texts, "S C O R E   < 1 >", Glyph.Name.SpaceInvaders, 26, 740);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.HiScore, SpriteBatch.Name.Texts, "H I - S C O R E", Glyph.Name.SpaceInvaders, 265, 740);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.Score2, SpriteBatch.Name.Texts, "S C O R E   < 2 >", Glyph.Name.SpaceInvaders, 503, 740);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.WAV, SpriteBatch.Name.Texts, "1 - W A V E", Glyph.Name.SpaceInvaders, 52, 700);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.year, SpriteBatch.Name.Texts, "1 9 7 9", Glyph.Name.SpaceInvaders, 302, 700);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.zero, SpriteBatch.Name.Texts, "0", Glyph.Name.SpaceInvaders, 557, 700);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.three, SpriteBatch.Name.Texts, "3", Glyph.Name.SpaceInvaders, 25, 30);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.credits, SpriteBatch.Name.Texts, "C R E D I T", Glyph.Name.SpaceInvaders, 485, 30);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;

            pFont = FontMan.Add(Font.Name.zerozero, SpriteBatch.Name.Texts, "0 0", Glyph.Name.SpaceInvaders, 608, 30);
            pFont.poSpriteFont.sx = 3.0f;
            pFont.poSpriteFont.sy = 3.0f;
            //---------------------------------------------------------------------------------------------------------
            // Create Walls
            //---------------------------------------------------------------------------------------------------------

            // Wall Root
            WallGroup pWallGroup = new WallGroup(GameObject.Name.WallGroup, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            pWallGroup.ActivateSprite(pSB_SpaceInvaders);
            pWallGroup.ActivateCollisionSprite(pSB_Boxes);

            WallRight pWallRight = new WallRight(GameObject.Name.WallRight, SpriteGame.Name.NullObject, 660, 350, 25, 585);
            pWallRight.ActivateCollisionSprite(pSB_Boxes);

            WallLeft pWallLeft = new WallLeft(GameObject.Name.WallLeft, SpriteGame.Name.NullObject, 15, 350, 25, 585);
            pWallLeft.ActivateCollisionSprite(pSB_Boxes);

            WallTop pWallTop = new WallTop(GameObject.Name.WallTop, SpriteGame.Name.NullObject, 340, 720, 672, 103);
            pWallTop.ActivateCollisionSprite(pSB_Boxes);

            WallBottom pWallBottom = new WallBottom(GameObject.Name.WallBottom, SpriteGame.Name.NullObject, 340, 50, 672, 3);
            pWallBottom.ActivateCollisionSprite(pSB_Boxes);

            // Add to the composite the children
            pWallGroup.Add(pWallRight);
            pWallGroup.Add(pWallLeft);
            pWallGroup.Add(pWallTop);
            pWallGroup.Add(pWallBottom);

            GameObjectNodeMan.Attach(pWallGroup);

            //---------------------------------------------------------------------------------------------------------
            // Bumper
            //---------------------------------------------------------------------------------------------------------

            BumperRoot pBumperRoot = new BumperRoot(GameObject.Name.BumperRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            pBumperRoot.ActivateSprite(pSB_Boxes);

            BumperRight pBumperRight = new BumperRight(GameObject.Name.BumperRight, SpriteGame.Name.NullObject, 650, 100, 50, 100);
            pBumperRight.ActivateCollisionSprite(pSB_Boxes);

            BumperLeft pBumperLeft = new BumperLeft(GameObject.Name.BumperLeft, SpriteGame.Name.NullObject, 20, 100, 50, 100);
            pBumperLeft.ActivateCollisionSprite(pSB_Boxes);

            // Add to the composite the children
            pBumperRoot.Add(pBumperRight);
            pBumperRoot.Add(pBumperLeft);

            GameObjectNodeMan.Attach(pBumperRoot);
            //---------------------------------------------------------------------------------------------------------
            // Missile
            //---------------------------------------------------------------------------------------------------------

            // Missile Root
            MissileGroup pMissileGroup = new MissileGroup();
            pMissileGroup.ActivateSprite(pSB_SpaceInvaders);
            pMissileGroup.ActivateCollisionSprite(pSB_Boxes);

            GameObjectNodeMan.Attach(pMissileGroup);
            //---------------------------------------------------------------------------------------------------------
            // Bomb
            //---------------------------------------------------------------------------------------------------------

            BombRoot pBombRoot = new BombRoot(GameObject.Name.BombRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            pBombRoot.ActivateCollisionSprite(pSB_Boxes);

            GameObjectNodeMan.Attach(pBombRoot);

            //---------------------------------------------------------------------------------------------------------
            // Ship
            //---------------------------------------------------------------------------------------------------------

            ShipRoot pShipRoot = new ShipRoot(GameObject.Name.ShipRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            GameObjectNodeMan.Attach(pShipRoot);
            
            ShipMan.Create();
            pSB_SpaceInvaders.Attach(pShip1);
            pSB_SpaceInvaders.Attach(pShip2);
            pSB_SpaceInvaders.Attach(pShip3);

            //---------------------------------------------------------------------------------------------------------
            // Shield 
            //---------------------------------------------------------------------------------------------------------

           
            ShieldRoot pShield = new ShieldRoot(GameObject.Name.ShieldRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            GameObject pShieldRoot1 = ShieldFactory.CreateSingleShield(130.0f, 180.0f);
            GameObject pShieldRoot2 = ShieldFactory.CreateSingleShield(260.0f, 180.0f);
            GameObject pShieldRoot3 = ShieldFactory.CreateSingleShield(390.0f, 180.0f);
            GameObject pShieldRoot4 = ShieldFactory.CreateSingleShield(520.0f, 180.0f);


            //-------------------------------------------------------
            // Create Aliens
            //-------------------------------------------------------
            GameObject pGrid = null;
            AlienFactory BF = new AlienFactory(SpriteBatch.Name.SpaceInvaders, SpriteBatch.Name.Boxes);
            AlienRoot pAlienRoot = new AlienRoot(GameObject.Name.AlienRoot, SpriteGame.Name.NullObject, 0.0f, 0.0f);
            pGrid = BF.Create(GameObject.Name.AlienGrid, AlienCategory.Type.Grid);
            pAlienRoot.ActivateCollisionSprite(pSB_Boxes);
            pAlienRoot.Add(pGrid);
            // Create alien columns and aliens
            for (int i = 0; i < 11; i++)
            {
                GameObject pCol = BF.Create(GameObject.Name.AlienColumn_0 + i, AlienCategory.Type.Column);
                pGrid.Add(pCol);
                pCol.ActivateCollisionSprite(pSB_Boxes);

                // Create aliens in column (5 aliens per column)
                GameObject pGameObj = BF.Create(GameObject.Name.Squid, AlienCategory.Type.Squid, 86.0f + 50 * i, 600.0f);
                pCol.Add(pGameObj);

                pGameObj = BF.Create(GameObject.Name.Crab, AlienCategory.Type.Crab, 86.0f + 50 * i, 550.0f);
                pCol.Add(pGameObj);

                pGameObj = BF.Create(GameObject.Name.Crab, AlienCategory.Type.Crab, 86.0f + 50 * i, 500.0f);
                pCol.Add(pGameObj);

                pGameObj = BF.Create(GameObject.Name.Octopus, AlienCategory.Type.Octopus, 86.0f + 50 * i, 450.0f);
                pCol.Add(pGameObj);

                pGameObj = BF.Create(GameObject.Name.Octopus, AlienCategory.Type.Octopus, 86.0f + 50 * i, 400.0f);
                pCol.Add(pGameObj);
            }

            GameObjectNodeMan.Attach(pAlienRoot);

            //---------------------------------------------------------------------------------------------------------
            // Timer
            //---------------------------------------------------------------------------------------------------------
            // Long Term New (LTN)
            // Ownership: AnimationCommand (responsible for managing and reusing animations)

            AnimationCommand pSpriteAnimSquid = new AnimationCommand(SpriteGame.Name.Squid);
            AnimationCommand pSpriteAnimCrab = new AnimationCommand(SpriteGame.Name.Crab);
            AnimationCommand pSpriteAnimOctopus = new AnimationCommand(SpriteGame.Name.Octopus);

            SoundCommand pSound = new SoundCommand(sndEngine, pSndVader0, pSndVader1, pSndVader2, pSndVader3);
            TimerEventMan.Add(TimerEvent.Name.Sound, pSound, 0.7f);
          
            Font pFontzero = FontMan.Find(Font.Name.zero);
            Debug.Assert(pFontzero != null);

            FontCommand pFontUpdater = new FontCommand(pFontzero, () => $"{SoundCommand.SoundPlayCount}");

            TimerEventMan.Add(TimerEvent.Name.Fonts, pFontUpdater, 0.5f);

            Font pFontWAV = FontMan.Find(Font.Name.WAV);
            Debug.Assert(pFontWAV != null);

            FontCommand pFonthit = new FontCommand(pFontWAV, () => $"{SoundCommand.CurrentSoundIndex + 1} - W A V E ");
            TimerEventMan.Add(TimerEvent.Name.Fonts, pFonthit, 0.7f);

            // Long Term New (LTN)
            // Ownership: MoveCommand (responsible for movement)
            MoveCommand pMove = new MoveCommand(pGrid);

            // Short Term New (STN) - These are temporary commands, used once and discarded
            Command pLateCommand1 = new LateCommand();
            Command pLateCommand2 = new LateCommand();
            Command pLateCommand3 = new LateCommand();
            Command pLateCommand4 = new LateCommand();
            Command pLateCommand5 = new LateCommand();

            // attach several images to cycle
            pSpriteAnimSquid.Attach(Image.Name.Squid);
            pSpriteAnimCrab.Attach(Image.Name.Crab);
            pSpriteAnimOctopus.Attach(Image.Name.Octopus);
            pSpriteAnimSquid.Attach(Image.Name.Squid2);
            pSpriteAnimCrab.Attach(Image.Name.Crab2);
            pSpriteAnimOctopus.Attach(Image.Name.Octopus2);

            // add AnimationSprite to timer
            TimerEventMan.Add(TimerEvent.Name.Animation, pSpriteAnimSquid, 0.7f);
            TimerEventMan.Add(TimerEvent.Name.Animation, pSpriteAnimCrab, 0.7f);
            TimerEventMan.Add(TimerEvent.Name.Animation, pSpriteAnimOctopus, 0.7f);

            TimerEventMan.Add(TimerEvent.Name.LateCommand, pLateCommand1, 500);
            TimerEventMan.Add(TimerEvent.Name.LateCommand, pLateCommand2, 510);
            TimerEventMan.Add(TimerEvent.Name.LateCommand, pLateCommand3, 520);
            TimerEventMan.Add(TimerEvent.Name.LateCommand, pLateCommand4, 530);
            TimerEventMan.Add(TimerEvent.Name.LateCommand, pLateCommand5, 540);

            TimerEventMan.Add(TimerEvent.Name.Movement, pMove, 0.7f);


            TimerEventMan.Dump();
            GameObjectNodeMan.Dump();
            //-------------------------------------------------------
            // ColPair 
            //-------------------------------------------------------

            // Missile vs Wall collision
            ColPair pColPair = ColPairMan.Add(ColPair.Name.Missile_Wall, pMissileGroup, pWallGroup);
            pColPair.Attach(new RemoveMissileObserver());
            pColPair.Attach(new ShipReadyObserver());

            //Missile vs Alien Collision
            pColPair = ColPairMan.Add(ColPair.Name.Alien_Missile, pMissileGroup, pAlienRoot);
            Debug.Assert(pColPair != null);
            pColPair.Attach(new RemoveMissileObserver());
            pColPair.Attach(new RemoveAlienObserver());
            pColPair.Attach(new ShipReadyObserver());

            // Ship vs Bumper collision
            pColPair = ColPairMan.Add(ColPair.Name.Bumper_Ship, pBumperRoot, pShipRoot);
            pColPair.Attach(new ShipMoveObserver());

            // Alien vs Wall collision
            pColPair = ColPairMan.Add(ColPair.Name.Alien_Wall, pGrid, pWallGroup);
            pColPair.Attach(new GridObserver());

          

        }


        bool lastKeyE = false;

        public override void Update(float systemTime)
        {
            

            // Single Step, Free running simulation
            Simulation.Update(systemTime);

            // Process input
            InputMan.Update();

            // Update sound engine if available
            if (sndEngine != null)
            {
                sndEngine.Update();
            }

            // Process game logic based on simulation stepping
            if (Simulation.GetTimeStep() > 0.0f)
            {
                // Process timer events - handles grid movement, animations, etc.
                TimerEventMan.Update(Simulation.GetTotalTime());

                // Perform collision detection
                 ColPairMan.Process();

                // Update all game objects
                GameObjectNodeMan.Update();

                // Process delayed object removals
                DelayedObjectMan.Process();
            }
        }
        public override void Draw()
        {
            // draw all objects
            SpriteBatchMan.Draw();
        }
        public override void Entering()
        {
            // update SpriteBatchMan()
            SpriteBatchMan.SetActive(this.poSpriteBatchMan);
            FontMan.SetActive(this.poFontMan);

            // Update timer since last pause
            float t0 = GlobalTimer.GetTime();
            float t1 = this.TimeAtPause;
            float delta = t0 - t1;
            TimerEventMan.PauseUpdate(delta);
        }
        public override void Leaving()
        {

            // Need a better way to do this
            this.TimeAtPause = GlobalTimer.GetTime();
        }

        // ---------------------------------------------------
        // Data
        // ---------------------------------------------------
        public SpriteBatchMan poSpriteBatchMan;
        public FontMan poFontMan;
    }
}

using System;
using System.Diagnostics;

namespace SE456
{
    class FontCommand : Command
    {
        public FontCommand(Font pFont, Func<string> messageGenerator)
        {
            Debug.Assert(pFont != null);
            Debug.Assert(messageGenerator != null);

            this.pFont = pFont;
            this.messageGenerator = messageGenerator;
        }

        public override void Execute(float deltaTime)
        {
            string newText = this.messageGenerator.Invoke();
            this.pFont.UpdateMessage(newText);

            TimerEventMan.Add(TimerEvent.Name.Fonts, this, deltaTime);
        }

        private Font pFont;
        private Func<string> messageGenerator;
    }
}

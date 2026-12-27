// AUTOPLAY MAIN MENU — how the automatic player gets from the main menu into the game: it presses Start and the difficulty that was
// chosen last, or Continue for the checkpoint test. (The menu's own demo button does not need this: DemoPlayer loads the level.)
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

namespace Axiom.Autoplay
{
    public sealed class AutoplayMainMenu
    {
        private readonly AutoplayPad pad;
        private readonly AutoplayLog log;
        private readonly AutoplayCheckpointCheck checkpointCheck;
        private int step;

        public AutoplayMainMenu(AutoplayPad pad, AutoplayLog log, AutoplayCheckpointCheck checkpointCheck)
        {
            this.pad = pad;
            this.log = log;
            this.checkpointCheck = checkpointCheck;
        }

        // Start has the focus when the main menu opens; Continue is the button below it. After Start the difficulty page has the
        // focus on the level chosen last.
        public void Tick()
        {
            if (SceneManager.GetActiveScene().name != "MainMenu") return;
            pad.Stop(); // a stick still held from the game would move the focus
            if (Time.timeSinceLevelLoad < 1f) step = 0;
            checkpointCheck?.OnMenuOpened();
            bool wantsContinue = checkpointCheck != null && checkpointCheck.WantsContinue;
            if (step == 0 && Time.timeSinceLevelLoad > 2f)
            {
                step = 1;
                log.Write($"main menu: {(wantsContinue ? "Continue" : "Start")}");
                if (wantsContinue) pad.Tap(GamepadButton.DpadDown);
            }
            else if (step == 1 && Time.timeSinceLevelLoad > 3f)
            {
                step = 2;
                pad.Tap(GamepadButton.South);
            }
            else if (step == 2 && !wantsContinue && Time.timeSinceLevelLoad > 4f)
            {
                step = 3;
                pad.Tap(GamepadButton.South);
            }
        }
    }
}

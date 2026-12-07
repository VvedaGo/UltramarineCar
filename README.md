# UltramarineCar

An endless road prototype using Unity **2021.3.27f1**. Open the project root in Unity Hub; enter Play Mode from `Assets/Scenes/BootstrapScene.unity`, then choose **Play**.

- The car advances automatically. Tap, click off the UI, or press **Space** when approaching a turn.
- The HUD counts road progress and collected coins separately. Coins and the best score persist locally.
- Hitting a barricade or leaving the road ends the run. With at least 100 coins, the player has ten seconds to resume once from a checkpoint. Otherwise, or when the timer expires, use **Restart** or **Menu**. No rewarded ad provider is configured.
- Gameplay components observe collision/contact and input events; the HUD handles presentation; local save/load maintains a shared progress object.

## Validation

Run the standalone progress checks with `dotnet run --project Tests/ProgressChecks` (requires .NET 8).

Editor smoke checklist:
1. Enter Play from Bootstrap, start a run, and verify mouse, keyboard and a single mobile touch. A tap on a UI button must not steer.
2. Drive straight, turn both ways, and cross the yaw wrap; check the next road segment stays connected and scrolls correctly.
3. Collect a coin and cross a score trigger. Confirm the labels update independently and cannot be farmed by crossing the same trigger again.
4. Collide with a barricade and separately leave the road. Confirm one loss transition in both cases.
5. With fewer than 100 coins verify immediate results. With at least 100, verify countdown expiry and a successful 100-coin revive in separate runs. Crash again to confirm that one revive is allowed per run.
6. Use Restart; confirm it reloads the game rather than stacking objects. Use Menu and relaunch; verify coins, record score and slider values survive a full app restart.

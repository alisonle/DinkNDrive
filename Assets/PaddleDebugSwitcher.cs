// PaddleDebugSwitcher.cs  
using UnityEngine;

public class PaddleDebugSwitcher : MonoBehaviour
{
    void Update()
    {
        var db = PaddleDatabase.Instance;
        if (db == null) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) Switch(db, 0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Switch(db, 1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Switch(db, 2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Switch(db, 3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) Switch(db, 4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) Switch(db, 5);
    }

    void Switch(PaddleDatabase db, int index)
    {
        if (index >= db.allPaddles.Count) return;
        var paddle = db.allPaddles[index];
        db.SetActivePaddle(paddle);
        Debug.Log($"[DEBUG] Switched to: {paddle.paddleName} " +
                  $"| Pow:{paddle.power} Dbl:{paddle.doubler} " +
                  $"Crv:{paddle.curve} Spn:{paddle.spin} Acc:{paddle.accuracy}");
    }
}
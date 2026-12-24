using System;
using System.IO;
using GTA;
using GTA.Native;

// Watches radio_cmd.txt (written by PoliceRadio) and moves the right hand
// to the right shoulder radio. Does not modify any other mod.
public class RightRadio : Script
{
    string last;
    int until;
    float x = 0.18f, y = 0.12f, z = 0.14f;

    public RightRadio()
    {
        last = Read();
        Tick += OnTick;
    }

    string Read()
    {
        try { return File.ReadAllText(Path.Combine(BaseDirectory, "radio_cmd.txt")); }
        catch { return last; }
    }

    void LoadOffsets()
    {
        var s = ScriptSettings.Load(Path.Combine(BaseDirectory, "RightRadio.ini"));
        x = s.GetValue("Hand", "X", 0.18f);
        y = s.GetValue("Hand", "Y", 0.12f);
        z = s.GetValue("Hand", "Z", 0.14f);
    }

    void OnTick(object sender, EventArgs e)
    {
        string now = Read();
        if (now != last)
        {
            last = now;
            LoadOffsets();
            until = Game.GameTime + 2500;
        }

        if (Game.GameTime >= until) return;
        Ped p = Game.Player.Character;
        if (p.IsInVehicle() || p.IsDead) return;

        // stop the phone pose
        Function.Call(Hash.STOP_ANIM_TASK, p, "cellphone@", "cellphone_call_listen_base", 3.0f);
        // 4 = right arm, 24818 = upper spine bone
        Function.Call(Hash.SET_IK_TARGET, p, 4, p, 24818, x, y, z, 0, 250, 250);
    }
}

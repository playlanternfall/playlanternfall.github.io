// Ear.cs - hands the finished sound to the loudspeaker. Its own thread, and it sleeps while nothing is playing.
using Godot; using System; using System.Threading; using Lantern.Page;
namespace Lantern.Game;
public partial class Ear : AudioStreamPlayer {
    volatile bool stop; Thread t; readonly AutoResetEvent bell = new(false); volatile AudioStreamGeneratorPlayback back; public override void _Ready() { Stream = new AudioStreamGenerator { MixRate = Sound.Rate, BufferLength = 0.18f }; Sound.Bell = () => bell.Set(); Play(); back = (AudioStreamGeneratorPlayback)GetStreamPlayback(); t = new Thread(Run) { IsBackground = true, Name = "sound", Priority = System.Threading.ThreadPriority.AboveNormal }; t.Start(); }
    void Run() { var b = new float[1024]; while (!stop) { var p = back; if (p == null) return; if (!Sound.Active) { bell.WaitOne(400); continue; } try { int free = p.GetFramesAvailable(); while (free >= 512 && !stop) { int n = Math.Min(free, 1024); if (!Sound.Render(b, n)) break; var o = new Vector2[n]; for (int i = 0; i < n; i++) o[i] = new(b[i], b[i]); p.PushBuffer(o); free -= n; } } catch (Exception e) { GD.Print("sound: " + e.Message); return; } Thread.Sleep(20); } }
    public void End() { stop = true; bell.Set(); t?.Join(300); back = null; Stop(); }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WMPLib;

namespace Biblioteca
{
    public class Sonidos
    {
            WindowsMediaPlayer player = new WindowsMediaPlayer();
        public void ReproducirAlerta()
        {
            player.URL = $"alarma2.mp3";
            player.controls.play();
            Thread.Sleep(6000);
            player.controls.stop();
        }
        public void Bomberos()
        {
            player.URL = $"alarma.mp3";
            player.controls.play();
            Thread.Sleep(5000);
            player.controls.stop();
        }
        
    }
}

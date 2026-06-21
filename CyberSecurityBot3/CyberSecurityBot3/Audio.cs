using System;
using System.Media;
using System.Windows; // Uses WPF's MessageBox instead of WinForms

namespace CyberSecurityBot3
{
    internal class Audio
    {
        public void PlayGreeting()
        {
            try
            {
                // Accessing the audio directly from your project resources
                SoundPlayer player = new SoundPlayer(Properties.Resources.CrushVC);
                player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("C.R.U.S.H. Audio wiped out! Reason: " + ex.Message, "Audio Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

}

//Intro to C#: Extra - SoundPlayer in Console Apps by Michael Hadley - https://youtu.be/wAYN2BABnG0?si=GpiqpxNYabYknNeF 
//Gemini,2026
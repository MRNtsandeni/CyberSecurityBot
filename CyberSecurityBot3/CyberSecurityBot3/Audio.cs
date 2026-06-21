using System;
using System.Media;
using System.Windows.Forms;
using CyberSecurity_Bot_2.Properties; // links page/file to resources 

namespace CyberSecurity_Bot_2
{
    internal class Audio
    {
        public void PlayGreeting()
        {
            try
            {
                //Using the audio that is placed in the Resources.resx
                //Intro to C#: Extra - SoundPlayer in Console Apps by Michael Hadley - https://youtu.be/wAYN2BABnG0?si=GpiqpxNYabYknNeF 
                //Gemini,2026
                SoundPlayer player = new SoundPlayer(Properties.Resources.CrushVC);
                player.Play();
            }
            catch (Exception ex)
            {
                // MessageBox instead of ConsoleWrite in the console 
                MessageBox.Show("C.R.U.S.H. Audio wiped out! Reason: " + ex.Message);
            }
        }
    }
}

//Intro to C#: Extra - SoundPlayer in Console Apps by Michael Hadley - https://youtu.be/wAYN2BABnG0?si=GpiqpxNYabYknNeF 
//Gemini,2026
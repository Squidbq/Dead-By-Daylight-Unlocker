using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
 using System.Windows.Forms;
 using Timer = System.Windows.Forms.Timer;

 namespace GhostCosmetics
{
    public partial class Startup : Form
    {
        private Timer timer;
        private bool stateReset;

        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        public Startup()
        {
            InitializeComponent();
            InitializeTimer();
        }

        /// <summary>
        /// Initializes the timer and starts it.
        /// </summary>
        private void InitializeTimer()
        {
            timer = new Timer();
            timer.Interval = 4035;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        /// <summary>
        /// Event handler for the timer tick event.
        /// Stops the timer and starts the main form.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            StartMain();
        }

        /// <summary>
        /// Creates an instance of the Account form, shows it, and hides the startup form.
        /// </summary>
        private void StartMain()
        {
            Account acc = new Account();
            acc.Show();
            this.Hide();
        }

        /// <summary>
        /// Event handler for the StartupVideo click event.
        /// Resets the state if the Ctrl + Shift keys are pressed.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        private void StartupVideo_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == (Keys.Control | Keys.Shift))
            {
                if (!stateReset)
                {
                    ResetState();
                    stateReset = true;
                }
            }
        }

        /// <summary>
        /// Resets the state by stopping the image animation, stopping the timer, sleeping for 5 seconds, and then starting the timer and animating the image again.
        /// </summary>
        private void ResetState()
        {
            ImageAnimator.StopAnimate(StartupVideo.Image, OnFrameChanged);
            timer.Stop();

            PerformFullReset();
            PlaySuccessSound();
            timer.Start();
            ImageAnimator.Animate(StartupVideo.Image, OnFrameChanged);
        }

        /// <summary>
        /// Performs a full reset by clearing the cache, resetting the proxy settings, and any other necessary reset actions.
        /// </summary>
        private void PerformFullReset()
        {
            // -- Clear AppData -- \\
            if (Directory.Exists(Cache.appdata_path))
            {
                Directory.Delete(Cache.appdata_path, true);
            }

            // -- Reset Proxy Settings -- \\
            RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings", true);
            registryKey.SetValue("ProxyEnable", (object)0);
            registryKey.SetValue("ProxyServer", (object)"");

            // -- Reset Root Certificates -- \\
            Helper.Certificate.ForceUninstall();

            // -- Additional Reset Actions -- \\
            // Add more reset actions here if needed
        }

        /// <summary>
        /// Event handler for the frame changed event of the image animator.
        /// Invalidates the StartupVideo control to trigger a redraw.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An <see cref="EventArgs"/> that contains the event data.</param>
        private void OnFrameChanged(object sender, EventArgs e)
        {
            StartupVideo.Invalidate();
        }

        /// <summary>
        /// Reads the success file as a byte stream and plays the sound.
        /// </summary>
        private void PlaySuccessSound()
        {
            SoundPlayer soundPlayer = new SoundPlayer(Properties.Resources.success);
            soundPlayer.PlaySync();
        }
    }
}

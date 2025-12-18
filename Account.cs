using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
 using System.Diagnostics;
using System.Net;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace GhostCosmetics
{
    public partial class Account : Form
    {

        public static string Username = "";

        static string txtbox_username_placeholder;
        static string txtbox_password_placeholder;
        static string txtbox_license_placeholder;
        static string txtbox_email_placeholder;

        public const int WmNclbuttondown = 0xA1;
        public const int HtCaption = 0x2;

        private byte AccessType = 0; // 0 = Login; 1 = Register;
        private bool inAntimation = false;
        bool logged_in = false;

        private int targetMoveAmountusername = 27;
        private int targetMoveAmountpassword = 42;
        private int targetMoveAmountlicense = 12;
        private int targetMoveAmountemail = -18;
        private int targetMoveAmountbtnLogin = -8;
        private int targetMoveAmountchkbox_auto_login = -8;

        // Track how much each TextBox has moved
        private int pixelsMovedusername = 0;
        private int pixelsMovedpassword = 0;
        private int pixelsMovedlicense = 0;
        private int pixelsMovedemail = 0;
        private int pixelsMovedbtnLogin = 0;
        private int pixelsMovedchkbox_auto_login = 0;

        // Step size for movement (adjust as needed)
        private int step = 2;

        public Account()
        {
            InitializeComponent();
            InitializeAppData();
        }

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void lbl_Sign_Up_MouseEnter(object sender, EventArgs e)
        {
            if (inAntimation) return;
            Label label = sender as Label;
            if (label != null)
            {
                label.ForeColor = SystemColors.Highlight;
                label.Cursor = Cursors.Hand;
            }
        }

        private void lbl_Sign_Up_MouseLeave(object sender, EventArgs e)
        {
            if (inAntimation) return;
            Label label = sender as Label;
            if (label != null)
            {
                label.ForeColor = Color.White;
                label.Cursor = Cursors.Default;
            }
        }

        private void InitializeAppData()
        {
            if (!Directory.Exists(Cache.cert_path)) Directory.CreateDirectory(Cache.cert_path);
            if (!Directory.Exists(Cache.bloodweb_path)) Directory.CreateDirectory(Cache.bloodweb_path);
            if (!Directory.Exists(Cache.streamsniping_path)) Directory.CreateDirectory(Cache.streamsniping_path);
            if (!Directory.Exists(Cache.player_history_path)) Directory.CreateDirectory(Cache.player_history_path);
            if (!Directory.Exists(Cache.port_path)) Directory.CreateDirectory(Cache.port_path);
            if (!Directory.Exists(Cache.twitch_path)) Directory.CreateDirectory(Cache.twitch_path);
            if (!Directory.Exists(Cache.settings_path)) Directory.CreateDirectory(Cache.settings_path);
        }

        //Sign up button clicked
        private void lbl_Sign_Up_Click(object sender, EventArgs e)
        {
            if (inAntimation) return;
            lbl_Sign_Up.ForeColor = Color.White;
            lbl_Sign_Up.Cursor = Cursors.Default;
            if (AccessType == 0)
            {
                lbl_Sign_Up.Text = "Sign In";
                AccessType = 1;
                btn_Login_Register.Text = "Register";
            }
            else
            {
                lbl_Sign_Up.Text = "Sign Up";
                AccessType = 0;
                btn_Login_Register.Text = "Login";
            }
            btn_Login_Register.Enabled = false;
            inAntimation = true;
            txtbox_license.Enabled = false;
            txtbox_email.Enabled = false;
            txtbox_password.Enabled = false;
            txtbox_username.Enabled = false;
            timer1.Start();
            txtbox_username.PlaceholderText = " " + txtbox_username_placeholder;
            txtbox_password.PlaceholderText = " " + txtbox_password_placeholder;
            txtbox_license.PlaceholderText = " " + txtbox_license_placeholder;
            txtbox_email.PlaceholderText = " " + txtbox_email_placeholder;
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WmNclbuttondown, HtCaption, 0);
            }
        }

        private void StartAutoLogin()
        {
            // Auto-login removed - authentication system removed
        }

        private void Auto_Login(string username, string password)
        {
            // Authentication removed - stub implementation
            Username = username;
            logged_in = true;
            Launcher launcher = new Launcher(this);
            launcher.Show();
            this.Hide();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Move txtbox_username
            if (Math.Abs(pixelsMovedusername) < Math.Abs(targetMoveAmountusername))
            {
                int newY1 = txtbox_username.Location.Y - Math.Sign(targetMoveAmountusername) * step;
                txtbox_username.Location = new Point(txtbox_username.Location.X, newY1);
                pixelsMovedusername += Math.Sign(targetMoveAmountusername) * step;
            }

            // Move txtbox_password
            if (Math.Abs(pixelsMovedpassword) < Math.Abs(targetMoveAmountpassword))
            {
                int newY2 = txtbox_password.Location.Y - Math.Sign(targetMoveAmountpassword) * step;
                txtbox_password.Location = new Point(txtbox_password.Location.X, newY2);
                pixelsMovedpassword += Math.Sign(targetMoveAmountpassword) * step;
            }

            // Move txtbox_license
            if (Math.Abs(pixelsMovedlicense) < Math.Abs(targetMoveAmountlicense))
            {
                int newY3 = txtbox_license.Location.Y - Math.Sign(targetMoveAmountlicense) * step;
                txtbox_license.Location = new Point(txtbox_license.Location.X, newY3);
                pixelsMovedlicense += Math.Sign(targetMoveAmountlicense) * step;
            }

            // Move txtbox_email
            if (Math.Abs(pixelsMovedemail) < Math.Abs(targetMoveAmountemail))
            {
                int newY4 = txtbox_email.Location.Y - Math.Sign(targetMoveAmountemail) * step;
                txtbox_email.Location = new Point(txtbox_email.Location.X, newY4);
                pixelsMovedemail += Math.Sign(targetMoveAmountemail) * step;
            }

            // Move btn_Login
            if (Math.Abs(pixelsMovedbtnLogin) < Math.Abs(targetMoveAmountbtnLogin))
            {
                int newY4 = btn_Login_Register.Location.Y - Math.Sign(targetMoveAmountbtnLogin) * step;
                btn_Login_Register.Location = new Point(btn_Login_Register.Location.X, newY4);
                pixelsMovedbtnLogin += Math.Sign(targetMoveAmountbtnLogin) * step;
            }

            // Move ckbox_auto_login
            if (Math.Abs(pixelsMovedchkbox_auto_login) < Math.Abs(targetMoveAmountchkbox_auto_login))
            {
                int newY4 = chkbox_auto_login.Location.Y - Math.Sign(targetMoveAmountchkbox_auto_login) * step;
                chkbox_auto_login.Location = new Point(chkbox_auto_login.Location.X, newY4);
                pixelsMovedchkbox_auto_login += Math.Sign(targetMoveAmountchkbox_auto_login) * step;
            }

            // Stop the Timer when all TextBoxes have moved the target amount
            if (Math.Abs(pixelsMovedusername) >= Math.Abs(targetMoveAmountusername) &&
                Math.Abs(pixelsMovedpassword) >= Math.Abs(targetMoveAmountpassword) &&
                Math.Abs(pixelsMovedlicense) >= Math.Abs(targetMoveAmountlicense) &&
                Math.Abs(pixelsMovedemail) >= Math.Abs(targetMoveAmountemail) &&
                Math.Abs(pixelsMovedbtnLogin) >= Math.Abs(targetMoveAmountbtnLogin) &&
                Math.Abs(pixelsMovedchkbox_auto_login) >= Math.Abs(targetMoveAmountchkbox_auto_login))
            {
                timer1.Stop();
                ResetAnimationValues();
            }
        }
        private void ResetAnimationValues()
        {
            txtbox_username.PlaceholderText = txtbox_username_placeholder;
            txtbox_password.PlaceholderText = txtbox_password_placeholder;
            txtbox_license.PlaceholderText = txtbox_license_placeholder;
            txtbox_email.PlaceholderText = txtbox_email_placeholder;

            targetMoveAmountusername = -targetMoveAmountusername;
            targetMoveAmountpassword = -targetMoveAmountpassword;
            targetMoveAmountlicense = -targetMoveAmountlicense;
            targetMoveAmountemail = -targetMoveAmountemail;
            targetMoveAmountbtnLogin = -targetMoveAmountbtnLogin;
            targetMoveAmountchkbox_auto_login = -targetMoveAmountchkbox_auto_login;


            pixelsMovedusername = 0;
            pixelsMovedpassword = 0;
            pixelsMovedlicense = 0;
            pixelsMovedemail = 0;
            pixelsMovedbtnLogin = 0;
            pixelsMovedchkbox_auto_login = 0;

            if (MouseIsOverControl())
            {
                lbl_Sign_Up.ForeColor = SystemColors.Highlight;
                lbl_Sign_Up.Cursor = Cursors.Hand;
            }
            inAntimation = false;
            btn_Login_Register.Enabled = true;
            txtbox_password.Enabled = true;
            txtbox_username.Enabled = true;
            if(AccessType == 1)
            {
                txtbox_license.Enabled = true;
                txtbox_email.Enabled = true;
            }
        }
        private bool MouseIsOverControl()
        {
            return lbl_Sign_Up.ClientRectangle.Contains(lbl_Sign_Up.PointToClient(Cursor.Position));
        }

        private async void btn_Login_Register_Click(object sender, EventArgs e)
        {
            string username = txtbox_username.Text;
            string password = txtbox_password.Text;
            string license = txtbox_license.Text;
            string email = txtbox_email.Text;
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("No username entered","GhostCosmetics", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("No password entered","GhostCosmetics", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (AccessType != 0) return;
            // Authentication removed - stub implementation
            Username = username;
            Launcher launcher = new Launcher(this);
            launcher.Show();
            this.Hide();

        }

        private void Account_Load(object sender, EventArgs e)
        {
            // Authentication removed - stub implementation
            LoadPlaceHolders();
            StartAutoLogin();
        }

        public bool CloseDbD()
        {
            var worked = false;
            var processes = Process.GetProcesses().Where(x =>
                x.ProcessName.Contains("daylight", StringComparison.CurrentCultureIgnoreCase));
            foreach (var process in processes)
            {
                try
                {
                    process.Kill();
                    worked = true;

                }
                catch
                {
                    // ignored
                }
            }

            return worked; 
        }

        private void LoadPlaceHolders()
        {
            txtbox_username_placeholder = txtbox_username.PlaceholderText;
            txtbox_password_placeholder = txtbox_password.PlaceholderText;
            txtbox_license_placeholder = txtbox_license.PlaceholderText;
            txtbox_email_placeholder = txtbox_email.PlaceholderText;
        }

        static string random_string()
        {
            string str = null;

            Random random = new Random();
            for (int i = 0; i < 5; i++)
            {
                str += Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65))).ToString();
            }
            return str;

        }

        private void Account_Shown(object sender, EventArgs e)
        {
            if(logged_in) this.Hide();
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btn_Close_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_Close_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void txtbox_username_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_Login_Register.PerformClick();
            }
        }

        private void txtbox_password_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_Login_Register.PerformClick();
            }
        }

        private void txtbox_email_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_Login_Register.PerformClick();
            }
        }

        private void txtbox_license_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                btn_Login_Register.PerformClick();
            }
        }
    }
}

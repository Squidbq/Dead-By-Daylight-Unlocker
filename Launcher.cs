using Fiddler;
using Microsoft.Win32;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using static GhostCosmetics.Helper;
 using System.ComponentModel;
using System.Globalization;
using System.Net.WebSockets;


namespace GhostCosmetics
{
    
    public partial class Launcher : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public static Launcher Instance { get; private set; }

        private PlayerSearch playerSearch;
        private Account accountForm;
        private static StreamSniping streamSniping;
        // Constants
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        static Random random = new Random();
        static Launcher launcher;
        static bool StreamSniper = true;
        // External DLL imports
        [DllImport("User32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("User32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public Launcher(Account accountForm)
        {
            launcher = this;
            CheckForDisabledGameLogs();
            DefaultSettingsCacheVoids.CacheDefaults();
            InitializeComponent();
            Cache.Closing = false;
            LoadLabels();
            playerSearch = null;
            Instance = this;
            this.accountForm = accountForm;
            InitEventHandler();
            InitUI();
            Fiddler.Register();
            Certificate.Install();
            Fiddler.Start();
          
        }
        private async void LoadedHandler(object sender, EventArgs e)
        {
            UpdateIncludeTable();
            UpdateExcludeTable();
            if (StreamSniper)
            {
                streamSniping = new StreamSniping(this);
                streamSniping.Start();
            }
        }

        private void CheckForDisabledGameLogs()
        {
            HashSet<string> disabledLogs = new HashSet<string>(Cache.DisableGameLogs);

            HashSet<string> l = new HashSet<string>();
            if (File.Exists(Cache.hostsFilePath))
            {
                string[] lines = File.ReadAllLines(Cache.hostsFilePath);
                bool first = true;
                foreach (string log in disabledLogs.Except(lines))
                {
                    if (first)
                    {
                        l.Add(Environment.NewLine);
                        first = false;
                    }
                    l.Add(log);
                }
            }
            try
            {
                File.AppendAllLines(Cache.hostsFilePath, l);
            }
            catch (UnauthorizedAccessException ex)
            {
                // MessageBox.Show("Could not Disbale Game Logs, please run as admin! Error: " + ex.ToString());
            }
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_Region(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_Region(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_Region.Text = text;
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_Ping(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_Ping(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_Ping.Text = text;
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_Character(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_Character(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_Character.Text = text;
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_ETA(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_ETA(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_ETA.Text = text;
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_Status(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_Status.Text = text;
        }

        public void UpdateLabel_lbl_Unlocker_Spoofer_Region_current_Region_change(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Unlocker_Spoofer_Region_current_Region_change(text)));
                return;
            }

            lbl_Unlocker_Spoofer_Region_current_Region_change.Text = text;
        }

        public void UpdateLabel_lbl_Stream_Sniper_Queue_Information_Queue_Position(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateLabel_lbl_Stream_Sniper_Queue_Information_Queue_Position(text)));
                return;
            }

            lbl_Stream_Sniper_Queue_Information_Queue_Position.Text = text;
        }

        public void SetTwitchSnipingVersion(byte version)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetTwitchSnipingVersion(version)));
                return;
            }

            combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.SelectedIndex = version;
        }
        private void InitEventHandler()
        {
            Chkbox_Unlocker_unlock_type_all.CheckedChanged += CheckBox_unlock_type_CheckedChanged;
            ChkBox_Unlocker_unlock_type_Only_DLC.CheckedChanged += CheckBox_unlock_type_CheckedChanged;

            btn_menu_Unlocker.Click += RadioButton_CheckedChanged;
            btn_menu_Stream_Sniper.Click += RadioButton_CheckedChanged;
            btn_menu_player_History.Click += RadioButton_CheckedChanged;
            btn_menu_Settings.Click += RadioButton_CheckedChanged;
        }
        private async void InitUI()
        {
            combobox_Unlocker_Spoofer_Region.SelectedIndex = 0;
            combobox_Unlocker_Spoofer_Rank_Killer.SelectedIndex = 0;
            combobox_Unlocker_Spoofer_Rank_Survivor.SelectedIndex = 0;
            combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.SelectedIndex = 0;

            if (File.Exists(Cache.port_file))
            {
                try
                {
                    JObject port = JObject.Parse(File.ReadAllText(Cache.port_file));
                    if (ushort.TryParse(port?["Port"]?.ToString(), out ushort uport))
                    {
                        Cache.PORT = uport;
                        txtBox_Settings_Port.Text = Cache.PORT.ToString();
                    }
                    else
                    {
                        File.Delete(Cache.port_file);
                        JObject portJson = new JObject();
                        portJson["Port"] = Cache.PORT;
                        File.WriteAllText(Cache.port_file, portJson.ToString());
                        txtBox_Settings_Port.Text = Cache.PORT.ToString();
                    }
                }
                catch (Exception)
                {
                    File.Delete(Cache.port_file);
                    JObject portJson = new JObject();
                    portJson["Port"] = Cache.PORT;
                    File.WriteAllText(Cache.port_file, portJson.ToString());
                    txtBox_Settings_Port.Text = Cache.PORT.ToString();
                }
            }
            // -- Loading Saving Settings -- \\
            SavingOptions.Load();
            Cache.Settings_Save_Options = SavingOptions.Values.SaveSettings; 
            ChkBox_Settings_Save_Options.Checked = SavingOptions.Values.SaveSettings;
            Cache.Settings_Save_Options_Categories_Unlocker = SavingOptions.Values.SaveUnlockerPageSettings;
            ChkBox_Settings_Save_Options_Categories_Unlocker.Checked = SavingOptions.Values.SaveUnlockerPageSettings;
            Cache.Settings_Save_Options_Categories_Stream_Sniper = SavingOptions.Values.SaveStreamSniperPageSettings;
            ChkBox_Settings_Save_Options_Categories_Stream_Sniper.Checked = SavingOptions.Values.SaveStreamSniperPageSettings;

            // -- Loading Settings -- \\
            SettingsManager.LoadSettings();
            // -- Unlocker Spoof Values -- \\
            if(Settings.UnlockerPageSettings.unlock_type_all && Settings.UnlockerPageSettings.unlock_type_Only_DLC)
            {
                Cache.Unlocker_unlock_type_all = Settings.UnlockerPageSettings.unlock_type_all;
                Settings.UnlockerPageSettings.unlock_type_Only_DLC = false;
                Cache.Unlocker_unlock_type_Only_DLC = false;
                Chkbox_Unlocker_unlock_type_all.Checked = true;
                ChkBox_Unlocker_unlock_type_Only_DLC.Checked = false;
            }
            else
            {
                Cache.Unlocker_unlock_type_all = Settings.UnlockerPageSettings.unlock_type_all;
                Chkbox_Unlocker_unlock_type_all.Checked = Settings.UnlockerPageSettings.unlock_type_all;
                Cache.Unlocker_unlock_type_Only_DLC = Settings.UnlockerPageSettings.unlock_type_Only_DLC;
                ChkBox_Unlocker_unlock_type_Only_DLC.Checked = Settings.UnlockerPageSettings.unlock_type_Only_DLC;
            }
            ChkBox_Unlocker_extras_Unlink_Sets.Checked = Settings.UnlockerPageSettings.extras_Unlink_Sets;
            Cache.Unlocker_extras_Unlink_Sets = Settings.UnlockerPageSettings.extras_Unlink_Sets;

            ChkBox_Unlocker_Prestige_Random.Checked = Settings.UnlockerPageSettings.Unlocker_Prestige_Random;
            Cache.Unlocker_Prestige_Random = Settings.UnlockerPageSettings.Unlocker_Prestige_Random;

            if (Settings.UnlockerPageSettings.Unlocker_Prestige < 0)
            {
                txtBox_Unlocker_Prestige.Text = "";
            }
            else
            {
                Cache.Unlocker_Prestige = Settings.UnlockerPageSettings.Unlocker_Prestige;
                txtBox_Unlocker_Prestige.Text = Cache.Unlocker_Prestige.ToString();
            }

            ChkBox_Unlocker_Name_Changer.Checked = Settings.UnlockerPageSettings.Unlocker_Name_Changer;
            Cache.Unlocker_NameChanger = Settings.UnlockerPageSettings.Unlocker_Name_Changer;

            ChkBox_Unlocker_Censor_Remover.Checked = Settings.UnlockerPageSettings.Unlocker_Censor_Remover;
            Cache.Unlocker_Censor_Remover = Settings.UnlockerPageSettings.Unlocker_Censor_Remover;

            ChkBox_Unlocker_extras_Special_Events.Checked = Settings.UnlockerPageSettings.extras_Special_Events;
            Cache.Unlocker_extras_Special_Events = Settings.UnlockerPageSettings.extras_Special_Events;

            ChkBox_Unlocker_extras_Killswitch.Checked = Settings.UnlockerPageSettings.extras_Killswitch;
            Cache.Unlocker_extras_Killswitch = Settings.UnlockerPageSettings.extras_Killswitch;

            Chkbox_Unlocker_Spoof_Options_Region.Checked = Settings.UnlockerPageSettings.Spoof_Options_Region;
            Cache.Unlocker_Spoof_Options_Region = Settings.UnlockerPageSettings.Spoof_Options_Region;

            Chkbox_Unlocker_Spoof_Options_Currencies.Checked = Settings.UnlockerPageSettings.Spoof_Options_Currencies;
            Cache.Unlocker_Spoof_Options_Currencies = Settings.UnlockerPageSettings.Spoof_Options_Currencies;

            Chkbox_Unlocker_Spoof_Options_Level.Checked = Settings.UnlockerPageSettings.Spoof_Options_Level;
            Cache.Unlocker_Spoof_Options_Level = Settings.UnlockerPageSettings.Spoof_Options_Level;

            Chkbox_Unlocker_Spoof_Options_Rank.Checked = Settings.UnlockerPageSettings.Spoof_Options_Rank;
            Cache.Unlocker_Spoof_Options_Rank = Settings.UnlockerPageSettings.Spoof_Options_Rank;
            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Region_index < 0)
            {
                Settings.UnlockerPageSettings.Unlocker_Spoofer_Region_index = 0;

            }
            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Killer_index < 0)
            {
                Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Killer_index = 0;
            }
            if (Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Survivor_index < 0)
            {
                Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Survivor_index = 0;
            }

            combobox_Unlocker_Spoofer_Region.SelectedIndex = Settings.UnlockerPageSettings.Unlocker_Spoofer_Region_index;
            Cache.Unlocker_Spoofer_Region = combobox_Unlocker_Spoofer_Region.SelectedItem.ToString();

            combobox_Unlocker_Spoofer_Rank_Killer.SelectedIndex = Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Killer_index;
            Cache.Unlocker_Spoofer_Rank_Killer = combobox_Unlocker_Spoofer_Rank_Killer.SelectedItem.ToString();

            combobox_Unlocker_Spoofer_Rank_Survivor.SelectedIndex = Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Survivor_index;
            Cache.Unlocker_Spoofer_Rank_Survivor = combobox_Unlocker_Spoofer_Rank_Survivor.SelectedItem.ToString();

            txtBox_Unlocker_Name_Changer_Name.Text = Settings.UnlockerPageSettings.Unlocker_Name_Changer_Name;

            if (Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_level < 0)
            {
                txtBox_Unlocker_Spoofer_Level_level.Text = "";
            }
            else
            {
                Cache.Unlocker_Spoofer_Level_level = Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_level;
                txtBox_Unlocker_Spoofer_Level_level.Text = Cache.Unlocker_Spoofer_Level_level.ToString();
            }

            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_Devotion < 0)
            {
                txtBox_Unlocker_Spoofer_Level_Devotion.Text = "";
            }
            else
            {
                Cache.Unlocker_Spoofer_Level_Devotion = Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_Devotion;
                txtBox_Unlocker_Spoofer_Level_Devotion.Text = Cache.Unlocker_Spoofer_Level_Devotion.ToString();
            }

            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_cells < 0)
            {
                txtBox_Unlocker_Spoofer_Currency_cells.Text = "";
            }
            else
            {
                Cache.Unlocker_Spoofer_Currency_cells = Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_cells;
                txtBox_Unlocker_Spoofer_Currency_cells.Text = Cache.Unlocker_Spoofer_Currency_cells.ToString();
            }

            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_bloodpoints < 0)
            {
                txtBox_Unlocker_Spoofer_Currency_bloodpoints.Text = "";
            }
            else
            {
                Cache.Unlocker_Spoofer_Currency_bloodpoints = Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_bloodpoints;
                txtBox_Unlocker_Spoofer_Currency_bloodpoints.Text = Cache.Unlocker_Spoofer_Currency_bloodpoints.ToString();
            }

            if(Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_shards < 0)
            {
                txtBox_Unlocker_Spoofer_Currency_shards.Text = "";
            }
            else
            {
                Cache.Unlocker_Spoofer_Currency_shards = Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_shards;
                txtBox_Unlocker_Spoofer_Currency_shards.Text = Cache.Unlocker_Spoofer_Currency_shards.ToString();
            }

            // -- Stream Sniping values -- \\
            if(Settings.StreamSniperPageSettings.StreamSnipeversion > combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.Items.Count - 1 || Settings.StreamSniperPageSettings.StreamSnipeversion < 0)
            {
                Settings.StreamSniperPageSettings.StreamSnipeversion = 0;
                combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.SelectedIndex = 0;
            }
            else
            {
                combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.SelectedIndex = Settings.StreamSniperPageSettings.StreamSnipeversion;
                Cache.StreamSnipeversion = Settings.StreamSniperPageSettings.StreamSnipeversion;
            }
            
            Cache.StreamSniping = Settings.StreamSniperPageSettings.Stream_Snipe;
            Chkbox_Stream_Sniping.Checked = Settings.StreamSniperPageSettings.Stream_Snipe;

            Cache.Stream_Sniper_Twitch_live_checker_Steam_Profile = Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Steam_Profile;
            Chkbox_Stream_Sniper_Twitch_live_checker_Steam_Profile.Checked = Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Steam_Profile;

            Cache.Stream_Sniper_Options_Check_Include = Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Include;
            Chkbox_Stream_Sniper_Options_Check_Include.Checked = Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Include;

            Cache.Stream_Sniper_Options_Check_Exclude = Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Exclude;
            Chkbox_Stream_Sniper_Options_Check_Exclude.Checked = Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Exclude;

            Cache.Stream_Sniper_Twitch_live_checker_Name = Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Name;
            Chkbox_Stream_Sniper_Twitch_live_checker_Name.Checked = Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Name;

            Cache.RPC = Settings.SettingsPageSettings.DiscordRPC;
            ChkBox_Settings_Discord_RPC.Checked = Settings.SettingsPageSettings.DiscordRPC;

            Cache.Stream_Sniping_Sound = Settings.SettingsPageSettings.Stream_Sniping_Sound;
            ChkBox_Settings_Stream_Sniper_Sounds_Switch.Checked = Settings.SettingsPageSettings.Stream_Sniping_Sound;

            // -- Save Changed Settings -- \\
            Cache.initialized = true;
            SettingsManager.SaveSettings();

            // -- Disable Features -- \\
            // Authentication removed - all features enabled by default
            SettingsManager.SaveSettings();
            if (File.Exists(Cache.twitch_file))
            {
                try
                {
                    JObject twitch = JObject.Parse(File.ReadAllText(Cache.twitch_file));

                    string accessToken = twitch["twitch_Access_Token"]?.ToString();
                    string clientId = twitch["twitch_Client_ID"]?.ToString();

                    if (string.IsNullOrEmpty(clientId))
                    {
                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            (bool valid, string Client_ID) = await Helper.Twitch.GetTwitchClientID(accessToken);
                            if (valid)
                            {
                                Cache.twitch_Access_Token = accessToken;
                                Cache.twitch_Client_ID = Client_ID;

                                if (await Helper.Twitch.IsAccessTokenValid())
                                {
                                    txtBox_Settings_Twitch_Access_Token.Text = Cache.twitch_Access_Token;
                                    txtBox_Settings_Twitch_Client_ID.Text = Cache.twitch_Client_ID;
                                    JObject twitchJson = new JObject();
                                    twitchJson["twitch_Client_ID"] = Cache.twitch_Client_ID;
                                    twitchJson["twitch_Access_Token"] = Cache.twitch_Access_Token;
                                    File.WriteAllText(Cache.twitch_file, twitchJson.ToString());
                                    MessageBox.Show("Twitch Access Token was valid, Client ID found!");

                                }
                                else
                                {
                                    InvalidateCache();
                                    MessageBox.Show("Twitch Access Token was not valid, please enter again in Settings!");
                                }
                            }
                            else
                            {
                                InvalidateCache();
                                MessageBox.Show("Twitch Access Token was not valid, please enter again in Settings!");
                            }
                        }
                        else
                        {
                            InvalidateCache();
                        }
                    }
                    else
                    {
                        Cache.twitch_Client_ID = clientId;
                        txtBox_Settings_Twitch_Client_ID.Text = Cache.twitch_Client_ID;

                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            Cache.twitch_Access_Token = accessToken;
                            txtBox_Settings_Twitch_Access_Token.Text = Cache.twitch_Access_Token;
                            if (!await Helper.Twitch.IsAccessTokenValid())
                            {
                                InvalidateCache();
                                MessageBox.Show("Twitch Access Token was not valid, please enter again in Settings!");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Twitch Client ID found! Go to Settings and click Verify");
                        }
                    }
                }
                catch (Exception)
                {
                    InvalidateCache();
                }
            }
        }
        
        void InvalidateCache()
        {
            txtBox_Settings_Twitch_Access_Token.Text = "";
            txtBox_Settings_Twitch_Client_ID.Text = "";
            Cache.twitch_Client_ID = "";
            Cache.twitch_Access_Token = "";
            File.Delete(Cache.twitch_file);
        }
        
        private void CheckBox_unlock_type_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2CheckBox changedCheckBox)
            {
                if (changedCheckBox.Checked)
                {
                    switch (changedCheckBox.Name)
                    {
                        case "Chkbox_Unlocker_unlock_type_all":
                            Cache.Unlocker_unlock_type_all = true;
                            ChkBox_Unlocker_unlock_type_Only_DLC.CheckedChanged -= CheckBox_unlock_type_CheckedChanged;
                            Cache.Unlocker_unlock_type_Only_DLC = false;
                            ChkBox_Unlocker_unlock_type_Only_DLC.Checked = false;
                            ChkBox_Unlocker_unlock_type_Only_DLC.CheckedChanged += CheckBox_unlock_type_CheckedChanged;
                            Settings.UnlockerPageSettings.unlock_type_all = true;
                            Settings.UnlockerPageSettings.unlock_type_Only_DLC = false;
                            SettingsManager.SaveSettings();
                            break;
                        case "ChkBox_Unlocker_unlock_type_Only_DLC":
                            Cache.Unlocker_unlock_type_Only_DLC = true;
                            Chkbox_Unlocker_unlock_type_all.CheckedChanged -= CheckBox_unlock_type_CheckedChanged;
                            Cache.Unlocker_unlock_type_all = false;
                            Chkbox_Unlocker_unlock_type_all.Checked = false;
                            Chkbox_Unlocker_unlock_type_all.CheckedChanged += CheckBox_unlock_type_CheckedChanged;
                            Settings.UnlockerPageSettings.unlock_type_all = false;
                            Settings.UnlockerPageSettings.unlock_type_Only_DLC = true;
                            SettingsManager.SaveSettings();
                            break;
                    }
                }
                else
                {
                    switch (changedCheckBox.Name)
                    {
                        case "Chkbox_Unlocker_unlock_type_all":
                            Cache.Unlocker_unlock_type_all = false;
                            Settings.UnlockerPageSettings.unlock_type_all = false;
                            SettingsManager.SaveSettings();
                            break;
                        case "ChkBox_Unlocker_unlock_type_Only_DLC":
                            Cache.Unlocker_unlock_type_Only_DLC = false;
                            Settings.UnlockerPageSettings.unlock_type_Only_DLC = false;
                            SettingsManager.SaveSettings();
                            break;
                    }
                }
            }
        }

        private void LoadLabels()
        {
            // Authentication removed - stub implementation
            lbl_Username.Text = Account.Username;
            lbl_Last_Login.Text = DateTime.Now.ToString(CultureInfo.InvariantCulture);
        }

       


        // Event Handlers
        private void btn_Close_Click(object sender, EventArgs e)
        {
          
                Fiddler.Stop();
                // Authentication removed
                Cache.Closing = true;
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

        private void btn_Minimize_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_Minimize_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void panel1_MouseDown_1(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void btn_Log_Out_Click(object sender, EventArgs e)
        {
              
                accountForm.Close();
                ClearLoginData();
                Cache.Closing = true;
                if (streamSniping != null) {
                    streamSniping.Reset();
                 }
                Cache.snipeThread = null;
                Fiddler.Stop();
                Account account = new Account();
                account.Show();
                this.Close();
         }

        private void ClearLoginData()
        {
            // Authentication system removed - no login data to clear
        }

        private void txtBox_Unlocker_Spoofer_Currency_cells_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBox(txtBox_Unlocker_Spoofer_Currency_cells, out Cache.Unlocker_Spoofer_Currency_cells);
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_cells = Cache.Unlocker_Spoofer_Currency_cells;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Spoofer_Currency_bloodpoints_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBox(txtBox_Unlocker_Spoofer_Currency_bloodpoints, out Cache.Unlocker_Spoofer_Currency_bloodpoints);
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_bloodpoints = Cache.Unlocker_Spoofer_Currency_bloodpoints;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Spoofer_Currency_shards_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBox(txtBox_Unlocker_Spoofer_Currency_shards, out Cache.Unlocker_Spoofer_Currency_shards);
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Currency_shards = Cache.Unlocker_Spoofer_Currency_shards;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Spoofer_Level_level_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBoxInt(txtBox_Unlocker_Spoofer_Level_level, out Cache.Unlocker_Spoofer_Level_level, 99);
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_level = Cache.Unlocker_Spoofer_Level_level;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Spoofer_Level_Devotion_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBoxInt(txtBox_Unlocker_Spoofer_Level_Devotion, out Cache.Unlocker_Spoofer_Level_Devotion);
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Level_Devotion = Cache.Unlocker_Spoofer_Level_Devotion;
            SettingsManager.SaveSettings();
        }

        private void FilterAndUpdateTextBox(Guna.UI2.WinForms.Guna2TextBox textBox, out long result, int maxValue = -1)
        {
            string inputText = textBox.Text;
            StringBuilder filteredText = new StringBuilder();

            if (!string.IsNullOrEmpty(inputText))
            {
                foreach (char c in inputText)
                {
                    if (char.IsDigit(c))
                    {
                        filteredText.Append(c);
                    }
                }
            }

            string filteredString = filteredText.ToString().TrimStart('0');

            if (string.IsNullOrEmpty(filteredString))
            {
                filteredString = "0";
            }

            textBox.Text = filteredString;
            textBox.SelectionStart = textBox.Text.Length;

            if (long.TryParse(textBox.Text, out result))
            {
                if (maxValue != -1 && result > maxValue)
                {
                    result = maxValue;
                    textBox.Text = maxValue.ToString();
                }
                else if (result > long.MaxValue)
                {
                    result = long.MaxValue;
                    textBox.Text = long.MaxValue.ToString();
                }
                else if (result < long.MinValue)
                {
                    result = long.MinValue;
                    textBox.Text = long.MinValue.ToString();
                }
            }
            else
            {
                result = 0;
            }
        }

        private void FilterAndUpdateTextBoxInt(Guna.UI2.WinForms.Guna2TextBox textBox, out int result, int maxValue = -1)
        {
            string inputText = textBox.Text;
            StringBuilder filteredText = new StringBuilder();

            if (!string.IsNullOrEmpty(inputText))
            {
                foreach (char c in inputText)
                {
                    if (char.IsDigit(c))
                    {
                        filteredText.Append(c);
                    }
                }
            }

            string filteredString = filteredText.ToString().TrimStart('0');

            if (string.IsNullOrEmpty(filteredString))
            {
                filteredString = "0";
            }

            textBox.Text = filteredString;
            textBox.SelectionStart = textBox.Text.Length;

            if (int.TryParse(textBox.Text, out result))
            {
                if (maxValue != -1 && result > maxValue)
                {
                    result = maxValue;
                    textBox.Text = maxValue.ToString();
                }
                else if (result > int.MaxValue)
                {
                    result = int.MaxValue;
                    textBox.Text = int.MaxValue.ToString();
                }
                else if (result < int.MinValue)
                {
                    result = int.MinValue;
                    textBox.Text = int.MinValue.ToString();
                }
            }
            else
            {
                result = 0;
            }
        }

        private void FilterAndUpdateTextBoxUshort(Guna.UI2.WinForms.Guna2TextBox textBox, out ushort result)
        {
            string inputText = textBox.Text;
            StringBuilder filteredText = new StringBuilder();

            if (!string.IsNullOrEmpty(inputText))
            {
                foreach (char c in inputText)
                {
                    if (char.IsDigit(c))
                    {
                        filteredText.Append(c);
                    }
                }
            }

            string filteredString = filteredText.ToString().TrimStart('0');

            if (string.IsNullOrEmpty(filteredString))
            {
                filteredString = "0";
            }

            if (ulong.TryParse(filteredString, out ulong parsedValue))
            {
                if (parsedValue > ushort.MaxValue)
                {
                    filteredString = ushort.MaxValue.ToString();
                }
            }

            textBox.Text = filteredString;
            textBox.SelectionStart = textBox.Text.Length;

            if (!ushort.TryParse(textBox.Text, out result))
            {
                result = 0;
            }
        }

        private void RadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is Guna.UI2.WinForms.Guna2Button button && button.Checked)
            {
                switch (button.Name)
                {
                    case "btn_menu_Unlocker":
                        MainPanel_Features.SelectedTab = menu_tab_unlocker;
                        break;
                    case "btn_menu_Stream_Sniper":
                        MainPanel_Features.SelectedTab = menu_tab_Stream_Sniper;
                        break;
                    case "btn_menu_player_History":
                        UpdatePlayerHistoryTable();
                        MainPanel_Features.SelectedTab = menu_tab_player_History;
                        break;
                    case "btn_menu_Settings":
                        MainPanel_Features.SelectedTab = menu_tab_Settings;
                        break;
                }
            }
        }

        private void btn_menu_Unlocker_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_menu_Unlocker_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void btn_menu_Stream_Sniper_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_menu_Stream_Sniper_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void btn_menu_Bloodweb_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_menu_Bloodweb_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void btn_menu_Settings_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_menu_Settings_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void btn_Log_Out_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void btn_Log_Out_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void ChkBox_Unlocker_extras_Unlink_Sets_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_extras_Unlink_Sets = ChkBox_Unlocker_extras_Unlink_Sets.Checked;
            Settings.UnlockerPageSettings.extras_Unlink_Sets = Cache.Unlocker_extras_Unlink_Sets;
            SettingsManager.SaveSettings();
        }

        private void ChkBox_Unlocker_extras_Special_Events_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_extras_Special_Events = ChkBox_Unlocker_extras_Special_Events.Checked;
            Settings.UnlockerPageSettings.extras_Special_Events = Cache.Unlocker_extras_Special_Events;
            SettingsManager.SaveSettings();
        }

        private void ChkBox_Unlocker_extras_Killswitch_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_extras_Killswitch = ChkBox_Unlocker_extras_Killswitch.Checked;
            Settings.UnlockerPageSettings.extras_Killswitch = Cache.Unlocker_extras_Killswitch;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Unlocker_Spoof_Options_Region_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoof_Options_Region = Chkbox_Unlocker_Spoof_Options_Region.Checked;
            Settings.UnlockerPageSettings.Spoof_Options_Region = Cache.Unlocker_Spoof_Options_Region;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Unlocker_Spoof_Options_Currencies_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoof_Options_Currencies = Chkbox_Unlocker_Spoof_Options_Currencies.Checked;
            Settings.UnlockerPageSettings.Spoof_Options_Currencies = Cache.Unlocker_Spoof_Options_Currencies;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Unlocker_Spoof_Options_Level_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoof_Options_Level = Chkbox_Unlocker_Spoof_Options_Level.Checked;
            Settings.UnlockerPageSettings.Spoof_Options_Level = Cache.Unlocker_Spoof_Options_Level;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Unlocker_Spoof_Options_Rank_Killer_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoof_Options_Rank = Chkbox_Unlocker_Spoof_Options_Rank.Checked;
            Settings.UnlockerPageSettings.Spoof_Options_Rank = Cache.Unlocker_Spoof_Options_Rank;
            SettingsManager.SaveSettings();
        }

        private void combobox_Unlocker_Spoofer_Region_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoofer_Region = combobox_Unlocker_Spoofer_Region.SelectedItem.ToString();
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Region_index = combobox_Unlocker_Spoofer_Region.SelectedIndex;
            SettingsManager.SaveSettings();
        }

        private void combobox_Unlocker_Spoofer_Rank_Killer_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoofer_Rank_Killer = combobox_Unlocker_Spoofer_Rank_Killer.SelectedItem.ToString();
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Killer_index = combobox_Unlocker_Spoofer_Rank_Killer.SelectedIndex;
            SettingsManager.SaveSettings();
        }

        private void combobox_Unlocker_Spoofer_Rank_Survivor_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Spoofer_Rank_Survivor = combobox_Unlocker_Spoofer_Rank_Survivor.SelectedItem.ToString();
            Settings.UnlockerPageSettings.Unlocker_Spoofer_Rank_Survivor_index = combobox_Unlocker_Spoofer_Rank_Survivor.SelectedIndex;
            SettingsManager.SaveSettings();
        }

        // -- Fiddler -- \\
        public class Fiddler
        {

            public static void Register()
            {
                CertMaker.oCertProvider = Cache.certProvider;
            }

            public static void Start()
            {
                // -- Reset Proxy -- \\
                RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings", true);
                registryKey.SetValue("ProxyEnable", (object)0);
                registryKey.SetValue("ProxyServer", (object)"");

                CONFIG.EnableIPv6 = true;
                CONFIG.ReuseClientSockets = true;
                CONFIG.ReuseServerSockets = true;
                CONFIG.IgnoreServerCertErrors = true;
                CONFIG.DecryptWhichProcesses = ProcessFilterCategories.NonBrowsers;
                FiddlerApplication.BeforeRequest += FiddlerToCatchBeforeRequest;
                FiddlerApplication.ResponseHeadersAvailable += Fiddler_ResponseHeadersAvailable;
                FiddlerApplication.BeforeResponse += Fiddler_BeforeResponse;
                FiddlerApplication.AfterSessionComplete += Fiddler_AfterSessionComplete;
                FiddlerApplication.Log.OnLogString += (sender, args) =>
                    Console.WriteLine($"{args.LogString} : {args.LogLevel}");  
                FiddlerApplication.Startup(new FiddlerCoreStartupSettingsBuilder().ListenOnPort(Cache.PORT).RegisterAsSystemProxy().ChainToUpstreamGateway().DecryptSSL().Build());
            }

            [Obsolete]
            public static void Pause()
            {
                FiddlerApplication.oProxy.Detach();
            }

            [Obsolete]
            public static void Resume()
            {
                FiddlerApplication.oProxy.Attach(out var error);
            }

            public static void Restart()
            {
                Stop();
                Start();
            }

            public static void Stop()
            {
                FiddlerApplication.BeforeRequest -= FiddlerToCatchBeforeRequest;
                FiddlerApplication.ResponseHeadersAvailable -= Fiddler_ResponseHeadersAvailable;
                FiddlerApplication.BeforeResponse -= Fiddler_BeforeResponse;
                //FiddlerApplication.AfterSessionComplete -= Fiddler_AfterSessionComplete;
                FiddlerApplication.Shutdown();
            }

            // -- Fiddler Events -- \\

            public static async void FiddlerToCatchBeforeRequest(Session oSession)
            {
                if (!oSession.fullUrl.Contains("bhvrdbd.com")) return;
                // Console.WriteLine(oSession.fullUrl);
                // -- Stream Sniping -- \\
                if (string.IsNullOrEmpty(Cache.DefaultDomain) && (oSession.host.StartsWith("steam") || oSession.host.StartsWith("grdk") || oSession.host.StartsWith("egs")))
                {
                    Cache.DefaultDomain = oSession.host;
                }
                // -- Cookie Grabbing Stuff -- \\
                var cookie = oSession.oRequest["Cookie"];
                if (cookie != null && cookie.StartsWith("bhvrSession="))
                {
                    var newBhvrSession = cookie.Replace("bhvrSession=", "");
                    if (Cache.LastBhvrSession != newBhvrSession)
                    {
                        Output("Got cookie");
                        Cache.LastBhvrSession = newBhvrSession;
                    }
                }

                if (oSession.fullUrl.EndsWith("/queue") && StreamSniper)
                {
                    if (!Cache.Searching)
                    {
                        Output("Getting cookie");
                        string region = Cache.Unlocker_Spoof_Options_Region ? Cache.Unlocker_Spoofer_Region : "Automatic";
                        Cache.bhvrSession = oSession.oRequest["Cookie"].Replace("bhvrSession=", "");
                        Cache.LastBhvrSession = Cache.bhvrSession;
                        Cache.queueRequest = Encoding.UTF8.GetString(oSession.requestBodyBytes);
                        string latency = "";
                        if (region != "Automatic")
                        {
                            latency = Helper.GetLatencyForRegion(Cache.queueRequest, region);
                            Cache.queueRequest = Regex.Replace(Cache.queueRequest, "latency\":([0-9]+)", "latency\":1000");
                            Cache.queueRequest = Cache.queueRequest.Replace("\"latency\":1000,\"regionName\":\"" + region + "\"", "\"latency\":10,\"regionName\":\"" + region + "\"");
                            oSession.utilSetRequestBody(Cache.queueRequest);
                        }
                        var result = Helper.ExtractInfoFromQueueRequestJson(Cache.queueRequest);
                        if (string.IsNullOrEmpty(latency))
                        {
                            latency = result.lowestLatency.ToString();
                        }
                        Cache.queueRequest = Cache.queueRequest.Replace("\"checkOnly\":false", "\"checkOnly\":true");

                        if (Instance != null)
                        {
                            Instance.UpdateLabel_lbl_Unlocker_Spoofer_Region_current_Region_change(result.lowestLatencyRegion);
                            Instance.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Region("Region: " + result.lowestLatencyRegion);
                            Instance.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Character("Char.: " + result.characterName);
                            Instance.UpdateLabel_lbl_Stream_Sniper_Queue_Information_Ping("Ping: " + latency + "ms");
                        }
                        Cache.Searching = true;
                    }
                    else
                    {
                        Output("Queueing");
                        await oSession.utilCreateResponseAndBypassServerAsync();
                        oSession.responseCode = 200;
                    }
                }
                else if (oSession.fullUrl.EndsWith("/queue/cancel"))
                {
                    Cache.Searching = false;
                    Cache.MakeReset = true;
                }

                // -- Spoofer -- \\
                if (oSession.uriContains("/api/v1/wallet/currencies") && Cache.Unlocker_Spoof_Options_Currencies)
                {
                    await oSession.utilCreateResponseAndBypassServerAsync();
                    string Response = "{\"list\":[{\"balance\":"
                                           + Cache.Unlocker_Spoofer_Currency_shards
                                           + ",\"currency\":\"Shards\"},{\"balance\":"
                                           + Cache.Unlocker_Spoofer_Currency_cells
                                           + ",\"currency\":\"Cells\"},{\"balance\":"
                                           + Cache.Unlocker_Spoofer_Currency_bloodpoints
                                           + ",\"currency\":\"BonusBloodpoints\"},{\"balance\":" +
                                           "0,\"currency\":\"Bloodpoints\"}]}";
                    oSession.utilSetResponseBody(Response);
                }
                if (oSession.uriContains("/api/v1/dbd-player-card") && Cache.Unlocker_unlock_type_all)
                {
                    await oSession.utilCreateResponseAndBypassServerAsync();

                    if (oSession.url.EndsWith("/set"))
                    {
                        string requestBody = oSession.GetRequestBodyAsString();
                        Cache.PlayerCard = requestBody;
                        oSession.utilSetResponseBody(requestBody);
                    }
                    else if (oSession.url.EndsWith("/get"))
                        if (Cache.PlayerCard != null)
                            oSession.utilSetResponseBody(Cache.PlayerCard);
                }

                if (oSession.uriContains("/api/v1/extensions/playerLevels/getPlayerLevel") && Cache.Unlocker_Spoof_Options_Level)
                {
                    await oSession.utilCreateResponseAndBypassServerAsync();
                    var (XP, XP_Next) = Helper.CalculateXPForLevel(Cache.Unlocker_Spoofer_Level_level, Cache.Unlocker_Spoofer_Level_Devotion);

                    var queueResponse = new
                    {
                        totalXp = XP,
                        levelVersion = 2,
                        level = Cache.Unlocker_Spoofer_Level_level,
                        prestigeLevel = Cache.Unlocker_Spoofer_Level_Devotion,
                        currentXp = 0,
                        currentXpUpperBound = XP_Next
                    };

                    string jsonResponse = JsonConvert.SerializeObject(queueResponse);
                    oSession.utilSetResponseBody(jsonResponse);
                }

                if (oSession.uriContains("/api/v1/ranks/reset-get-pips-v2") && Cache.Unlocker_Spoof_Options_Rank)
                {
                    await oSession.utilCreateResponseAndBypassServerAsync();
                    int killerpips = Helper.CalculateTotalPipsForRank(Cache.Unlocker_Spoofer_Rank_Killer);
                    int survpips = Helper.CalculateTotalPipsForRank(Cache.Unlocker_Spoofer_Rank_Survivor);
                    int resetTime = Helper.CalculateNextResetTimeUnix();
                    string Response = "{\"nextRankResetDate\":1726239600,\"pips\":{\"survivorPips\":spip,\"killerPips\":kpip},\"seasonRefresh\":false}";
                    Response = Response.Replace("spip", survpips.ToString());
                    Response = Response.Replace("kpip", killerpips.ToString());
                    Response = Response.Replace("1726239600", resetTime.ToString());
                    oSession.utilSetResponseBody(Response);
                }

                // -- Unlocker -- \\
                if (oSession.uriContains("api/v1/dbd-inventories/all"))
                {
                    await oSession.utilCreateResponseAndBypassServerAsync();
                    if (Cache.Unlocker_unlock_type_all)
                        oSession.utilSetResponseBody(new WebClient().DownloadString(
                            new Uri("YOUR_INVENTORY_URL_HERE")));
                    else if (Cache.Unlocker_unlock_type_Only_DLC)
                        oSession.utilSetResponseBody(new WebClient().DownloadString(
                            new Uri("YOUR_DLC_INVENTORY_URL_HERE")));
                    return;
                }
                if (Cache.Unlocker_unlock_type_all)
                {
                    if (Cache.Unlocker_extras_Unlink_Sets && oSession.uriContains("cdn.live") && 
                        oSession.uriContains("/catalog.json"))
                    {
                        await oSession.utilCreateResponseAndBypassServerAsync();
                        // oSession.utilSetkResponseBody(new WebClient().DownloadString(new Uri("YOUR_CATALOG_URL_HERE")));
                        return;
                    }

                    if (Cache.Unlocker_extras_Killswitch && oSession.uriContains("/itemsKillswitch.json"))
                    {
                        await oSession.utilCreateResponseAndBypassServerAsync();
                        // oSession.utilSetResponseBody(new WebClient().DownloadString(new Uri("YOUR_KILLSWITCH_URL_HERE")));
                        return;
                    }

                    if (Cache.Unlocker_extras_Special_Events && oSession.uriContains("/specialEventsContent.json"))
                    {
                        await oSession.utilCreateResponseAndBypassServerAsync();
                        // oSession.utilSetResponseBody(new WebClient().DownloadString(new Uri("YOUR_SPECIAL_EVENTS_URL_HERE")));
                        return;
                    }

                    if (oSession.uriContains("/dbd-character-data/get-all"))
                    {
                        try
                        {
                            await oSession.utilCreateResponseAndBypassServerAsync();
                            var getAllContent = new WebClient().DownloadString(
                                new Uri("YOUR_GETALL_URL_HERE"));
                            var getAllJson = JObject.Parse(getAllContent);
                            bool makePrestige = false;
                            bool loadfromList = false;
                            if (Cache.prestigeList.Count < 1)
                            {
                                makePrestige = true;
                            }
                            else
                            {
                                loadfromList = true;
                            }

                            if (makePrestige)
                            {
                                Cache.prestigeList = new List<string>();

                                foreach (var character in getAllJson["list"])
                                {
                                    string adding = character["characterName"].ToString();
                                    int rnumber = random.Next(0, 100);
                                    if (Cache.Unlocker_Prestige_Random)
                                    {
                                        character["prestigeLevel"] = rnumber;
                                        adding = adding + "--" + rnumber;

                                    }
                                    else
                                    {
                                        character["prestigeLevel"] = Cache.Unlocker_Prestige;
                                        adding = adding + "--" + Cache.Unlocker_Prestige;
                                    }

                                    if (makePrestige) Cache.prestigeList.Add(adding);
                                    //foreach (var item in character["characterItems"])
                                    //{
                                    //    if (item["Quantity"].ToObject<int>() != 100) continue;
                                    //    item["Quantity"] = 120 - 100;
                                    //}
                                }
                            }
                            else if (loadfromList)
                            {
                                foreach (var character in getAllJson["list"])
                                {
                                    foreach (string car in Cache.prestigeList)
                                    {
                                        if (car.Contains(character["CharacterName"].ToString()))
                                        {
                                            character["prestigeLevel"] =
                                                car.Replace(character["CharacterName"].ToString() + "--", "");
                                            break;
                                        }
                                    }
                                }
                            }

                            oSession.utilSetResponseBody(getAllJson.ToString());
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }

                    if (oSession.uriContains("api/v1/dbd-character-data/bloodweb"))
                    {
                        await oSession.utilCreateResponseAndBypassServerAsync();

                        oSession.utilDecodeRequest();

                        string requestBody = oSession.GetRequestBodyAsString();
                        JObject json = JObject.Parse(requestBody);
                        string characterName = (string)json["characterName"];

                        var bloodwebContent = new WebClient().DownloadString(new Uri("YOUR_BLOODWEB_URL_HERE"));
                        JObject bloodwebJson = JObject.Parse(bloodwebContent);
                        bloodwebJson["characterName"] = characterName;
                        if (Cache.prestigeList.Count > 0)
                        {
                            foreach (string car in Cache.prestigeList)
                            {
                                if (car.Contains(characterName))
                                {
                                    bloodwebJson["prestigeLevel"] = car.Replace(characterName + "--", "");
                                    break;
                                }
                            }
                        }

                        oSession.utilSetResponseBody(JsonConvert.SerializeObject(bloodwebJson));
                    }
                }
                else if (Cache.Unlocker_unlock_type_Only_DLC)
                {
                    if (oSession.uriContains("api/v1/dbd-character-data/bloodweb"))
                    {
                        await oSession.utilCreateResponseAndBypassServerAsync();
                        oSession.utilDecodeRequest();
                        string requestBody = oSession.GetRequestBodyAsString();
                        JObject json = JObject.Parse(requestBody);
                        string characterName = (string)json["characterName"];
                        var bloodwebContent = new WebClient().DownloadString(new Uri("YOUR_BLOODWEB_URL_HERE"));
                        JObject bloodwebJson = JObject.Parse(bloodwebContent);
                        bloodwebJson["characterName"] = characterName;
                        bloodwebJson["legacyPrestigeLevel"] = 0;

                        oSession.utilSetResponseBody(JsonConvert.SerializeObject(bloodwebJson));
                    }
                }
            }

            private static void Output(string v)
            {
                if (streamSniping != null)
                    streamSniping.Output(v);
            }

            private static void Fiddler_AfterSessionComplete(Session oSession)
            {

            }

            public static void Fiddler_ResponseHeadersAvailable(Session oSession)
            {
                if (!oSession.fullUrl.EndsWith("/queue") && (!oSession.uriContains("epic/id/v2/sdk/accounts?accountId=") && !Cache.Unlocker_NameChanger) && !oSession.fullUrl.EndsWith("client-strings.xboxlive.com/system/strings/validate"))
                    return;
                oSession.bBufferResponse = true;
            }

            public static void Fiddler_BeforeResponse(Session oSession)
            {
                if (oSession.fullUrl.EndsWith("client-strings.xboxlive.com/system/strings/validate") && Cache.Unlocker_Censor_Remover)
                {
                    oSession.utilSetResponseBody("{\"verifyStringResult\":[{\"resultCode\":0,\"offendingString\":null}]}");
                }
                    if (oSession.uriContains("epic/id/v2/sdk/accounts?accountId="))
                {
                    if (Cache.Unlocker_NameChanger)
                    {
                        oSession.utilDecodeResponse();
                        var bodyAsString = oSession.GetResponseBodyAsString();
                        if (string.IsNullOrEmpty(bodyAsString)) return;
                        string bodyAsString2 = RemoveSquareBracketsFromBody(bodyAsString);
                        var account = JObject.Parse(bodyAsString2);
                        if (account == null) return;
                        var oldName = account["displayName"]?.ToString() ?? "";

                        var playerName = string.IsNullOrEmpty(Cache.Unlocker_NameChanger_Name)
                            ? oldName
                            : Cache.Unlocker_NameChanger_Name;
                        oSession.utilSetResponseBody(bodyAsString.Replace(oldName, playerName));
                    }
                }
                if (oSession.fullUrl.Contains("/api/v1/playername") && !oSession.fullUrl.Contains("/api/v1/playername/search/crossplatformv2?playerName="))
                {
                    try
                    {
                        string playerresponse = Encoding.UTF8.GetString(oSession.responseBodyBytes);
                        JObject json = JObject.Parse(playerresponse);
                        string playerId = json["userId"].ToString();
                        if (Cache.UserID != playerId)
                        {
                            Cache.UserID = playerId;
                        }
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }

                if (oSession.fullUrl.EndsWith("/queue") && StreamSniper)
                {
                    if (Cache.TargetFound && Cache.TargetQueueData.Length > 0)
                    {
                        oSession.utilDecodeResponse();
                        oSession.utilSetResponseBody(Cache.TargetQueueData);

                        // DO something when joining lobby \\
                        Cache.WaitForJoiningLobby = false;
                        Cache.Searching = false;
                        Cache.TargetQueueData = "";
                        Cache.Stopping = true;
                        Cache.JoinLobby = true;
                    }
                    else if (Cache.queueResponse.Length == 0)
                    {
                        Cache.queueResponse = Encoding.UTF8.GetString(oSession.responseBodyBytes);
                    }
                    else
                    {
                        oSession.utilDecodeResponse();
                        oSession.utilSetResponseBody(Cache.queueResponse);
                    }
                }

                if (oSession.fullUrl.Contains("/api/v1/match/"))
                {
                    if(Cache.currentlyProcessingmatchData)
                    {
                        return;
                    }
                    Cache.currentlyProcessingmatchData = true;
                    string match_response = Encoding.UTF8.GetString(oSession.responseBodyBytes);
                    JObject json = JObject.Parse(match_response);
                    JArray sideA = (JArray)json["sideA"];
                    JArray sideB = (JArray)json["sideB"];
                    JArray allPlayers = new JArray();
                    allPlayers.Merge(sideA);
                    allPlayers.Merge(sideB);
                    int KillerCount = (int)json["props"]["countA"];
                    int SurvivorCount = (int)json["props"]["countB"];
                    string matchId = (string)json["matchId"];
                    Lobby t = new Lobby(KillerCount, SurvivorCount, matchId);

                    // Populate Killers
                    for (int i = 0; i < sideA.Count; i++)
                    {
                        string playerId = (string)sideA[i];
                        t.Killers[i] = new Killer
                        {
                            PlayerID = playerId
                        };
                    }

                    // Populate Survivors
                    for (int i = 0; i < sideB.Count; i++)
                    {
                        string playerId = (string)sideB[i];
                        t.Survivors[i] = new Survivor
                        {
                            PlayerID = playerId
                        };
                    }

                    // Fill in player information for Killers and Survivors
                    foreach (JToken player in allPlayers)
                    {
                        string playerId = (string)player;
                        JObject playerInfo = JObject.Parse(Requests.GetNicknameByCloudID(playerId));
                        string playerName = (string)playerInfo["playerName"];
                        string steamID = "";

                        if (playerInfo["providerPlayerNames"] != null && playerInfo["providerPlayerNames"]["steam"] != null)
                        {
                            string steamInfo = Requests.GetSteamByCloudID(playerId);
                            if (steamInfo.Contains("\"providerId\":"))
                            {
                                steamID = (string)JObject.Parse(steamInfo)["providerId"];
                            }
                        }

                        if (t.Killers.Any(k => k.PlayerID == playerId))
                        {
                            var killer = t.Killers.First(k => k.PlayerID == playerId);
                            killer.PlayerName = string.IsNullOrEmpty(playerName) ? "" : playerName;
                            killer.SteamID = string.IsNullOrEmpty(steamID) ? "" : steamID;
                        }
                        else if (t.Survivors.Any(s => s.PlayerID == playerId))
                        {
                            var survivor = t.Survivors.First(s => s.PlayerID == playerId);
                            survivor.PlayerName = string.IsNullOrEmpty(playerName) ? "" : playerName;
                            survivor.SteamID = string.IsNullOrEmpty(steamID) ? "" : steamID;
                        }
                    }

                    Lobby l = Cache.currentLobby;
                    bool playerListChanged = false; // Flag to detect player list changes
                    if(l == null)
                    {
                        l = Cache.lastLobby;
                    }
                    if (l != null)
                    {
                        // Check if players joined or left the lobby
                        var currentPlayerIds = t.Killers.Select(k => k.PlayerID).Union(t.Survivors.Select(s => s.PlayerID)).ToList();
                        var cachedPlayerIds = l.Killers.Select(k => k.PlayerID).Union(l.Survivors.Select(s => s.PlayerID)).ToList();

                        // Check for new players
                        if (currentPlayerIds.Except(cachedPlayerIds).Any() || cachedPlayerIds.Except(currentPlayerIds).Any())
                        {
                            playerListChanged = true; // New players or players left
                        }

                        // Sync Found status from the cached lobby
                        foreach (var killer in t.Killers)
                        {
                            var cachedKiller = l.Killers.FirstOrDefault(k => k.PlayerID == killer.PlayerID);
                            if (cachedKiller != null)
                            {
                                //MessageBox.Show("Killer: " + cachedKiller.Found);
                                killer.Found = cachedKiller.Found;                            
                            }
                        }

                        foreach (var survivor in t.Survivors)
                        {
                            var cachedSurvivor = l.Survivors.FirstOrDefault(s => s.PlayerID == survivor.PlayerID);
                            if (cachedSurvivor != null)
                            {
                                //MessageBox.Show("Survivor: " + cachedSurvivor.Found);
                                survivor.Found = cachedSurvivor.Found;
                            }
                        }
                    }
                    else
                    {
                        playerListChanged = false;
                    }
                    // Update the current lobby to the new one
                    Cache.currentLobby = t;
                    Cache.currentlyProcessingmatchData = false;
                    // Trigger the player list update function if there were changes
                    if (playerListChanged)
                    {
                        Helper.UpdateCurrentLobbyTable(launcher);
                    }
                }

            }
        }
        private void Chkbox_Stream_Sniper_Options_Check_Include_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Stream_Sniper_Options_Check_Include = Chkbox_Stream_Sniper_Options_Check_Include.Checked;
            Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Include = Cache.Stream_Sniper_Options_Check_Include;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Stream_Sniper_Options_Check_Exclude_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Stream_Sniper_Options_Check_Exclude = Chkbox_Stream_Sniper_Options_Check_Exclude.Checked;
            Settings.StreamSniperPageSettings.Stream_Sniper_Options_Check_Exclude = Cache.Stream_Sniper_Options_Check_Exclude;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Stream_Sniper_Twitch_live_checker_Steam_Profile_CheckedChanged_1(object sender, EventArgs e)
        {
            Cache.Stream_Sniper_Twitch_live_checker_Steam_Profile = Chkbox_Stream_Sniper_Twitch_live_checker_Steam_Profile.Checked;
            Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Steam_Profile = Cache.Stream_Sniper_Twitch_live_checker_Steam_Profile;
            SettingsManager.SaveSettings();
        }
        
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            //SettingsManager.SaveSettings();
            //SettingsManager.LoadSettings();
            MessageBox.Show(Cache.Unlocker_Spoof_Options_Region.ToString());
            MessageBox.Show(Settings.UnlockerPageSettings.Spoof_Options_Region.ToString());
            //List<HistoryPlayer> pList = Helper.PlayerHistory.DeserializePlayers(Cache.player_history_file);
            //
            //using (StreamWriter writer = new StreamWriter("Players.txt"))
            //{
            //    foreach (HistoryPlayer player in pList)
            //    {
            //        string playerName = player.PlayerName.Split('#')[0];
            //        writer.WriteLine(playerName);
            //    }
            //}
            //
            //using (StreamWriter writer = new StreamWriter("NormalizedPlayers.txt"))
            //{
            //    foreach (HistoryPlayer player in pList)
            //    {
            //        string playerName = player.PlayerName.Split('#')[0];
            //        string normalizedPlayerName = Helper.Twitch.NormalizeUsername(playerName);
            //        writer.WriteLine(normalizedPlayerName);
            //    }
            //}
            //
            //List<string> normalizedPlayers = new List<string>();
            //foreach (HistoryPlayer player in pList)
            //{
            //    string playerName = player.PlayerName.Split('#')[0];
            //    string normalizedPlayerName = Helper.Twitch.NormalizeUsername(playerName);
            //    normalizedPlayers.Add(normalizedPlayerName);
            //}
            //using (StreamWriter writer = new StreamWriter("TwitchSearchNames.txt"))
            //{
            //    foreach (string player in normalizedPlayers)
            //    {
            //        List<string> fList = Helper.Twitch.UsernameFinder(player);
            //        if (fList == null) continue;
            //
            //        writer.WriteLine("");
            //        writer.WriteLine("");
            //        writer.WriteLine("Normal Playername: " + player);
            //        foreach (string foundPlayer in fList)
            //        {
            //            writer.WriteLine("playername: " + foundPlayer);
            //        }
            //    }
            //}
        }

        private void txtBox_Stream_Sniper_Search_Player_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_Stream_Sniper_Search_Player_Search.PerformClick();
            }
        }
        
        private void btn_Stream_Sniper_Search_Player_Search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Cache.LastBhvrSession)) return;
            if (string.IsNullOrEmpty(txtBox_Stream_Sniper_Search_Player.Text)) return;
            int index = 0;
            string json = Helper.Requests.SearchForUser(txtBox_Stream_Sniper_Search_Player.Text);
            JObject obj = JObject.Parse(json);
            playerSearch = new PlayerSearch(obj["total"].ToObject<int>());
            foreach (var result in obj["results"])
            {
                string playerName = result["playerName"].ToString();
                string CloudId = result["userId"].ToString();
                string SteamId = "";
                if (result["providerPlayerNames"] != null && result["providerPlayerNames"]["steam"] != null)
                {
                    string steamInfo = Helper.Requests.GetSteamByCloudID(CloudId);
                    if (steamInfo.Contains("\"providerId\":"))
                    {
                        SteamId = (string)JObject.Parse(steamInfo)["providerId"];
                    }
                }
                if (string.IsNullOrEmpty(SteamId))
                {
                    // TODO: Handle the case when SteamId is null or empty
                }
                playerSearch.players[index] = new Player(playerName, CloudId, SteamId);
                index++;
            }
            UpdateSearchResults();
        }

        private void UpdateSearchResults()
        {
            table_Stream_Sniper_Search_Results.Rows.Clear();
            foreach (var player in playerSearch.players)
            {
                table_Stream_Sniper_Search_Results.Rows.Add(player.PlayerName, player.CloudId, player.SteamId);
            }
        }

        private void table_Stream_Sniper_Exclude_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == table_Stream_Sniper_Exclude.Columns["btn_Exclude_Delete"].Index && e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Exclude.Rows.Count)
            {
                string playerName = table_Stream_Sniper_Exclude.Rows[e.RowIndex].Cells["lbl_Exclude_Playername"].Value.ToString();
                string CloudId = table_Stream_Sniper_Exclude.Rows[e.RowIndex].Cells["lbl_Exclude_CloudId"].Value.ToString();
                string SteamId = table_Stream_Sniper_Exclude.Rows[e.RowIndex].Cells["lbl_Exclude_SteamId"].Value.ToString();

                Helper.IncludeExcludeList.Exclude.Remove(playerName, CloudId, SteamId);
                UpdateExcludeTable();
            }
        }

        private void table_Stream_Sniper_Include_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == table_Stream_Sniper_Include.Columns["btn_Include_Delete"].Index && e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Include.Rows.Count)
            {
                string playerName = table_Stream_Sniper_Include.Rows[e.RowIndex].Cells["lbl_Include_Playername"].Value.ToString();
                string CloudId = table_Stream_Sniper_Include.Rows[e.RowIndex].Cells["lbl_Include_CloudId"].Value.ToString();
                string SteamId = table_Stream_Sniper_Include.Rows[e.RowIndex].Cells["lbl_Include_SteamId"].Value.ToString();

                Helper.IncludeExcludeList.Include.Remove(playerName, CloudId, SteamId);
                UpdateIncludeTable();
            }
        }

        private void table_Stream_Sniper_Search_Results_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Search_Results.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Search_Results.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Search_Results.Columns[e.ColumnIndex].Name;

                if (columnName == "btn_Search_Include")
                {
                    string playerNameEX = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_Playername"].Value.ToString();
                    string cloudIdEX = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_CloudId"].Value.ToString();
                    string steamIdEX = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_SteamId"].Value.ToString();
                    Helper.IncludeExcludeList.Include.Add(string.IsNullOrEmpty(playerNameEX) ? "" : playerNameEX, string.IsNullOrEmpty(cloudIdEX) ? "" : cloudIdEX, string.IsNullOrEmpty(steamIdEX) ? "" : steamIdEX);
                    UpdateIncludeTable();
                }
                else if (columnName == "btn_Search_Exclude")
                {
                    string playerNameIN = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_Playername"].Value.ToString();
                    string cloudIdIN = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_CloudId"].Value.ToString();
                    string steamIdIN = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Search_Player_SteamId"].Value.ToString();
                    Helper.IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(playerNameIN) ? "" : playerNameIN, string.IsNullOrEmpty(cloudIdIN) ? "" : cloudIdIN, string.IsNullOrEmpty(steamIdIN) ? "" : steamIdIN);
                    UpdateExcludeTable();
                }
            }
        }

        private void table_Stream_Sniper_Search_Results_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Search_Results.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Search_Results.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Search_Results.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Search_Include" || columnName == "btn_Search_Exclude") return;
                var cellValue = table_Stream_Sniper_Search_Results.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                if (columnName == "lbl_Stream_Sniper_Search_Player_CloudId" || columnName == "lbl_Stream_Sniper_Search_Player_Playername")
                {
                    Clipboard.SetText(cellValue);
                }
                else if (columnName == "lbl_Stream_Sniper_Search_Player_SteamId")
                {
                    Clipboard.SetText(cellValue);
                    var processStartInfo = new ProcessStartInfo()
                    {
                        FileName = "https://steamcommunity.com/profiles/" + cellValue + "/",
                        UseShellExecute = true,
                    };
                    Process.Start(processStartInfo);
                }
            }
        }

        private void btn_Stream_Sniper_Add_to_Include_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Cache.LastBhvrSession) && !string.IsNullOrEmpty(Cache.DefaultDomain))
            {
                if (!string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) && (string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) || string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text)))
                {
                    string playerId = txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text;
                    string playerName = "";
                    string steamId = "";
                    JObject playerInfo = JObject.Parse(Requests.GetNicknameByCloudID(playerId));
                    if (string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text))
                    {
                        playerName = (string)playerInfo["playerName"] ?? "";
                    }
                    if (playerInfo["providerPlayerNames"] != null && playerInfo["providerPlayerNames"]["steam"] != null)
                    {
                        string steamInfo = Requests.GetSteamByCloudID(playerId);
                        if (steamInfo.Contains("\"providerId\":"))
                        {
                            steamId = (string)JObject.Parse(steamInfo)["providerId"];
                        }
                    }
                    IncludeExcludeList.Include.Add(playerName, playerId, steamId);
                }
                else
                {
                    IncludeExcludeList.Include.Add(string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text);
                }
            }
            else
            {
                IncludeExcludeList.Include.Add(string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text);
            }
            UpdateIncludeTable();
        }

        private void btn_Stream_Sniper_Add_to_Exclude_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Cache.LastBhvrSession))
            {
                if (!string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) && (string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) || string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text)))
                {
                    string playerId = txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text;
                    string playerName = "";
                    string steamId = "";
                    JObject playerInfo = JObject.Parse(Requests.GetNicknameByCloudID(playerId));
                    if (string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text))
                    {
                        playerName = (string)playerInfo["playerName"] ?? "";
                    }
                    if (playerInfo["providerPlayerNames"] != null && playerInfo["providerPlayerNames"]["steam"] != null)
                    {
                        string steamInfo = Requests.GetSteamByCloudID(playerId);
                        if (steamInfo.Contains("\"providerId\":"))
                        {
                            steamId = (string)JObject.Parse(steamInfo)["providerId"];
                        }
                    }
                    IncludeExcludeList.Exclude.Add(playerName, playerId, steamId);
                }
                else
                {
                    IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text);
                }
            }
            else
            {
                IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_Playername.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_CloudId.Text, string.IsNullOrEmpty(txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text) ? "" : txtBox_Stream_Sniper_Add_to_Include_Exclude_SteamId.Text);
            }
            UpdateExcludeTable();
        }

        public void UpdateCurrentLobbyTable()
        {
            table_Stream_Sniper_Lobby_Info_Killer.Invoke((MethodInvoker)delegate
            {
                table_Stream_Sniper_Lobby_Info_Killer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                table_Stream_Sniper_Lobby_Info_Killer.MultiSelect = false;
                
                table_Stream_Sniper_Lobby_Info_Killer.Rows.Clear();
                Lobby clobby = Cache.currentLobby;
                int kCount = clobby.Killers.Count();
                for (int i = 0; i < kCount; i++)
                {
                    var killer = clobby.Killers[i];
                    string linksFormatted = killer.Links.Length > 1 ? string.Join("\n", killer.Links) : killer.Links.Length == 1 ? killer.Links[0] : "";
                    int index = table_Stream_Sniper_Lobby_Info_Killer.Rows.Add(clobby.Killers[i].PlayerName, clobby.Killers[i].PlayerID, clobby.Killers[i].SteamID, linksFormatted);
                    if (killer.Found)
                    {
                        //MessageBox.Show("Killer found");
                        table_Stream_Sniper_Lobby_Info_Killer.Rows[index].DefaultCellStyle.ForeColor = Color.Green;
                        table_Stream_Sniper_Lobby_Info_Killer.Rows[index].DefaultCellStyle.SelectionBackColor = Color.White;
                        table_Stream_Sniper_Lobby_Info_Killer.Rows[index].DefaultCellStyle.SelectionForeColor = Color.Green;
                        table_Stream_Sniper_Lobby_Info_Killer.ClearSelection();
                    }
                }
            });

            table_Stream_Sniper_Lobby_Info_Survivor.Invoke((MethodInvoker)delegate
            {
                table_Stream_Sniper_Lobby_Info_Survivor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                table_Stream_Sniper_Lobby_Info_Survivor.MultiSelect = false;

                table_Stream_Sniper_Lobby_Info_Survivor.Rows.Clear();
                Lobby clobby = Cache.currentLobby;
                int sCount = clobby.Survivors.Count();
                for (int i = 0; i < sCount; i++)
                {
                    var survivor = clobby.Survivors[i];
                    string linksFormatted = survivor.Links.Length > 1 ? string.Join("\n", survivor.Links) : survivor.Links.Length == 1 ? survivor.Links[0] : "";
                    int index = table_Stream_Sniper_Lobby_Info_Survivor.Rows.Add(clobby.Survivors[i].PlayerName, clobby.Survivors[i].PlayerID, clobby.Survivors[i].SteamID, linksFormatted);
                    if (survivor.Found)
                    {
                        //MessageBox.Show("Survivor found");
                        table_Stream_Sniper_Lobby_Info_Survivor.Rows[index].DefaultCellStyle.ForeColor = Color.Green;
                        table_Stream_Sniper_Lobby_Info_Survivor.Rows[index].DefaultCellStyle.SelectionBackColor = Color.White;
                        table_Stream_Sniper_Lobby_Info_Survivor.Rows[index].DefaultCellStyle.SelectionForeColor = Color.Green;
                        table_Stream_Sniper_Lobby_Info_Survivor.ClearSelection();
                        table_Stream_Sniper_Lobby_Info_Survivor.InvalidateRow(index);
                    }
                }
            });
        }

        public void UpdateIncludeTable()
        {
            table_Stream_Sniper_Include.Invoke((MethodInvoker)delegate
            {
                table_Stream_Sniper_Include.Rows.Clear();
                List<Player> includePlayerList = Helper.IncludeExcludeList.DeserializePlayers(Cache.streamsniping_include_file);

                if(includePlayerList == null) return;

                foreach (var player in includePlayerList)
                {
                    table_Stream_Sniper_Include.Rows.Add(player.PlayerName, player.CloudId, player.SteamId);
                }
            });
        }

        public void UpdatePlayerHistoryTable()
        {
            table_Player_History.Invoke((MethodInvoker)delegate
            {
                table_Player_History.Rows.Clear();
                List<HistoryPlayer> playerHistoryList = Helper.PlayerHistory.DeserializePlayers(Cache.player_history_file);

                if (playerHistoryList == null) return;

                playerHistoryList = playerHistoryList.OrderByDescending(player => player.TimeAdded).ToList();

                foreach (var player in playerHistoryList)
                {
                    string linksFormatted = player.Links.Length > 1 ? string.Join("\n", player.Links) : player.Links.Length == 1 ? player.Links[0] : "";
                    table_Player_History.Rows.Add(player.TimeAdded,player.MatchId, player.PlayerName, player.CloudId, player.SteamId, linksFormatted);
                }
            });
        }

        public void UpdateExcludeTable()
        {
            table_Stream_Sniper_Exclude.Invoke((MethodInvoker)delegate
            {
                table_Stream_Sniper_Exclude.Rows.Clear();
                List<Player> excludePlayerList = Helper.IncludeExcludeList.DeserializePlayers(Cache.streamsniping_exclude_file);

                if (excludePlayerList == null) return;

                foreach (var player in excludePlayerList)
                {
                    table_Stream_Sniper_Exclude.Rows.Add(player.PlayerName, player.CloudId, player.SteamId);
                }
            });
        }

        private void table_Stream_Sniper_Lobby_Info_Killer_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Lobby_Info_Killer.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Lobby_Info_Killer.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Lobby_Info_Killer.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Current_Lobby_Killer_Exclude" || columnName == "btn_Current_Lobby_Killer_Include") return;
                var cellValue = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();
                

                
                if (columnName == "lbl_Stream_Sniper_Current_Lobby_Killer_CloudId" || columnName == "lbl_Stream_Sniper_Current_Lobby_Killer_Playername")
                {
                    Clipboard.SetText(cellValue);
                }
                else if (columnName == "lbl_Stream_Sniper_Current_Lobby_Killer_SteamID")
                {
                    Clipboard.SetText(cellValue);
                    var processStartInfo = new ProcessStartInfo()
                    {
                        FileName = "https://steamcommunity.com/profiles/" + cellValue + "/",
                        UseShellExecute = true,
                    };
                    Process.Start(processStartInfo);
                    
                }
                else if (columnName == "btn_Stream_Sniper_Twitch_Link_Killer")
                {
                    string[] links = cellValue.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string link in links)
                    {
                        Clipboard.SetText(link);
                         var processStartInfo = new ProcessStartInfo()
                        {
                            FileName = link,
                            UseShellExecute = true,
                        };
                        Process.Start(processStartInfo);
                    }
                }
            }
        }

        private void table_Stream_Sniper_Lobby_Info_Killer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Lobby_Info_Killer.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Lobby_Info_Killer.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Lobby_Info_Killer.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Current_Lobby_Killer_Exclude")
                {
                    string playerNameEX = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_Playername"].Value.ToString();
                    string cloudIdEX = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_CloudId"].Value.ToString();
                    string steamIdEX = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_SteamID"].Value.ToString();
                    Helper.IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(playerNameEX) ? "" : playerNameEX, string.IsNullOrEmpty(cloudIdEX) ? "" : cloudIdEX, string.IsNullOrEmpty(steamIdEX) ? "" : steamIdEX);
                    UpdateExcludeTable();
                }
                else if (columnName == "btn_Current_Lobby_Killer_Include")
                {
                    string playerNameIN = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_Playername"].Value.ToString();
                    string cloudIdIN = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_CloudId"].Value.ToString();
                    string steamIdIN = table_Stream_Sniper_Lobby_Info_Killer.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Killer_SteamID"].Value.ToString();
                    Helper.IncludeExcludeList.Include.Add(string.IsNullOrEmpty(playerNameIN) ? "" : playerNameIN, string.IsNullOrEmpty(cloudIdIN) ? "" : cloudIdIN, string.IsNullOrEmpty(steamIdIN) ? "" : steamIdIN);
                    UpdateIncludeTable();
                }
            }
        }

        private void table_Stream_Sniper_Lobby_Info_Survivor_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Lobby_Info_Survivor.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Lobby_Info_Survivor.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Lobby_Info_Survivor.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Current_Lobby_Survivor_Exclude" || columnName == "btn_Current_Lobby_Survivor_Include") return;
                var cellValue = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                if (columnName == "lbl_Stream_Sniper_Current_Lobby_Survivor_CloudId" || columnName == "lbl_Stream_Sniper_Current_Lobby_Survivor_Playername")
                {
                    Clipboard.SetText(cellValue);
                }
                else if (columnName == "lbl_Stream_Sniper_Current_Lobby_Survivor_SteamID")
                {
                    Clipboard.SetText(cellValue);
                    var processStartInfo = new ProcessStartInfo()
                    {
                        FileName = "https://steamcommunity.com/profiles/" + cellValue + "/",
                        UseShellExecute = true,
                    };
                    Process.Start(processStartInfo);
                 }
                else if (columnName == "btn_Stream_Sniper_Twitch_Link_Survivor")
                {
                    string[] links = cellValue.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string link in links)
                    {
                        Clipboard.SetText(link);
                        var processStartInfo = new ProcessStartInfo()
                        {
                            FileName = link,
                            UseShellExecute = true,
                        };
                        Process.Start(processStartInfo);
                     }
                }
            }
        }

        private void table_Stream_Sniper_Lobby_Info_Survivor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Stream_Sniper_Lobby_Info_Survivor.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Stream_Sniper_Lobby_Info_Survivor.Columns.Count)
            {
                var columnName = table_Stream_Sniper_Lobby_Info_Survivor.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Current_Lobby_Survivor_Exclude")
                {
                    string playerNameEX = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_Playername"].Value.ToString();
                    string cloudIdEX = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_CloudId"].Value.ToString();
                    string steamIdEX = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_SteamID"].Value.ToString();
                    Helper.IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(playerNameEX) ? "" : playerNameEX, string.IsNullOrEmpty(cloudIdEX) ? "" : cloudIdEX, string.IsNullOrEmpty(steamIdEX) ? "" : steamIdEX);
                    UpdateExcludeTable();
                }
                else if (columnName == "btn_Current_Lobby_Survivor_Include")
                {
                    string playerNameIN = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_Playername"].Value.ToString();
                    string cloudIdIN = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_CloudId"].Value.ToString();
                    string steamIdIN = table_Stream_Sniper_Lobby_Info_Survivor.Rows[e.RowIndex].Cells["lbl_Stream_Sniper_Current_Lobby_Survivor_SteamID"].Value.ToString();
                    Helper.IncludeExcludeList.Include.Add(string.IsNullOrEmpty(playerNameIN) ? "" : playerNameIN, string.IsNullOrEmpty(cloudIdIN) ? "" : cloudIdIN, string.IsNullOrEmpty(steamIdIN) ? "" : steamIdIN);
                    UpdateIncludeTable();
                }
            }
        }

        private void table_Player_History_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Player_History.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Player_History.Columns.Count)
            {
                var columnName = table_Player_History.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Player_History_Exclude")
                {
                    string playerNameEX = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_Playername"].Value.ToString();
                    string cloudIdEX = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_CloudId"].Value.ToString();
                    string steamIdEX = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_SteamId"].Value.ToString();
                    Helper.IncludeExcludeList.Exclude.Add(string.IsNullOrEmpty(playerNameEX) ? "" : playerNameEX, string.IsNullOrEmpty(cloudIdEX) ? "" : cloudIdEX, string.IsNullOrEmpty(steamIdEX) ? "" : steamIdEX);
                    UpdateExcludeTable();
                }
                else if (columnName == "btn_Player_History_Include")
                {
                    string playerNameIN = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_Playername"].Value.ToString();
                    string cloudIdIN = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_CloudId"].Value.ToString();
                    string steamIdIN = table_Player_History.Rows[e.RowIndex].Cells["lbl_Player_History_SteamId"].Value.ToString();
                    Helper.IncludeExcludeList.Include.Add(string.IsNullOrEmpty(playerNameIN) ? "" : playerNameIN, string.IsNullOrEmpty(cloudIdIN) ? "" : cloudIdIN, string.IsNullOrEmpty(steamIdIN) ? "" : steamIdIN);
                    UpdateIncludeTable();
                }
            }
        }

        private void table_Player_History_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < table_Player_History.Rows.Count && e.ColumnIndex >= 0 && e.ColumnIndex < table_Player_History.Columns.Count)
            {
                var columnName = table_Player_History.Columns[e.ColumnIndex].Name;
                if (columnName == "btn_Player_History_Exclude" || columnName == "btn_Player_History_Include") return;
                var cellValue = table_Player_History.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

                if (columnName == "lbl_Player_History_Playername" || columnName == "lbl_Player_History_CloudId")
                {
                    Clipboard.SetText(cellValue);
                }
                else if (columnName == "lbl_Player_History_SteamId")
                {
                    Clipboard.SetText(cellValue);
                    var processStartInfo = new ProcessStartInfo()
                    {
                        FileName = "https://steamcommunity.com/profiles/" + cellValue + "/",
                        UseShellExecute = true,
                    };
                    Process.Start(processStartInfo);
                    
                }
                else if (columnName == "lbl_Player_History_Twitch")
                {
                    string[] links = cellValue.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string link in links)
                    {
                        Clipboard.SetText(link);
                        var processStartInfo = new ProcessStartInfo()
                        {
                            FileName = link,
                            UseShellExecute = true,
                        };
                        Process.Start(processStartInfo);
                     }
                }
            }
        }

        private void combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            Cache.StreamSnipeversion = (byte)combobox_Stream_Sniper_Twitch_Live_checker_Stream_check_type.SelectedIndex;
            Settings.StreamSniperPageSettings.StreamSnipeversion = Cache.StreamSnipeversion;
            SettingsManager.SaveSettings();
        }

        private void Chkbox_Stream_Sniping_CheckedChanged(object sender, EventArgs e)
        {
            if (Chkbox_Stream_Sniping.Checked)
            {
                Cache.SetStreamSniping_True = true;
                Cache.SetStreamSniping_False = false;
                Settings.StreamSniperPageSettings.Stream_Snipe = true;
                SettingsManager.SaveSettings();
            }
            else
            {
                Cache.SetStreamSniping_True = false;
                Cache.SetStreamSniping_False = true;
                Settings.StreamSniperPageSettings.Stream_Snipe = false;
                SettingsManager.SaveSettings();
            }
        }
        
        private async void btn_Settings_Twitch_Check_Credentials_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtBox_Settings_Twitch_Client_ID.Text))
            {
                MessageBox.Show("Need Client ID");
                return;
            }

            if (string.IsNullOrEmpty(txtBox_Settings_Twitch_Access_Token.Text))
            {
                // TODO: Replace with your OAuth state value
                string twitch_verify_Link = $"https://id.twitch.tv/oauth2/authorize?response_type=token&client_id={txtBox_Settings_Twitch_Client_ID.Text}&redirect_uri=http://localhost&scope=channel%3Amanage%3Apolls+channel%3Aread%3Apolls&state=YOUR_OAUTH_STATE_HERE";
                Clipboard.SetText(twitch_verify_Link);
                Process.Start(twitch_verify_Link);
                Thread.Sleep(1000);
                string userInput = "";
                using (InputDialogForm inputDialog = new InputDialogForm("Please enter redirected localhost url:"))
                {
                    if (inputDialog.ShowDialog() == DialogResult.OK)
                    {
                        userInput = inputDialog.InputText;
                    }
                }
                if (string.IsNullOrEmpty(userInput))
                {
                    MessageBox.Show("Nothing typed");
                    return;
                }
                if (!userInput.Contains("access_token="))
                {
                    MessageBox.Show("Invalid URL:" + userInput);
                    return;
                }
                else
                {
                    string[] urlParts = userInput.Split(new[] { '#' }, StringSplitOptions.RemoveEmptyEntries);
                    if (urlParts.Length > 1)
                    {
                        string[] urlParams = urlParts[1].Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string param in urlParams)
                        {
                            if (param.StartsWith("access_token=", StringComparison.OrdinalIgnoreCase))
                            {
                                string token = param.Substring("access_token=".Length);
                                txtBox_Settings_Twitch_Access_Token.Text = token;
                                break;
                            }
                        }
                    }
                    Cache.twitch_Client_ID = txtBox_Settings_Twitch_Client_ID.Text;
                    Cache.twitch_Access_Token = txtBox_Settings_Twitch_Access_Token.Text;
                    if(!await Helper.Twitch.IsAccessTokenValid())
                    {
                        Cache.twitch_Client_ID = "";
                        Cache.twitch_Access_Token = "";
                        txtBox_Settings_Twitch_Client_ID.Text = "";
                        txtBox_Settings_Twitch_Access_Token.Text = "";
                    }
                    else
                    {
                        JObject twitchJson = new JObject();
                        twitchJson["twitch_Client_ID"] = Cache.twitch_Client_ID;
                        twitchJson["twitch_Access_Token"] = Cache.twitch_Access_Token;
                        File.WriteAllText(Cache.twitch_file, twitchJson.ToString());
                        MessageBox.Show("Twitch Token and client ID verified!");
                    }
                }
            }
            else
            {
                Cache.twitch_Access_Token = txtBox_Settings_Twitch_Access_Token.Text;
                Cache.twitch_Client_ID = txtBox_Settings_Twitch_Client_ID.Text;
                if (!await Helper.Twitch.IsAccessTokenValid())
                {
                    Cache.twitch_Client_ID = "";
                    txtBox_Settings_Twitch_Client_ID.Text = "";
                    Cache.twitch_Access_Token = "";
                    txtBox_Settings_Twitch_Access_Token.Text = "";
                }
                else
                {
                    JObject twitchJson = new JObject();
                    twitchJson["twitch_Client_ID"] = Cache.twitch_Client_ID;
                    twitchJson["twitch_Access_Token"] = Cache.twitch_Access_Token;
                    File.WriteAllText(Cache.twitch_file, twitchJson.ToString());
                    MessageBox.Show("Twitch Token and client ID verified!");
                }
            }
        }

        private void txtBox_Settings_Port_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBoxUshort(txtBox_Settings_Port, out Cache.PORT);
        }
        
        private void btn_Settings_Port_Save_Click(object sender, EventArgs e)
        {
            JObject portJson = new JObject();
            portJson["Port"] = Cache.PORT;
            File.WriteAllText(Cache.port_file, portJson.ToString());
            Fiddler.Restart();
        }

        private void ChkBox_Settings_Save_Options_Categories_Unlocker_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Settings_Save_Options_Categories_Unlocker = ChkBox_Settings_Save_Options_Categories_Unlocker.Checked;
            SavingOptions.Values.SaveUnlockerPageSettings = Cache.Settings_Save_Options_Categories_Unlocker;
            SettingsManager.SaveSettings();
            SavingOptions.Save();
        }

        private void ChkBox_Settings_Save_Options_Categories_Stream_Sniper_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Settings_Save_Options_Categories_Stream_Sniper = ChkBox_Settings_Save_Options_Categories_Stream_Sniper.Checked;
            SavingOptions.Values.SaveStreamSniperPageSettings = Cache.Settings_Save_Options_Categories_Stream_Sniper;
            SettingsManager.SaveSettings();
            SavingOptions.Save();
        }

        private void ChkBox_Settings_Save_Options_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Settings_Save_Options = ChkBox_Settings_Save_Options.Checked;
            if (!ChkBox_Settings_Save_Options.Checked)
            {
                SavingOptions.Values.SaveSettings = false;
                SavingOptions.Save();
                SettingsManager.SaveSettings();
            }
            else
            {
                SavingOptions.Values.SaveSettings = true;
                SavingOptions.Save();
                SettingsManager.SaveSettings();
            }
            
        }

        private void Chkbox_Stream_Sniper_Twitch_live_checker_Name_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Stream_Sniper_Twitch_live_checker_Name = Chkbox_Stream_Sniper_Twitch_live_checker_Name.Checked;
            Settings.StreamSniperPageSettings.Stream_Sniper_Twitch_live_checker_Name = Cache.Stream_Sniper_Twitch_live_checker_Name;
            SettingsManager.SaveSettings();
        }

        private void ChkBox_Settings_Discord_RPC_CheckedChanged(object sender, EventArgs e)
        {
            Cache.RPC = ChkBox_Settings_Discord_RPC.Checked;
            Settings.SettingsPageSettings.DiscordRPC = Cache.RPC;
            Rpc.Init();
            SettingsManager.SaveSettings();
        }

        private void Settings_Stream_Sniper_Sounds_Switch_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Stream_Sniping_Sound = ChkBox_Settings_Stream_Sniper_Sounds_Switch.Checked;
            Settings.SettingsPageSettings.Stream_Sniping_Sound = Cache.Stream_Sniping_Sound;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Prestige_TextChanged(object sender, EventArgs e)
        {
            FilterAndUpdateTextBoxInt(txtBox_Unlocker_Prestige, out Cache.Unlocker_Prestige, 100);
            Settings.UnlockerPageSettings.Unlocker_Prestige = Cache.Unlocker_Prestige;
            SettingsManager.SaveSettings();
        }

        private void ChkBox_Unlocker_Prestige_Random_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Prestige_Random = ChkBox_Unlocker_Prestige_Random.Checked;
            Settings.UnlockerPageSettings.Unlocker_Prestige_Random = Cache.Unlocker_Prestige_Random;
            SettingsManager.SaveSettings();
        }

        private void txtBox_Unlocker_Name_Changer_Name_TextChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_NameChanger_Name = txtBox_Unlocker_Name_Changer_Name.Text;
            Settings.UnlockerPageSettings.Unlocker_Name_Changer_Name = Cache.Unlocker_NameChanger_Name;
            SettingsManager.SaveSettings();
        }

        private void ChkBox_Unlocker_Name_Changer_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_NameChanger = ChkBox_Unlocker_Name_Changer.Checked;
            Settings.UnlockerPageSettings.Unlocker_Name_Changer = Cache.Unlocker_NameChanger;
            SettingsManager.SaveSettings();
        }

        private void DashboardTray_MouseClick(object sender, MouseEventArgs e)
        {
            Show();
            DashboardTray.Visible = false;
        }

        private void btn_SidePanel_Hide_To_Tray_Click(object sender, EventArgs e)
        {
            Hide();
            DashboardTray.Visible = true;
        }

        private void btn_Settings_Add_Friend_CloudId_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Cache.LastBhvrSession))
            {
                Helper.Requests.AddFriend(txtBox_Settings_Add_Friend_CloudId.Text);
                MessageBox.Show("Tried to send friend request!");
            } else {
                MessageBox.Show("Got no bhvr Session!");
            }
        }

        private void ChkBox_Unlocker_Censor_Remover_CheckedChanged(object sender, EventArgs e)
        {
            Cache.Unlocker_Censor_Remover = ChkBox_Unlocker_Censor_Remover.Checked;
            Settings.UnlockerPageSettings.Unlocker_Censor_Remover = Cache.Unlocker_Censor_Remover;
            SettingsManager.SaveSettings();
        }
    }
}
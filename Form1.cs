using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Text;
using S7.Net; // ✅ Import S7NetPlus for PLC communication
using System.Drawing;
using System.Threading;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using static System.Net.WebRequestMethods;

namespace CocoCola_SL
{
    public partial class Form1 : Form
    {
        private readonly HttpClient _httpClient;
        private CocoCola_SL.Message serverData;
        private Plc plc1, plc2, plc3, plc4, plc5;
        CpuType cpuType;

        // ✅ PLC Connection Details
      //  private readonly string plcIpAddress = "10.229.34.235"; // Change to your PLC IP
       // private readonly CpuType cpuType = CpuType.S71500;  // Change if using another CPU
        private readonly int rack = 0;
        private readonly int slot = 1;

        #region Declaration

        #region Setting Value
        string NowTimeVal, Dpath, Imgpath, DataPath, GetUrl, PostUrl, ServerIp;
        
        #endregion

        bool PlcConnected, _PlcConnected, SystemReady, _SystemReady, ServerConnected, _ServerConnected;
        bool PlcAck3,_PlcAck3, _PLCwrite, beat, PlcAck4, _PlcAck4;

        static string SystemReady_Address,PlcAck_Address,HeartBeat_Address;
        string data1;
        int data2;
        string Plcip1, Plcip2, Plcip3, Plcip4, Plcip5;
        #endregion

        public Form1()
        {
            InitializeComponent();

            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
            };

            _httpClient = new HttpClient(handler);

            // ✅ Initialize PLC Object
            //_plc = new Plc(cpuType, plcIpAddress, (short)rack, (short)slot);

            //// ✅ Attempt PLC Connection on Startup
            //ConnectToPLC();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetUrl = Properties.Settings.Default.GetUrl;
            PostUrl = Properties.Settings.Default.PostUrl;
            Plcip1 = Properties.Settings.Default.PlcIp_1;
            Plcip2 = Properties.Settings.Default.PlcIp_2;
            Plcip3 = Properties.Settings.Default.PlcIp_3;
            Plcip4 = Properties.Settings.Default.PlcIp_4;
            Plcip5 = Properties.Settings.Default.PlcIp_5;

            SystemReady_Address = Properties.Settings.Default.SystemReady_Address;
            PlcAck_Address = Properties.Settings.Default.PlcAck_Address;
            ServerIp = Properties.Settings.Default.ServerIp;
            HeartBeat_Address = Properties.Settings.Default.HeartBeat_Address;

            //GlbVar.PlcOrderStatus = "Order Success";

            GlbVar.PlcBuffer1 = "success";
        }

        private void BtnRead_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    // List<Plc> plcList = new List<Plc> { plc1, plc2, plc3, plc4, plc5 };
            //    List<Plc> plcList = new List<Plc> { plc3, plc4 };


            //    // Iterate over each PLC and write the SystemReady flag if connected
            //    foreach (var plc in plcList)
            //    {
            //        if (plc != null && !plc.IsConnected)
            //        {
            //            _PLCwrite = true;
            //            plc.Write(SystemReady_Address, false);
            //            _PLCwrite = false;
            //        }

            //    }
            //}
            //catch (Exception ex)
            //{

            //    RtxtMSG.SelectionColor = Color.Red;
            //    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error Can not Write Status to PLC: " + ex.ToString());
            //}
            //string OrderstatusString = (plc3.Read(DataType.DataBlock, 45, 1030, VarType.S7String, 50, 0)).ToString();
            //int lpalletinteger = Convert.ToInt32(plc3.Read(DataType.DataBlock, 45, 1294, VarType.Int, 1, 0));
            //bool Cycletrigger = (bool)plc3.Read("DB45.DBX1808.2");
            //TxtData1.Text = OrderstatusString;
            //TxtData2.Text = lpalletinteger.ToString();
            //TxtData3.Text = Cycletrigger.ToString();
            //GlbVar.PlcOrderStatus = "Order success";
            //GlbVar.plcLPalletCount = 10;

            GlbVar.PlcOrderStatus = (plc3.Read(DataType.DataBlock, 45, 1030, VarType.S7String, 50, 0)).ToString();
            GlbVar.plcLPalletCount = Convert.ToInt32(plc3.Read(DataType.DataBlock, 45, 1294, VarType.Int, 1, 0));

            bool Cycletrigger = (bool)plc3.Read("DB45.DBX1808.2");

            TxtData1.Text = GlbVar.PlcOrderStatus;
            TxtData2.Text = GlbVar.plcLPalletCount.ToString();
            TxtData3.Text = Cycletrigger.ToString();

        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (BtnSave.Text == "Edit Values")
            {
                BtnSave.Text = "Save Values";
                Pnl_Ipconfig.Enabled = true;
                Txt_GetUrl.Enabled = true;
                Txt_PostUrl.Enabled = true;
            }
            else if (BtnSave.Text == "Save Values")
            {

                GetUrl = Properties.Settings.Default.GetUrl;
                PostUrl = Properties.Settings.Default.PostUrl;
                //Plcip1 = Properties.Settings.Default.PlcIp_1;
                //Plcip2 = Properties.Settings.Default.PlcIp_2;
                Plcip3 = Properties.Settings.Default.PlcIp_3;
                Plcip4 = Properties.Settings.Default.PlcIp_4;
                //Plcip5 = Properties.Settings.Default.PlcIp_5;
                SystemReady_Address = Properties.Settings.Default.SystemReady_Address;
                PlcAck_Address = Properties.Settings.Default.PlcAck_Address;
                ServerIp = Properties.Settings.Default.ServerIp;
                HeartBeat_Address = Properties.Settings.Default.HeartBeat_Address;
                Properties.Settings.Default.Save();
                Properties.Settings.Default.Reload();
                Pnl_Ipconfig.Enabled = false;
                Txt_GetUrl.Enabled = false;
                Txt_PostUrl.Enabled = false;
                BtnSave.Text = "Edit Values";

            }
        }

        #region Plc
        private void ConnectAllPLCs()
        {
            cpuType = CpuType.S71500;

            //plc1 = new Plc(cpuType, Plcip1, 0, 1);
            //plc2 = new Plc(cpuType, Plcip2, 0, 1);
            plc3 = new Plc(cpuType, Plcip3, 0, 1);
            plc4 = new Plc(cpuType, Plcip4, 0, 1);
            // plc5 = new Plc(cpuType, Plcip5, 0, 1);

            try
            {
                //plc1.Open();
                //plc2.Open();
                plc3.Open();
                plc4.Open();
               // plc5.Open();
            }
            catch (Exception ex)
            {
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error Can not Connect PLC: " + ex.ToString());
                MessageBox.Show("Plc Not Connected !" + Environment.NewLine + ex.ToString(),"Check PLC Connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DisconnectAllPLCs()
        {
            try
            {
                //if (plc1 != null && plc1.IsConnected) plc1.Close();
                //if (plc2 != null && plc2.IsConnected) plc2.Close();
                if (plc3 != null && plc3.IsConnected) plc3.Close();
                if (plc4 != null && plc4.IsConnected) plc4.Close();
                //if (plc5 != null && plc5.IsConnected) plc5.Close();
            }
            catch (Exception ex)
            {
               // MessageBox.Show("Error disconnecting PLCs: " + ex.Message);
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error disconnecting PLCs: " + ex.Message);
            }
        }

        #endregion

        private void Btn_Start_Click(object sender, EventArgs e)
        {
            if (Btn_Start.Text == "Start")
            {
                TmrUI.Enabled = true;
                tmr_ping.Enabled = true;

                ConnectAllPLCs();

                //if ((plc1 != null && plc1.IsConnected) && (plc2 != null && plc2.IsConnected) && (plc3 != null && plc3.IsConnected) && (plc4 != null && plc4.IsConnected) && (plc5 != null && plc5.IsConnected))
                //{
                //    PlcConnected = true;
                //}

                if ( (plc3 != null && plc3.IsConnected) && (plc4 != null && plc4.IsConnected) )
                {
                    PlcConnected = true;
                    TmrAuto.Enabled = true;
                }

            }
            else if (Btn_Start.Text == "Stop")
            {

                DisconnectAllPLCs();
                PlcConnected = false;
                ServerConnected = false;
                TmrUI.Enabled = false;
                tmr_ping.Enabled = false;
                TmrAuto.Enabled = false;
                Btn_Start.BackColor = Color.LimeGreen;
                Btn_Start.Text = "Start";
            }

        }
        #region Ping Status

        private async void tmr_ping_Tick(object sender, EventArgs e)
        {
            string ipAddress = ServerIp;  // Get the IP address from the TextBox

            if (string.IsNullOrEmpty(ipAddress))
            {
                // MessageBox.Show("Please enter a valid IP address.");
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " Please enter a valid IP address.! ");
                return;
            }

            bool isReachable = await PingHostAsync(ipAddress);
            // Show the result
            // lblResult.Text = isReachable ? "Ok" : "NOK";
            if (isReachable)
            {
                LblServer.Text = "Server Connected";
                LblServer.ForeColor = Color.White;
                LblServer.BackColor = Color.Green;
                ServerConnected = true;
            }
            else
            {
                LblServer.Text = "Server DisConnected";
                LblServer.ForeColor = Color.White;
                LblServer.BackColor = Color.Red;
                ServerConnected = false;
            }

        }

        private async Task<bool> PingHostAsync(string ipAddress)
        {
            try
            {
                using (Ping ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(ipAddress, 1000); // 1000ms timeout
                    return reply.Status == IPStatus.Success;
                }
            }
            catch (Exception)
            {
                // Handle exceptions, e.g., network errors, invalid address
                return false;
            }
        }

        #endregion

        #region UI

        private void TmrUI_Tick(object sender, EventArgs e)
        {
            //if ((plc1 != null && plc1.IsConnected) && (plc2 != null && plc2.IsConnected) && (plc3 != null && plc3.IsConnected) && (plc4 != null && plc4.IsConnected) && (plc5 != null && plc5.IsConnected))
            //{
            //    PlcConnected = true;
            //}

            if ( (plc3 != null && plc3.IsConnected) && (plc4 != null && plc4.IsConnected))
            {
                PlcConnected = true;
            }
            else
            {
                PlcConnected = false;
            }

            if (PlcConnected != _PlcConnected)
            {
                if (PlcConnected)
                {
                    _PlcConnected = PlcConnected;
                    RtxtMSG.SelectionColor = Color.Purple;
                    //RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ PLC Connected IP-1: " + Plcip1);
                    //RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ PLC Connected IP-2: " + Plcip2);
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ PLC Connected IP-3: " + Plcip3);
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ PLC Connected IP-4: " + Plcip4);
                   // RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ PLC Connected IP-5: " + Plcip5);
                    PLCread();
                }
                else
                {

                    _PlcConnected = PlcConnected;

                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "❌ PLC Disconnected !");
                }
            }

            if (ServerConnected != _ServerConnected)
            {
                if (ServerConnected)
                {
                    _ServerConnected = ServerConnected;
                    RtxtMSG.SelectionColor = Color.Purple;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "✅ Server Connected IP: " + ServerIp.ToString());

                  

                }
                else
                {

                    _ServerConnected = ServerConnected;

                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "❌ Server Disconnected !");
                }
            }

            if ((PlcConnected) & (ServerConnected))
            {
                SystemReady = true;

            }
            else
            {
                SystemReady = false;
                tmr_ping.Enabled = false;

            }
            if (SystemReady != _SystemReady)
            {

                if (SystemReady)
                {
                    _SystemReady = SystemReady;
                    Tmr_HeartBeat.Enabled = true;
                    Pic_SoftStat.BackColor = Color.LimeGreen;
                    RtxtMSG.SelectionColor = Color.LimeGreen;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "System Online");
                    Btn_Start.BackColor = Color.Red;
                    Btn_Start.Text = "Stop";

                    try
                    {
                        if (PlcConnected)
                        {
                            Thread.Sleep(1000);

                            // Create a list of all PLC objects
                            List<Plc> plcList = new List<Plc> { plc1, plc2, plc3, plc4, plc5 };

                            // Iterate over each PLC and write the SystemReady flag if connected
                            foreach (var plc in plcList)
                            {
                                if (plc != null && plc.IsConnected)
                                {
                                    _PLCwrite = true;
                                    plc.Write(SystemReady_Address, true);
                                    _PLCwrite = false;
                                }
                              
                            }        

                        }

                    }
                    catch (Exception ex)
                    {

                        RtxtMSG.SelectionColor = Color.Red;
                        RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error Can not Write Status to PLC: " + ex.ToString());
                    }
                }
                else
                {
                   // tmr_ping.Enabled = false;
                    _SystemReady = SystemReady;
                    Pic_SoftStat.BackColor = Color.Red;
                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "System Offline");
                    try
                    {
                       // List<Plc> plcList = new List<Plc> { plc1, plc2, plc3, plc4, plc5 };
                        List<Plc> plcList = new List<Plc> { plc3, plc4};


                        // Iterate over each PLC and write the SystemReady flag if connected
                        foreach (var plc in plcList)
                        {
                            if (plc != null && !plc.IsConnected)
                            {
                                _PLCwrite = true;
                                plc.Write(SystemReady_Address, false);
                                _PLCwrite = false;
                            }

                        }
                    }
                    catch (Exception ex)
                    {

                        RtxtMSG.SelectionColor = Color.Red;
                        RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error Can not Write Status to PLC: " + ex.ToString());
                    }

                    if (ServerConnected)
                    {
                        tmr_ping.Enabled=false;
                    }

                   DisconnectAllPLCs();
                 

                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Cycle Aborted");

                    Thread.Sleep(500);

                    PlcConnected = false;
                    ServerConnected = false;
                    tmr_ping.Enabled = false;
                    TmrUI.Enabled = false;
                    Tmr_HeartBeat.Enabled = false;

                    Btn_Start.BackColor = Color.YellowGreen;
                    Btn_Start.Text = "Start";
                   // BtnStart.Image = emagePRO.Properties.Resources.PENTRON_START_32;

                }

            }

            if (PlcAck3 != _PlcAck3)
            {
                if (PlcAck3)
                {
                    Pic_PlcAck.BackColor = Color.Yellow;



                    GlbVar.PlcOrderStatus = (plc3.Read(DataType.DataBlock, 45, 1030, VarType.S7String, 50, 0)).ToString();
                    GlbVar.plcLPalletCount = Convert.ToInt32(plc3.Read(DataType.DataBlock, 45, 1294, VarType.Int, 1, 0));
                  //  int palletCount = Convert.ToInt32(plc3.Read(DataType.DataBlock, 45, 1294, VarType.Int, 1, 0));

                    //// Step 1: Get the latest shipment
                    //ShipmentOrder latestShipment = ShipmentData.LastOrDefault();

                    //if (latestShipment != null && latestShipment.Content != null)
                    //{
                    //    // Step 2: Get the first content item
                    //    ShipmentContent shipmentContent = latestShipment.Content.FirstOrDefault();

                    //    if (shipmentContent != null)
                    //    {
                    //        // Step 3: Update shipmentContent with PLC data
                    //        shipmentContent.OrderStatus = GlbVar.PlcOrderStatus;
                    //        shipmentContent.LPalletCount = GlbVar.plcLPalletCount;

                    //        // Step 4: Prepare and send the updated shipment data to the server
                    //        Task.Run(async () =>
                    //        {
                    //            var json = JsonConvert.SerializeObject(latestShipment);
                    //            using (HttpClient client = new HttpClient())
                    //            {
                    //                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    //                HttpResponseMessage response = await client.PostAsync(PostUrl, content);

                    //                if (response.IsSuccessStatusCode)
                    //                {
                    //                    Console.WriteLine("Updated shipment data successfully posted to server.");
                    //                }
                    //                else
                    //                {
                    //                    Console.WriteLine($"Error: {response.StatusCode}");
                    //                }
                    //            }
                    //        });
                    //    }
                    //}


                    ////  dataReadSuccessfully = true;



                    RtxtMSG.Clear();
                    _PlcAck3 = PlcAck3;

                    btnPostData_Click(this, new EventArgs());

                  
                }

                else
                {
                    Pic_PlcAck.BackColor = Color.Gray;
                    _PlcAck3 = PlcAck3;

                }
            }
            else if (PlcAck4 != _PlcAck4)
            {
                if (PlcAck4)
                {
                    Pic_PlcAck.BackColor = Color.Yellow;



                    GlbVar.PlcOrderStatus = (plc4.Read(DataType.DataBlock, 45, 1030, VarType.S7String, 50, 0)).ToString();
                    GlbVar.plcLPalletCount = Convert.ToInt32(plc4.Read(DataType.DataBlock, 45, 1294, VarType.Int, 1, 0));

                    //// Step 1: Get the latest shipment
                    //ShipmentOrder latestShipment = ShipmentData.LastOrDefault();

                    //if (latestShipment != null && latestShipment.Content != null)
                    //{
                    //    // Step 2: Get the first content item
                    //    ShipmentContent shipmentContent = latestShipment.Content.FirstOrDefault();

                    //    if (shipmentContent != null)
                    //    {
                    //        // Step 3: Update shipmentContent with PLC data
                    //        shipmentContent.OrderStatus = GlbVar.PlcOrderStatus;
                    //        shipmentContent.LPalletCount = GlbVar.plcLPalletCount;

                    //        // Step 4: Prepare and send the updated shipment data to the server
                    //        Task.Run(async () =>
                    //        {
                    //            var json = JsonConvert.SerializeObject(latestShipment);
                    //            using (HttpClient client = new HttpClient())
                    //            {
                    //                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    //                HttpResponseMessage response = await client.PostAsync(PostUrl, content);

                    //                if (response.IsSuccessStatusCode)
                    //                {
                    //                    Console.WriteLine("Updated shipment data successfully posted to server.");
                    //                }
                    //                else
                    //                {
                    //                    Console.WriteLine($"Error: {response.StatusCode}");
                    //                }
                    //            }
                    //        });
                    //    }
                    //}
                    

                    ////  dataReadSuccessfully = true;



                    RtxtMSG.Clear();
                    _PlcAck4 = PlcAck4;

                    btnPostData_Click(this, new EventArgs());

                  
                }
                else
                {
                    Pic_PlcAck.BackColor = Color.Gray;

                    _PlcAck4 = PlcAck4;
                }

            }
            
            UpdatePlcStatusLabels();

        }

        private void RtxtMSG_TextChanged(object sender, EventArgs e)
        {
            var txtlines = RtxtMSG.Lines;
            if (txtlines.Length > 450)
            {
                RtxtMSG.Clear();
            }
            RtxtMSG.ScrollToCaret();
        }

        #endregion

        #region Auto Check
        private void TmrAuto_Tick(object sender, EventArgs e)
        {
            btnGetData_Click(null, null); // Call GET method automatically

          
        }

        #endregion

        #region HeartBeat
        private void Tmr_HeartBeat_Tick(object sender, EventArgs e)
        {
            if (PlcConnected)
            {
                beat = !beat;

                // Create a list of all PLC objects
               // List<Plc> plcList = new List<Plc> { plc1, plc2, plc3, plc4, plc5 };
                List<Plc> plcList = new List<Plc> { plc3, plc4};

                // Write the heartbeat to each connected PLC
                foreach (var plc in plcList)
                {
                    if (plc != null && plc.IsConnected)
                    {
                        //plc.Write(HeartBeat_Address, beat);
                    }
                }
            }

        }

        #endregion

        #region label status
        private void UpdatePlcStatusLabels()
        {
            //LblPlc1.Text = "PLC1";
            //LblPlc1.BackColor = (plc1 != null && plc1.IsConnected) ? Color.Green : Color.Red;

            //LblPlc2.Text = "PLC2";
            //LblPlc2.BackColor = (plc2 != null && plc2.IsConnected) ? Color.Green : Color.Red;

            LblPlc3.Text = "PLC3";
            LblPlc3.BackColor = (plc3 != null && plc3.IsConnected) ? Color.Green : Color.Red;

            LblPlc4.Text = "PLC4";
            LblPlc4.BackColor = (plc4 != null && plc4.IsConnected) ? Color.Green : Color.Red;

            //LblPlc5.Text = "PLC5";
            //LblPlc5.BackColor = (plc5 != null && plc5.IsConnected) ? Color.Green : Color.Red;
        }

        #endregion

        private async Task PLCread()
        {
            try
            {
                while (true)
                {
                    if (PlcConnected && ServerConnected)
                    {
                        PlcAck3 = (bool)plc3.Read(PlcAck_Address); // Just update the flag
                        PlcAck4 = (bool)plc4.Read(PlcAck_Address);
                        //List<Plc> plcList = new List<Plc> { plc3, plc4 };

                        //foreach (var plc in plcList)
                        //{
                        //    if (plc != null && plc.IsConnected && _PLCwrite)
                        //    {
                        //        PlcAck = (bool)plc.Read(PlcAck_Address); // Just update the flag
                        //       //  if (PlcAck) break; // If any PLC has Ack set, no need to continue
                        //    }
                        //}
                    }
                    await Task.Delay(100); // Avoid excessive CPU usage
                }
            }
            catch (Exception ex)
            {
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                    "> " + "Error: Cannot Read PLC: " + ex.ToString());
            }

        }
        private string lastJsonData = "";
        private async void btnGetData_Click(object sender, EventArgs e)
        {
            string url = GetUrl; // ✅ Ensure HTTPS

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string jsonData = await response.Content.ReadAsStringAsync();
                    if (jsonData != lastJsonData)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        serverData = JsonConvert.DeserializeObject<CocoCola_SL.Message>(json);
                        //TempDataStorage.ShipmentData.Add(serverData);
                       // ShipmentProcessor.ProcessShipmentData(jsonData);
                       //// txtGetData1.Text = JToken.Parse(jsonData).ToString(Formatting.Indented);
                        WriteDataToPLC();
                    }
                }
                else
                {
                   // MessageBox.Show("Error fetching data: " + response.StatusCode);
                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "Error fetching Get data: " + response.StatusCode);

                }
            }
            catch (Exception ex)
            {
              // MessageBox.Show("Exception: " + ex.Message);
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "Exception: " + ex.Message);
            }
        }

        private async void btnPostData_Click(object sender, EventArgs e)
        {
            // string postUrl = PostUrl; // ✅ Ensure correct URL
            string postUrl = "https://10.229.34.250:7158/api/SL/PostDataClient"; // ✅ Ensure correct URL
            try
            {
                if (serverData == null || serverData.content == null || serverData.content.Count == 0)
                {
                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "No data available to post.");
                    return;
                }

                //string orderStatus = "success";
                //int lpalletCount = 10;
                string reason = "ok";
                string buffer = "";

                foreach (var item in serverData.content)
                {
                    item.OrderStatus = GlbVar.PlcOrderStatus;
                    item.OrderStatusDT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    item.LPalletCount = GlbVar.plcLPalletCount;
                    item.reason = reason;
                    item.buffer = buffer;

                }

                // var jsonData = JsonConvert.SerializeObject(serverData);
                string jsonData = JsonConvert.SerializeObject(serverData, Formatting.Indented);
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (serverData.content[0].ALSNo)
                {
                    case 1:
                        txtPostData1.Text = jsonData;
                        break;
                    case 2:
                        txtPostData2.Text = jsonData;
                        break;
                    case 3:
                        txtPostData3.Text = jsonData;
                        break;
                    case 4:
                        txtPostData4.Text = jsonData;
                        break;
                    case 5:
                        txtPostData5.Text = jsonData;
                        break;
                    default:
                        RtxtMSG.SelectionColor = Color.Red;
                        RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "Invalid ALSNo for TxtPostData.");
                        break;
                }
                try
                {
                    // ✅ Step 1: Create HTTP client with SSL bypass
                    var handler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (httpRequest, cert, chain, sslPolicyErrors) => true
                    };

                    using (HttpClient httpClient = new HttpClient(handler)) // 🔴 You were missing this line
                    {
                        httpClient.DefaultRequestHeaders.Accept.Clear();
                        httpClient.DefaultRequestHeaders.Accept.Add(
                            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                        // ✅ Step 2: Send request
                       // var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                        HttpResponseMessage response = await httpClient.PostAsync(postUrl, content); // Now it works ✅

                        if (response.IsSuccessStatusCode)
                        {
                            RtxtMSG.SelectionColor = Color.Green;
                            RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                                              " ✅ Data successfully posted to the server!");
                        }
                        else
                        {
                            string errorText = await response.Content.ReadAsStringAsync();
                            throw new Exception($"❌ POST failed with status {response.StatusCode}: {errorText}");

                        }
                    }
                }
                catch (Exception ex)
                {
                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                                      " ❌ FULL Exception: " + ex.ToString());

                }
            }
            catch (Exception ex)
            {
               // MessageBox.Show("❌ Exception: " + ex.Message);
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "❌ Exception: " + ex.Message);
            }
        }
      

        #region Data Write to PLC Based on ALSNo

        /// <summary>
        /// Writes shipment data to the PLC corresponding to the shipment's ALSNo.
        /// </summary>
        /// <param name="shipment">Shipment order received from server.</param>
        private void WriteDataToPLC()
        {
            try
            {
              
                // Determine which PLC to write to based on ALSNo.
                Plc targetPlc = null;
                if(PlcConnected)
                {
                    switch (serverData.content[0].ALSNo)
                    {
                        case 1:
                            targetPlc = plc1;
                            tabControl1.SelectedTab = TpgPlc1;
                            txtGetData1.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);

                            break;
                        case 2:
                            targetPlc = plc2;
                            tabControl1.SelectedTab = TpgPlc2;
                            txtGetData2.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);

                            break;
                        case 3:
                            targetPlc = plc3;
                            tabControl1.SelectedTab = TpgPlc3;
                            txtGetData3.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);

                            break;
                        case 4:
                            targetPlc = plc4;
                            tabControl1.SelectedTab = TpgPlc4;
                            txtGetData4.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);

                            break;
                        case 5:
                            targetPlc = plc5;
                            tabControl1.SelectedTab = TpgPlc5;
                            txtGetData5.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);

                            break;
                        default:
                            RtxtMSG.SelectionColor = Color.Red;
                            RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "Invalid ALSNo for PLC write.");
                            return;
                    }

                }
                else
                {
                    tabControl1.SelectedTab = TpgPlc1;
                    txtGetData1.Text = JsonConvert.SerializeObject(serverData, Formatting.Indented);
                }
                // Ensure the target PLC is connected.
                if (targetPlc != null && targetPlc.IsConnected)
                {
                    byte[] s7String = new byte[32];
                    s7String[0] = 30;  // Max length for OrderId
                    s7String[1] = (byte)Math.Min(serverData.content[0].orderId.Length, 30);
                    
                    Encoding.ASCII.GetBytes(serverData.content[0].orderId.PadRight(30, '\0')).CopyTo(s7String, 2);

                    byte[] s7VehicleType = new byte[12]; // 10 + 2 control bytes
                    s7VehicleType[0] = 10; // Max length
                    s7VehicleType[1] = (byte)Math.Min(serverData.content[0].VehicleType.Length, 10);
                    Encoding.ASCII.GetBytes(serverData.content[0].VehicleType.PadRight(10, '\0')).CopyTo(s7VehicleType, 2);

                    byte[] s7VehicleNumber = new byte[12]; // 10 + 2 control bytes
                    s7VehicleNumber[0] = 10; // Max length
                    s7VehicleNumber[1] = (byte)Math.Min(serverData.content[0].VehicleNumber.Length, 10);
                    Encoding.ASCII.GetBytes(serverData.content[0].VehicleNumber.PadRight(10, '\0')).CopyTo(s7VehicleNumber, 2);

                    // Write data to PLC
                    _PLCwrite = true;
                    targetPlc.WriteBytes(DataType.DataBlock, 44, 256, s7String);
                    targetPlc.Write("DB44.DBD512", serverData.content[0].PalletCount); //Integer
                    targetPlc.Write("DB44.DBD772", serverData.content[0].ALSNo); //Integer
                    targetPlc.WriteBytes(DataType.DataBlock, 44, 516, s7VehicleType);
                    targetPlc.WriteBytes(DataType.DataBlock, 44, 774, s7VehicleNumber);

                    RtxtMSG.SelectionColor = Color.Green;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> ✅ Data successfully written to PLC");
                    _PLCwrite = false;
                }
                else
                {
                    RtxtMSG.SelectionColor = Color.Red;
                    RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> ❌ PLC is not connected.");
                }

            }
            catch (Exception ex)
            {
               // MessageBox.Show("❌ PLC Write Error: " + ex.Message);
                RtxtMSG.SelectionColor = Color.Red;
                RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "❌ PLC Write Error: " + ex.Message);
            }
        }

        #endregion

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!GlbVar.Maualclose)
            {
                if (MessageBox.Show("Warning !" + Environment.NewLine + "This will close down the whole application. Confirm?", GlbVar.appname, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    TmrUI.Enabled = false;
                    Tmr_HeartBeat.Enabled = false;
                    tmr_ping.Enabled = false;
                    TmrAuto.Enabled = false;


                    try
                    {
                        // List<Plc> plcList = new List<Plc> { plc1, plc2, plc3, plc4, plc5 };

                        List<Plc> plcList = new List<Plc> { plc3, plc4 };


                        // Iterate over each PLC and write the SystemReady flag if connected
                        foreach (var plc in plcList)
                        {
                            if (plc != null && plc.IsConnected)
                            {
                                _PLCwrite = true;
                                plc.Write(SystemReady_Address, false);
                                _PLCwrite = false;
                            }

                        }
                    }
                    catch (Exception ex1)
                    {
                        RtxtMSG.AppendText(Environment.NewLine + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "> " + "Error Can not Write Status to PLC: " + ex1.ToString());
                    }
                   
                   DisconnectAllPLCs();

                    e.Cancel = false;
                    GlbVar.Maualclose = true;
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                    GlbVar.Maualclose = false;

                }
            }
        }

    }
}


using System;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace MikrotikAddDevice
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();


        }

        private void btnAddFirewall_Click(object sender, EventArgs e)
        {
            //string mac = txtMacAddress.Text.Trim();

            //try
            //{
            //    var api = new MikroTikApiClient();
            //    api.Connect("192.168.82.1", 8728);
            //    api.Login("admin", "c9p5au8naa");

            //    api.AddFirewallRule(mac);

            //    lblStatus.Text = "Status: Rule berhasil ditambahkan (API)";
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //    lblStatus.Text = "Status: ERROR";
            //}

            //var config = new ConfigurationBuilder()
            //    .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
            //    .AddJsonFile("appSettings.dev.json", optional: true, reloadOnChange: true)
            //    .Build();
            //string host = config["Mqtt:Host"];
            //int port = int.Parse(config["Mqtt:Port"]);
            //string user = config["Mqtt:Username"];
            //string pass = config["Mqtt:Password"];


            //logText.Text = ($"MQTT: {user}:{port}:{host}");
            logText.Text = "changed";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appSettings.dev.json", optional: true, reloadOnChange: true)
                .Build();
            string host = config["Mqtt:Host"];
            int port = int.Parse(config["Mqtt:Port"]);
            string user = config["Mqtt:Username"];
            string pass = config["Mqtt:Password"];


            logText.Text = ($"MQTT: {host}:{port}:{user}");
        }

        private void btnAddFirewall_Click_1(object sender, EventArgs e)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appSettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appSettings.dev.json", optional: true, reloadOnChange: true)
                .Build();
            string host = config["Mqtt:Host"];
            int port = int.Parse(config["Mqtt:Port"]);
            string user = config["Mqtt:Username"];
            string pass = config["Mqtt:Password"];


            logText.Text = ($"MQTT: {user}:{port}:{host}");
        }

        private void logText_Click(object sender, EventArgs e)
        {

            logText.Text = "reset";
        }
    }
}

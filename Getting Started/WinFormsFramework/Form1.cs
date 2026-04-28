using Syncfusion.Windows.Forms.Spreadsheet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsFramework
{
    public partial class Form1 : Form
    {
        private Spreadsheet spreadsheet;
        public Form1()
        {
            InitializeComponent();
            spreadsheet = new Spreadsheet();
            SpreadsheetRibbon ribbon = new SpreadsheetRibbon() { Spreadsheet = spreadsheet };
            spreadsheet.Dock = DockStyle.Fill;
            spreadsheet.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            spreadsheet.Open(@"..\..\Data\GettingStarted.xlsx");
            this.Controls.Add(spreadsheet);
            this.Controls.Add(ribbon);
        }
    }
}

using Syncfusion.Windows.Forms.Spreadsheet;

namespace WinFormsCore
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
            spreadsheet.Open(@"..\..\..\Data\GettingStarted.xlsx");
            this.Controls.Add(spreadsheet);
            this.Controls.Add(ribbon);
        }
    }
}

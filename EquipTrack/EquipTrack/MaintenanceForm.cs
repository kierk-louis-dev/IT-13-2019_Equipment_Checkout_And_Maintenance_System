using System.Windows.Forms;

namespace EquipTrack
{
    public partial class MaintenanceForm : Form
    {
        public MaintenanceForm()
        {
            InitializeComponent();
            FormNavigation.Wire(this);
        }
    }
}

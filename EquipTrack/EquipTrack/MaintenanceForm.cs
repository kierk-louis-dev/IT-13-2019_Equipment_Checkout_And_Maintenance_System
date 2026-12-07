using System.Windows.Forms;

namespace EquipTrack
{
    public partial class MaintenanceForm : Form
    {
        public MaintenanceForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            FormNavigation.Wire(this);
        }
    }
}

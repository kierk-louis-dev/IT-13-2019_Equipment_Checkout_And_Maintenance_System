using System.Windows.Forms;

namespace EquipTrack
{
    public partial class EquipmentForm : Form
    {
        public EquipmentForm()
        {
            InitializeComponent();
            FormNavigation.Wire(this);
        }
    }
}

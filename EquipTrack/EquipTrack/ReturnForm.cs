using System.Windows.Forms;

namespace EquipTrack
{
    public partial class ReturnForm : Form
    {
        public ReturnForm()
        {
            InitializeComponent();
            FormNavigation.Wire(this);
        }
    }
}

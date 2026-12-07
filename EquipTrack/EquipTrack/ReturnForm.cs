using System.Windows.Forms;

namespace EquipTrack
{
    public partial class ReturnForm : Form
    {
        public ReturnForm()
        {
            InitializeComponent();
            if (FormNavigation.IsDesignTime(this))
                return;

            FormNavigation.Wire(this);
        }
    }
}

using System.Windows.Forms;

namespace EquipTrack
{
    public partial class CheckoutForm : Form
    {
        public CheckoutForm()
        {
            InitializeComponent();
            FormNavigation.Wire(this);
        }
    }
}

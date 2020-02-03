using System.Windows.Forms;
using Telerik.WinControls.UI;

namespace Caja.Controles
{
    public class DLMultiColumnComboBox : RadMultiColumnComboBox
    {
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Tab:
                    SendKeys.Send("{ENTER}");
                    return true;
                    
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        //protected override RadMultiColumnComboBoxElement CreateMultiColumnComboBoxElement()
        //{
        //    return new CajaMultiColumnComboBoxElement();
        //}

        
    }
}

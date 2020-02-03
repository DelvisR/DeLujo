using Telerik.WinControls.UI;
using System.Windows.Forms;
using System.Drawing;

namespace Telerik.Examples.WinControls.GridView.CustomEditors
{
    public class BrowseEditorElement : LightVisualElement
    {
        RadTextBoxItem textBox;
        RadButtonElement button;

        public RadTextBoxItem TextBox
        {
            get
            {
                return textBox;
            }
        }

        public RadButtonElement Button
        {
            get
            {
                return button;
            }
        }

        protected override void CreateChildElements()
        {
            textBox = new RadTextBoxItem {RouteMessages = false};
            button = new RadButtonElement("...") {Padding = new Padding(2, 0, 2, 0)};
            Children.Add(textBox);
            Children.Add(button);
        }

        protected override SizeF ArrangeOverride(SizeF finalSize)
        {
            var clientRect = GetClientRectangle(finalSize);
            var buttonRect = new RectangleF(clientRect.Right - button.DesiredSize.Width, clientRect.Top, button.DesiredSize.Width, clientRect.Height);
            var textRect = new RectangleF(clientRect.Left, clientRect.Top + (clientRect.Height - textBox.DesiredSize.Height) / 2, buttonRect.Left - clientRect.Left - 2, textBox.DesiredSize.Height);

            foreach (var element in Children)
            {
                if (element == textBox)
                {
                    element.Arrange(textRect);
                }
                else if (element == button)
                {
                    element.Arrange(buttonRect);
                }
                else
                {
                    ArrangeElement(element, finalSize);
                }
            }

            return finalSize;
        }
    }
}

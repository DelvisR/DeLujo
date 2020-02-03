using DevExpress.LookAndFeel;

namespace CajaComunWin.Herramientas
{

    public static class Globales
    {
        public static UserLookAndFeel MsBoxLook(string skinName = "McSkin")
        {
            return new UserLookAndFeel(null) { UseDefaultLookAndFeel = false, SkinName = skinName };
        }
    }
}

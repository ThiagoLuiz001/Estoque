using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Forms
{
    public class Stylization
    {
        //Cores de Background
        public static Color BackGround_PrimaryColor = Color.FromArgb(0,0,0);
        public static Color BackGround_SecondaryColor = Color.FromArgb(33, 33, 33);

        //Cores de Botões
        public static Color Button_PrimaryColor = Color.FromArgb(255, 87, 34);
        public static Color Button_PrimaryHolder = Color.FromArgb(242, 101, 34);

        //Cores de Textos
        public static Color Text_PrimaryColor = Color.Snow;


        //Fontes de Textos
        public static Font TitleFont = new Font("Tahoma", 12, FontStyle.Bold);
        public static Font TextFont = new Font("Tahoma", 10, FontStyle.Regular);
    }
}

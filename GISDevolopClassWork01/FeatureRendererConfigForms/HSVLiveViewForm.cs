using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GISDevolopClassWork01
{
    public partial class HSVLiveViewForm : Form
    {
        public event Action<ESRI.ArcGIS.Display.IHsvColor> HsvColorValueChanged;

        int hue = 0;
        int saturation = 0;
        int value = 0;

        public HSVLiveViewForm(int initHue, int initSaturation, int initValue)
        {
            InitializeComponent();

            hue = initHue;
            saturation = initSaturation;
            value = initValue;
            drawColorToLabelBack(hue, saturation, value);
            hueNumericUpDown.Value = hue;
            hueTrackBar.Value = hue;
            saturationNumericUpDown.Value = saturation;
            saturationTrackBar.Value = saturation;
            valueNumericUpDown.Value = value;
            valueTrackBar.Value = value;

            hueNumericUpDown.TextChanged += hueNumericUpDown_ValueChanged;
            saturationNumericUpDown.TextChanged += saturationNumericUpDown_ValueChanged;
            valueNumericUpDown.TextChanged += valueNumericUpDown_ValueChanged;
        }

        private void hueTrackBar_ValueChanged(object sender, EventArgs e)
        {
            hue = hueTrackBar.Value;
            hueNumericUpDown.Value = hueTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void saturationTrackBar_ValueChanged(object sender, EventArgs e)
        {
            saturation = saturationTrackBar.Value;
            saturationNumericUpDown.Value = saturationTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void valueTrackBar_ValueChanged(object sender, EventArgs e)
        {
            value = valueTrackBar.Value;
            valueNumericUpDown.Value = valueTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void hueNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            hue = (int)hueNumericUpDown.Value;
            hueTrackBar.Value = (int)hueNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void saturationNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            saturation = (int)saturationNumericUpDown.Value;
            saturationTrackBar.Value = (int)saturationNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void valueNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            value = (int)valueNumericUpDown.Value;
            valueTrackBar.Value = (int)valueNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
            valueChangedActions(hue, saturation, value);
        }

        private void valueChangedActions(int hue, int saturation, int value)
        {
            ESRI.ArcGIS.Display.IHsvColor color = new ESRI.ArcGIS.Display.HsvColorClass();
            color.Hue = hue;
            color.Saturation = saturation;
            color.Value = value;

            HsvColorValueChanged?.Invoke(color);
        }

        private void drawColorToLabelBack(int hue, int saturation, int value)
        {
            Color newColor = HsvToRgb(hue, (float)saturation / 100, (float)value / 100);
            colorDisplayLabel.BackColor = newColor;
        }

        //hue 0-360 s/v 0-1
        static Color HsvToRgb(float hue, float saturation, float value)
        {
            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            double f = hue / 60 - Math.Floor(hue / 60);

            value *= 255;
            byte v = Convert.ToByte(value);
            byte p = Convert.ToByte(value * (1 - saturation));
            byte q = Convert.ToByte(value * (1 - f * saturation));
            byte t = Convert.ToByte(value * (1 - (1 - f) * saturation));

            if (hi == 0)
                return Color.FromArgb(255, v, t, p);
            else if (hi == 1)
                return Color.FromArgb(255, q, v, p);
            else if (hi == 2)
                return Color.FromArgb(255, p, v, t);
            else if (hi == 3)
                return Color.FromArgb(255, p, q, v);
            else if (hi == 4)
                return Color.FromArgb(255, t, p, v);
            else
                return Color.FromArgb(255, v, p, q);
        }
    }
}

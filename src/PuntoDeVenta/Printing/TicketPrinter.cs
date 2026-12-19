using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;

namespace PuntoDeVenta.Printing
{
    internal sealed class TicketPrinter
    {
        private const int MaxLineLength = 35;
        private const float LeftMargin = 3f;
        private const float TopMargin = 3f;
        private const float ReceiptWidth = 72f;

        private readonly List<string> _headerLines = new();
        private readonly List<(string Quantity, string Description, string Price)> _items = new();
        private readonly List<(string Name, string Amount)> _totals = new();
        private readonly List<string> _footerLines = new();

        public void AddHeaderLine(string line) => _headerLines.Add(line ?? string.Empty);

        public void AddItem(string quantity, string description, string price) =>
            _items.Add((
                quantity ?? string.Empty,
                description ?? string.Empty,
                price ?? string.Empty));

        public void AddTotal(string name, string amount) =>
            _totals.Add((name ?? string.Empty, amount ?? string.Empty));

        public void AddFooterLine(string line) => _footerLines.Add(line ?? string.Empty);

        public static bool PrinterExists(string printerName)
        {
            if (string.IsNullOrWhiteSpace(printerName))
            {
                return false;
            }
            return PrinterSettings.InstalledPrinters
                .Cast<string>()
                .Any(name => string.Equals(name, printerName, StringComparison.OrdinalIgnoreCase));
        }

        public void Print(string printerName)
        {
            if (string.IsNullOrWhiteSpace(printerName))
            {
                throw new ArgumentException(
                    "El nombre de la impresora no es válido.", nameof(printerName));
            }
            if (!PrinterExists(printerName))
            {
                throw new InvalidOperationException(
                    "La impresora seleccionada no está disponible.");
            }

            using var document = new PrintDocument();
            document.PrinterSettings.PrinterName = printerName;
            document.PrintPage += DrawPage;
            document.Print();
        }

        private void DrawPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.PageUnit = GraphicsUnit.Millimeter;
            using var font = new Font("Lucida Console", 6f, FontStyle.Regular);
            using var brush = new SolidBrush(Color.Black);
            float y = TopMargin;

            foreach (string line in _headerLines)
            {
                y = DrawWrapped(e.Graphics, font, brush, line, LeftMargin, y);
            }
            e.Graphics.DrawString(new string('=', MaxLineLength), font, brush, LeftMargin, y);
            y += font.GetHeight(e.Graphics) * 1.5f;

            if (_items.Count > 0)
            {
                e.Graphics.DrawString(
                    "CANT  DESCRIPCION           IMPORTE", font, brush, LeftMargin, y);
                y += font.GetHeight(e.Graphics);
                foreach ((string quantity, string description, string price) in _items)
                {
                    string leftText = quantity + " " + description;
                    y = DrawWrapped(e.Graphics, font, brush, leftText, LeftMargin, y);
                    DrawRight(e.Graphics, font, brush, price, y - font.GetHeight(e.Graphics));
                }
                e.Graphics.DrawString(new string('-', MaxLineLength), font, brush, LeftMargin, y);
                y += font.GetHeight(e.Graphics) * 1.5f;
            }

            foreach ((string name, string amount) in _totals)
            {
                if (name.Length > 0 || amount.Length > 0)
                {
                    e.Graphics.DrawString(name, font, brush, LeftMargin, y);
                    DrawRight(e.Graphics, font, brush, amount, y);
                }
                y += font.GetHeight(e.Graphics);
            }

            y += 1.5f;
            foreach (string line in _footerLines)
            {
                y = DrawWrapped(e.Graphics, font, brush, line, LeftMargin, y);
            }
        }

        private static float DrawWrapped(
            Graphics graphics, Font font, Brush brush, string text, float x, float y)
        {
            string[] paragraphs = (text ?? string.Empty).Replace("\r\n", "\n").Split('\n');
            foreach (string paragraph in paragraphs)
            {
                if (paragraph.Length == 0)
                {
                    y += font.GetHeight(graphics);
                    continue;
                }
                int index = 0;
                while (index < paragraph.Length)
                {
                    int length = Math.Min(MaxLineLength, paragraph.Length - index);
                    graphics.DrawString(paragraph.Substring(index, length), font, brush, x, y);
                    y += font.GetHeight(graphics);
                    index += length;
                }
            }
            return y;
        }

        private static void DrawRight(
            Graphics graphics, Font font, Brush brush, string text, float y)
        {
            float width = graphics.MeasureString(text, font).Width;
            graphics.DrawString(text, font, brush, ReceiptWidth - width, y);
        }
    }
}
